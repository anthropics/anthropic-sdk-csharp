using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;
using static Anthropic.Core.SecureFileSystem.SecureFsErrorCode;

// The one way to the file system. An untrusted path is checked inside the call that uses it.
// - Confinement: no call on a Root reaches anything outside it. Against code that writes in the root in the middle of a
//   call, this holds only on Linux x64 and Arm64.
// - Read-only directories: no call changes what the caller marked. This does not hold against such code, or against
//   whoever can rename the directory.
// - Secrets and modes: what a call creates is owner-only, whatever the umask is, but for a download. A secret or config
//   file that another user could have written is refused. Its parent directories are not checked, and the root user
//   skips the owner check.
// - Bounds: a call ends and stays within its caps, but not against such code. ReadUncheckedFileAsync,
//   OpenUploadFileAsync and WriteDownloadFileAsync have none.
// - Terminal-safe text: what a call returns holds no character that a terminal acts on, but for the path from LocateAsync.
// - Windows: it has no owners and none of these modes, so Secrets and modes does not hold.
// - Off Linux x64 and Arm64: only macOS checks the owner, reading a FIFO waits, RemoveTreeAsync needs UTF-8 names, and a
//   read-only directory is not known by a second name that its disk has for it.
// - netstandard2.0, off Linux x64 and Arm64: a new file has what the umask leaves until its mode is set, a replaced
//   file does not keep its mode, only macOS checks a mode, and Windows refuses every link in a Root.
// - Invariant globalization: read-only directories are compared without Unicode forms and without some case pairs.

namespace Anthropic.Core.SecureFileSystem;

internal enum SecureFsErrorCode
{
    InvalidPath,
    EscapesRoot,
    NotFound,
    Exists,
    NotAFile,
    NotADirectory,
    ReadOnly,
    TooLarge,
    LimitExceeded,
    InsecurePermissions,
    Io,
}

internal sealed class SecureFsException : Exception
{
    internal SecureFsException(
        SecureFsErrorCode code,
        string path,
        string? errno = null,
        string? detail = null
    )
        : base(
            Describe(code)
                + (errno != null ? " (" + errno + ")" : "")
                + ": \""
                + Printable(path).Replace("\\", "\\\\").Replace("\"", "\\\"")
                + "\""
                + (detail != null ? ". " + detail : "")
        )
    {
        Code = code;
        Path = Printable(path);
        Errno = errno;
    }

    public SecureFsErrorCode Code { get; }

    /// <summary>The path as the caller wrote it, made printable.</summary>
    public string Path { get; }

    /// <summary>The name of the OS error, such as EACCES. Only with the code Io.</summary>
    public string? Errno { get; }

    private static string Printable(string path) => Lookups.Unprintable.Replace(path, "\ufffd");

    private static string Describe(SecureFsErrorCode code) =>
        code switch
        {
            InvalidPath => "not a path this module accepts",
            EscapesRoot => "path leads outside the root",
            NotFound => "no such file or directory",
            Exists => "already exists",
            NotAFile => "not a regular file",
            NotADirectory => "not a directory",
            ReadOnly => "inside a read-only directory",
            TooLarge => "larger than the limit",
            LimitExceeded => "more entries or bytes than the limit",
            InsecurePermissions => "owner or permissions are too open",
            _ => "file system error",
        };
}

/// <summary>
/// A location chosen by someone the program trusts. The only way to name a place that is not inside a Root.
/// </summary>
internal sealed class TrustedPath
{
    private TrustedPath(string path)
    {
        // GetFullPath keeps a separator at the end, and refuses the empty string.
        var full = Path.GetFullPath(path.Length == 0 ? "." : path);
        Value =
            full.Length > (Path.GetPathRoot(full)?.Length ?? 0)
                ? full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                : full;
    }

    /// <summary>States that whoever chose this string may point anywhere the process can reach.</summary>
    internal static TrustedPath Trust(string path) => new(path);

    /// <summary>The value of an environment variable, trimmed. Unset or empty is <c>null</c>.</summary>
    internal static TrustedPath? FromEnv(string variable) =>
        Environment.GetEnvironmentVariable(variable)?.Trim(' ', '\t', '\r', '\n')
            is { Length: > 0 } value
            ? new TrustedPath(value)
            : null;

    internal static TrustedPath Home()
    {
        // Not verified, or a home directory that does not exist would be the empty string.
        var home = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile,
            Environment.SpecialFolderOption.DoNotVerify
        );
        return Path.IsPathRooted(home)
            ? new(home)
            : throw new SecureFsException(
                InvalidPath,
                "~",
                detail: "the home directory is not known"
            );
    }

    /// <summary>One more name, from anyone. A link at the name is followed.</summary>
    internal TrustedPath Child(string name) => new(Path.Combine(Value, Lookups.ParseName(name)));

    /// <summary>To show to someone, or to hand to a process.</summary>
    internal string Value { get; }
}

/// <summary>
/// A replaced file keeps its mode, for a tree that people edit too, or becomes 0600. A new file is owner-only.
/// </summary>
internal enum ReplacedFiles
{
    // The strict member comes first: it is what a field that nobody set holds.
    OwnerOnly,
    KeepPermissions,
}

internal enum Kind
{
    File,
    Dir,
    Link,
    Other,
}

/// <summary>Off Linux x64 and Arm64, CtimeNs is MtimeNs.</summary>
internal record Stat(Kind Kind, long Size, long MtimeNs, long CtimeNs, bool Executable);

internal sealed record Entry(
    string Path,
    Kind Kind,
    long Size,
    long MtimeNs,
    long CtimeNs,
    bool Executable
) : Stat(Kind, Size, MtimeNs, CtimeNs, Executable);

/// <summary>
/// SkipNames passes over a name that cannot be handed back. Skip also passes over what the OS does not show.
/// </summary>
internal enum IfUnlistable
{
    Refuse,
    Skip,
    SkipNames,
}

internal enum Verdict
{
    Continue,
    Skip,
    Stop,
}

internal enum IfExists
{
    Refuse,
    Replace,
}

/// <summary>Content is read front to back. Whether it can also seek depends on the lookup.</summary>
internal sealed record OpenFile(long Size, Stream Content);

internal abstract record TreeEntry(string Path);

internal sealed record TreeDir(string Path) : TreeEntry(Path);

internal sealed record TreeFile(string Path, bool Executable, byte[] Content) : TreeEntry(Path);

/// <summary>
/// A directory that untrusted paths cannot leave. A path is relative and from anyone, and "" is the root.
/// </summary>
internal class Root
{
    // A State. No other file can name that type, so none can make a root from a path.
    internal Root(object state) => Lookups.States.Add(this, (State)state);

    /// <summary>
    /// The directory at a trusted path. Links on the way are followed, so no untrusted party may write on the way.
    /// </summary>
    internal static Root At(TrustedPath dir, ReplacedFiles replacedFiles) =>
        new(new State(dir.Value, [], replacedFiles == ReplacedFiles.KeepPermissions, []));

    /// <summary>
    /// The same, created owner-only with any missing parents. One that is there is taken as it is, owner and mode too.
    /// </summary>
    internal static Task<Root> EnsureAsync(TrustedPath dir, ReplacedFiles replacedFiles) =>
        Task.Run(() =>
        {
            var host = Dir.Host(dir.Value);
            // The last one first: a directory that exists costs one call and is never changed.
            bool Make(string at)
            {
                try
                {
                    return host.TryMakeDirectory(at);
                }
                catch (SecureFsException e)
                    when (e.Code == NotFound && Path.GetDirectoryName(at) is { } parent)
                {
                    Make(parent);
                    return host.TryMakeDirectory(at);
                }
            }
            try
            {
                if (Make(dir.Value) || Directory.Exists(dir.Value))
                {
                    return At(dir, replacedFiles);
                }
            }
            // Something that is no directory is there or on the way. Which errno says so differs between runtimes.
            catch (SecureFsException e) when (e.Code == NotFound || e.Errno == "ELOOP") { }
            throw new SecureFsException(NotADirectory, dir.Value);
        });

    /// <summary>
    /// The first of <c>dirs</c> that holds <c>path</c>, and the way from there. A relative path starts at the first.
    /// </summary>
    internal static Task<(Root Root, string Path)> LocateAsync(
        IReadOnlyList<TrustedPath> dirs,
        string path,
        ReplacedFiles replacedFiles
    ) =>
        Task.Run(() =>
        {
            var start = dirs.Count == 0 || Path.IsPathRooted(path) ? "" : dirs[0].Value + "/";
            var names = new List<string>();
            foreach (var part in Lookups.SplitPath(start + path))
            {
                if (part != "..")
                {
                    names.Add(part);
                }
                else if (names.Count > 0)
                {
                    names.RemoveAt(names.Count - 1);
                }
            }
            foreach (var dir in dirs)
            {
                string real;
                try
                {
                    real = Lookups.RealPath(dir.Value, "");
                }
                catch (SecureFsException)
                {
                    real = dir.Value;
                }
                foreach (var top in new[] { dir.Value, real })
                {
                    var prefix = Lookups.SplitPath(top);
                    if (Lookups.StartsWith(names, prefix))
                    {
                        return (At(dir, replacedFiles), string.Join("/", names.Skip(prefix.Count)));
                    }
                }
            }
            throw new SecureFsException(EscapesRoot, path);
        });

    /// <summary>The whole file, or <c>null</c> if there is none.</summary>
    internal Task<byte[]?> ReadAsync(string path, long? maxBytes) =>
        Task.Run(() =>
        {
            try
            {
                using var file = Lookups.OpenForReading(Lookups.StateOf(this), path, out _);
                return Lookups.ReadCapped(file, maxBytes ?? long.MaxValue, path);
            }
            catch (SecureFsException e) when (Lookups.IsAbsent(e))
            {
                return null;
            }
        });

    /// <summary>The file as a stream, or <c>null</c> if there is none. It is closed when use ends.</summary>
    internal Task<T?> ReadStreamAsync<T>(string path, Func<OpenFile, Task<T>> use)
        where T : class =>
        Task.Run<T?>(async () =>
        {
            Stream file;
            long size;
            // A not-found that use itself throws does not mean that there is no file.
            try
            {
                file = Lookups.OpenForReading(Lookups.StateOf(this), path, out size);
            }
            catch (SecureFsException e) when (Lookups.IsAbsent(e))
            {
                return null;
            }
            try
            {
                return await use(new OpenFile(size, file)).ConfigureAwait(false);
            }
            catch (IOException e)
            {
                throw Dir.Translate(e, path)!;
            }
            finally
            {
                file.Dispose();
            }
        });

    /// <summary>What is at the path, or <c>null</c> if nothing is. The kind is never Link.</summary>
    internal Task<Stat?> StatAsync(string path) =>
        Task.Run(() =>
        {
            try
            {
                using var found = Lookups.Lookup(
                    Lookups.StateOf(this),
                    Lookups.ParsePath(path),
                    path,
                    followLeaf: true
                );
                return found.Dir.TryStatus(found.Leaf ?? ".")?.Stat;
            }
            catch (SecureFsException e) when (Lookups.IsAbsent(e))
            {
                return null;
            }
        });

    /// <summary>
    /// Calls visit for every entry below path, sorted, parents first. Links are reported and never entered.
    /// visit can return Skip to stay out of a directory, or Stop. A directory more than 128 levels down is refused.
    /// </summary>
    /// <param name="maxEntries">How many entries the call may list in all.</param>
    /// <param name="maxDepth">1 lists the directory itself. <c>null</c> is the whole tree.</param>
    internal Task WalkAsync(
        string path,
        IfUnlistable ifUnlistable,
        long? maxEntries,
        int? maxDepth,
        Func<Entry, Task<Verdict>> visit
    )
    {
        var entriesLeft = maxEntries ?? long.MaxValue;
        // An entry that was removed since it was listed is not a gap in the listing. The cap still ends the walk.
        bool Gone(SecureFsException e) =>
            e.Code == NotFound || (ifUnlistable == IfUnlistable.Skip && e.Code != LimitExceeded);
        T? Try<T>(Func<T> call)
        {
            try
            {
                return call();
            }
            catch (SecureFsException e) when (Gone(e))
            {
                return default;
            }
        }
        // False: the caller said stop.
        async Task<bool> Descend(Dir dir, List<string> names, int depth)
        {
            using var closing = dir;
            var listed = new List<Listed>();
            try
            {
                foreach (var entry in dir.List())
                {
                    if (entry.Text is { } temp && Lookups.TempName.IsMatch(temp))
                    {
                        continue;
                    }
                    // Only names that the other methods would take back, and that mean the same file when they do.
                    if (
                        entry.Text is null
                        || SecureFs.NameProblem(entry.Text, Native.IsWindows) != null
                    )
                    {
                        if (ifUnlistable == IfUnlistable.Refuse)
                        {
                            throw new SecureFsException(
                                InvalidPath,
                                path,
                                detail: "the directory has a name that cannot be listed"
                            );
                        }
                        continue;
                    }
                    if (--entriesLeft < 0)
                    {
                        throw new SecureFsException(LimitExceeded, path);
                    }
                    listed.Add(entry);
                }
            }
            // The portable lookup only finds out here that a directory cannot be opened.
            catch (SecureFsException e) when (depth > 1 && Gone(e))
            {
                return true;
            }
            // By bytes, which is also by code point. A string comparison here goes by UTF-16 units.
            listed.Sort((a, b) => a.Name.Z.AsSpan().SequenceCompareTo(b.Name.Z));
            foreach (var name in listed.Select(entry => entry.Text!))
            {
                if (Try<Status?>(() => dir.Status(name)) is not { } status)
                {
                    continue;
                }
                var verdict = await visit(status.Entry(string.Join("/", names.Append(name))))
                    .ConfigureAwait(false);
                if (verdict == Verdict.Stop)
                {
                    return false;
                }
                if (status.Kind != Kind.Dir || verdict == Verdict.Skip || depth >= maxDepth)
                {
                    continue;
                }
                if (depth > Lookups.MaxLevels)
                {
                    throw new SecureFsException(InvalidPath, path);
                }
                if (
                    Try(() => dir.Open(name, out _)) is { } child
                    && !await Descend(child, [.. names, name], depth + 1).ConfigureAwait(false)
                )
                {
                    return false;
                }
            }
            return true;
        }
        return Task.Run(async () =>
        {
            var names = Lookups.ParsePath(path);
            using var found = Lookups.Lookup(Lookups.StateOf(this), names, path, followLeaf: true);
            await Descend(Lookups.OpenLeafDir(found, path), names, 1).ConfigureAwait(false);
        });
    }

    /// <summary>Creates the file. If one is there already, Replace swaps it atomically and Refuse throws.</summary>
    internal Task WriteAsync(string path, byte[] data, IfExists ifExists) =>
        WriteAsync(path, new MemoryStream(data), null, ifExists);

    /// <param name="stream">
    /// A write that is refused before it starts never touches the stream, so the caller closes it.
    /// </param>
    /// <param name="cancellationToken">Handed to every read of the stream.</param>
    internal Task WriteAsync(
        string path,
        Stream stream,
        long? maxBytes,
        IfExists ifExists,
        CancellationToken cancellationToken = default
    ) =>
        Task.Run(
            async () =>
            {
                var state = Lookups.StateOf(this);
                var replace = ifExists == IfExists.Replace;
                using var found = Lookups.Lookup(
                    state,
                    Lookups.ParsePath(path),
                    path,
                    followLeaf: replace,
                    makeParents: true,
                    changes: true
                );
                if (found.Leaf is not { } leaf)
                {
                    throw new SecureFsException(replace ? NotAFile : Exists, path);
                }
                var existing = found.Dir.TryStatus(leaf);
                if (existing != null && !replace)
                {
                    throw new SecureFsException(Exists, path);
                }
                if (existing is { Kind: not Kind.File })
                {
                    throw new SecureFsException(NotAFile, path);
                }
                var mode =
                    state.KeepPermissions && existing is { } old
                        ? old.Mode & 0b111_111_111
                        : Lookups.FileMode;
                var data = new Data(stream, maxBytes ?? long.MaxValue, cancellationToken);
                await (
                    replace
                        ? Lookups.WriteViaTemp(found.Dir, leaf, mode, data, path)
                        : Lookups.WriteExclusive(found.Dir, leaf, mode, data, path)
                ).ConfigureAwait(false);
            },
            cancellationToken
        );

    /// <summary>Removes a file or a link.</summary>
    internal Task RemoveAsync(string path) =>
        Task.Run(() =>
        {
            using var found = Lookups.WithEntry(Lookups.StateOf(this), path);
            if (found.Dir.Status(found.Leaf!).Kind == Kind.Dir)
            {
                throw new SecureFsException(NotAFile, path);
            }
            found.Dir.Delete(found.Leaf!);
        });

    /// <summary>
    /// Removes what is at the path, with everything in it. Nothing there is no failure. Links are removed, not entered.
    /// The root itself is refused, and so is a directory more than 128 levels down.
    /// </summary>
    internal Task RemoveTreeAsync(string path) =>
        Task.Run(() =>
        {
            try
            {
                using var found = Lookups.WithEntry(Lookups.StateOf(this), path);
                Lookups.RemoveEntry(found.Dir, found.Leaf!);
            }
            catch (SecureFsException e) when (e.Code == NotFound) { }
        });

    /// <summary>Moves a file or directory. Refuses if the destination exists.</summary>
    internal Task RenameAsync(string from, string to) =>
        Task.Run(() =>
        {
            var state = Lookups.StateOf(this);
            using var source = Lookups.WithEntry(state, from);
            source.Dir.Status(source.Leaf!);
            using var target = Lookups.Lookup(
                state,
                Lookups.ParsePath(to),
                to,
                followLeaf: false,
                makeParents: true,
                changes: true
            );
            if (target.Leaf is null || target.Dir.TryStatus(target.Leaf) != null)
            {
                throw new SecureFsException(Exists, to);
            }
            source.Dir.Move(source.Leaf!, target.Dir, target.Leaf);
        });

    /// <summary>
    /// Writes a whole directory in this one, or nothing. One name, from anyone. Refuses if it exists at the start.
    /// maxEntries counts what the call creates, not what is handed in.
    /// </summary>
    internal Task<OwnedRoot> WriteTreeAsync(
        string name,
        IAsyncEnumerable<TreeEntry> entries,
        long? maxEntries,
        long? maxTotalBytes
    ) =>
        Task.Run(async () =>
        {
            var state = Lookups.StateOf(this);
            var entriesLeft = maxEntries ?? long.MaxValue;
            void Count()
            {
                if (--entriesLeft < 0)
                {
                    throw new SecureFsException(LimitExceeded, name);
                }
            }
            long[] budget = [maxTotalBytes ?? long.MaxValue];
            // The parent stays open throughout, so that the last step and the removal after a failure reach the
            // same directory.
            using var found = Lookups.Lookup(
                state,
                [Lookups.ParseName(name)],
                name,
                followLeaf: false,
                changes: true
            );
            if (found.Dir.TryStatus(name) != null)
            {
                throw new SecureFsException(Exists, name);
            }
            var temp = Lookups.NewTempName();
            found.Dir.MakeDirectory(temp);
            try
            {
                var staged = state with
                {
                    Floor = [.. found.Names.Take(found.Names.Length - 1), temp],
                };
                await foreach (var entry in entries.ConfigureAwait(false))
                {
                    using var at = Lookups.Lookup(
                        staged,
                        Lookups.ParsePath(entry.Path),
                        entry.Path,
                        followLeaf: false,
                        makeParents: true,
                        onMkdir: Count
                    );
                    if (at.Leaf is not { } leaf)
                    {
                        throw new SecureFsException(InvalidPath, entry.Path);
                    }
                    if (entry is not TreeFile file)
                    {
                        if (at.Dir.TryMakeDirectory(leaf))
                        {
                            Count();
                        }
                        continue;
                    }
                    Count();
                    await Lookups
                        .WriteExclusive(
                            at.Dir,
                            leaf,
                            file.Executable ? Lookups.ExecutableMode : Lookups.FileMode,
                            new Data(new MemoryStream(file.Content)),
                            entry.Path,
                            budget
                        )
                        .ConfigureAwait(false);
                }
                found.Dir.Move(temp, found.Dir, name);
            }
            catch
            {
                Lookups.Quietly(() => Lookups.RemoveEntry(found.Dir, temp));
                throw;
            }
            return new OwnedRoot(state with { Floor = found.Names, KeepPermissions = false });
        });

    /// <summary>
    /// A narrower root at a directory in this one, created if it is missing. One name, from anyone, and never a path.
    /// </summary>
    internal Task<Root> EnsureRootAsync(string name) =>
        Task.Run(() =>
        {
            var state = Lookups.StateOf(this);
            Lookups.ParseName(name);
            try
            {
                using var found = Lookups.Lookup(state, [name], name, followLeaf: true);
                Lookups.OpenLeafDir(found, name).Dispose();
                return new Root(state with { Floor = found.Names });
            }
            catch (SecureFsException e) when (e.Code == NotFound)
            {
                // The extra name is never touched: it makes the directory itself one of the parents to create.
                using var found = Lookups.Lookup(
                    state,
                    [name, Lookups.NewTempName()],
                    name,
                    followLeaf: false,
                    makeParents: true,
                    changes: true
                );
                return new Root(
                    state with
                    {
                        Floor = [.. found.Names.Take(found.Names.Length - 1)],
                    }
                );
            }
        });

    /// <summary>
    /// A new directory in this one. Refuses if anything is already there. One name, like EnsureRootAsync.
    /// </summary>
    internal Task<OwnedRoot> CreateRootAsync(string name) =>
        Task.Run(() =>
        {
            var state = Lookups.StateOf(this);
            using var found = Lookups.Lookup(
                state,
                [Lookups.ParseName(name)],
                name,
                followLeaf: false,
                changes: true
            );
            found.Dir.MakeDirectory(name);
            return new OwnedRoot(state with { Floor = found.Names, KeepPermissions = false });
        });

    /// <summary>
    /// The same root, refusing every change under these directories, by any path or link. Touches nothing.
    /// </summary>
    internal Root WithReadOnly(IEnumerable<TrustedPath> dirs)
    {
        var state = Lookups.StateOf(this);
        return new Root(
            state with
            {
                ReadOnly = [.. state.ReadOnly, .. dirs.Select(dir => dir.Value)],
            }
        );
    }

    /// <summary>
    /// Where something inside this root is on the host, for a process to be spawned on it.
    /// The process looks the path up again, so what was checked here holds for this instant only.
    /// </summary>
    internal Task<SubprocessPath> PathForSubprocessAsync(string path) =>
        Task.Run<SubprocessPath>(() =>
        {
            var state = Lookups.StateOf(this);
            using var found = Lookups.Lookup(
                state,
                Lookups.ParsePath(path),
                path,
                followLeaf: true
            );
            found.Dir.Status(found.Leaf ?? ".");
            return new CheckedPath(
                Path.Combine([Lookups.RealPath(state.Top, path), .. found.Names])
            );
        });
}

/// <summary>A root this process created. Only such a root can delete itself.</summary>
internal sealed class OwnedRoot : Root
{
    internal OwnedRoot(object state)
        : base(state) { }

    /// <summary>Removes the directory and everything in it.</summary>
    internal Task DestroyAsync() =>
        Task.Run(() =>
        {
            var state = Lookups.StateOf(this);
            var name = state.Floor.Last();
            var parent = state with { Floor = [.. state.Floor.Take(state.Floor.Length - 1)] };
            try
            {
                using var found = Lookups.Lookup(
                    parent,
                    [name],
                    "",
                    followLeaf: false,
                    changes: true
                );
                if (found.Dir.Status(name).Kind != Kind.Dir)
                {
                    throw new SecureFsException(NotADirectory, "");
                }
                Lookups.RemoveEntry(found.Dir, name);
            }
            catch (SecureFsException e) when (Lookups.IsAbsent(e)) { }
        });
}

/// <summary>
/// Where something in a Root is on the host, for a process. Its name may come from anyone, so it is no TrustedPath.
/// </summary>
internal abstract class SubprocessPath
{
    // Abstract and out of reach, so that no other file makes one from a string.
    private protected SubprocessPath(string path) => Value = path;

    internal string Value { get; }
}

file sealed class CheckedPath(string path) : SubprocessPath(path);

internal static class SecureFs
{
    /// <summary>
    /// A secret this program wrote, or <c>null</c> if there is none. Refused if anyone else can read or write it.
    /// </summary>
    internal static Task<byte[]?> ReadSecretFileAsync(TrustedPath path) =>
        Task.Run(() => Lookups.ReadChecked(path, 0b000_111_111, "chmod 600"));

    /// <summary>
    /// A file that decides where secrets go, or <c>null</c> if there is none. Refused if anyone else can change it.
    /// Synchronous, for use while an object is constructed.
    /// </summary>
    internal static byte[]? ReadConfigFile(TrustedPath path) =>
        Lookups.ReadChecked(path, 0b000_010_010, "chmod go-w");

    /// <summary>
    /// No checks and no caps. For a file that someone else puts in place and rotates, such as a projected token.
    /// </summary>
    internal static Task<byte[]?> ReadUncheckedFileAsync(TrustedPath path) =>
        Task.Run(() =>
        {
            try
            {
                return Directory.Exists(path.Value)
                    ? throw new SecureFsException(NotAFile, path.Value)
                    : Dir.Managed(path.Value, () => File.ReadAllBytes(path.Value));
            }
            catch (SecureFsException e) when (Lookups.IsAbsent(e))
            {
                return null;
            }
        });

    /// <summary>
    /// Owner-only from the first instant, replaced atomically. Missing parents are owner-only.
    /// A link there is replaced.
    /// </summary>
    internal static Task WriteSecretFileAsync(TrustedPath path, byte[] data) =>
        Task.Run(async () =>
        {
            var shown = path.Value;
            var parent = TrustedPath.Trust(Path.GetDirectoryName(shown) ?? shown);
            using var found = Lookups.Lookup(
                Lookups.StateOf(
                    await Root.EnsureAsync(parent, ReplacedFiles.OwnerOnly).ConfigureAwait(false)
                ),
                [Path.GetFileName(shown)],
                shown,
                followLeaf: false
            );
            var all = new Data(new MemoryStream(data));
            await Lookups
                .WriteViaTemp(found.Dir, found.Leaf!, Lookups.FileMode, all, shown)
                .ConfigureAwait(false);
            // So that the rename itself is on disk after a crash.
            found.Dir.Sync();
        });

    /// <summary>A file to send, read-only. The errors are .NET's own. The caller closes it.</summary>
    internal static Task<FileStream> OpenUploadFileAsync(TrustedPath path) =>
        Task.Run(() => File.OpenRead(path.Value));

    /// <summary>
    /// A response to save, written in place. A new file gets what the umask leaves of 0666. The errors are .NET's own.
    /// </summary>
    /// <param name="cancellationToken">Handed to every read of the stream.</param>
    internal static Task WriteDownloadFileAsync(
        TrustedPath path,
        Stream stream,
        IfExists ifExists,
        CancellationToken cancellationToken = default
    ) =>
        Task.Run(
            async () =>
            {
                var mode = ifExists == IfExists.Replace ? FileMode.Create : FileMode.CreateNew;
                using var file = new FileStream(path.Value, mode, FileAccess.Write);
                await stream
                    .CopyToAsync(file, Lookups.ReadChunkBytes, cancellationToken)
                    .ConfigureAwait(false);
            },
            cancellationToken
        );

    /// <summary>
    /// Where a trusted path leads, then where each link on the way sits. Missing names are kept as written.
    /// </summary>
    internal static Task<List<string>> ResolveTrustedAsync(string path) =>
        Task.Run(() => Lookups.WalkTrusted(path, path).Places);

    /// <summary>
    /// Whether a resolved host path is inside one of the directories. For the process module, so that both fold alike.
    /// </summary>
    internal static Task<Func<string, bool>> InsideAnyAsync(IEnumerable<TrustedPath> dirs) =>
        Task.Run<Func<string, bool>>(() =>
        {
            var prefixes = dirs.Select(dir => dir.Value)
                .Select(dir =>
                    Lookups.Fold(Lookups.SplitPath(Lookups.WalkTrusted(dir, dir).Places[0]))
                )
                .ToList();
            return resolved =>
                prefixes.Any(prefix =>
                    Lookups.StartsWith(Lookups.Fold(Lookups.SplitPath(resolved)), prefix)
                );
        });

    /// <summary>
    /// One spelling for the names that some file system takes for one entry. Only for refusing: it folds too much.
    /// </summary>
    internal static string FoldName(string name, bool windows)
    {
        var text = Lookups.HfsIgnored.Replace(name, "");
        try
        {
            text = text.Normalize(NormalizationForm.FormD);
        }
        // It throws on half a surrogate pair and on U+FFFE.
        catch (ArgumentException) { }
        // Lower case alone keeps the long s and the final sigma apart, upper case alone the capital sharp s.
        // No invariant mapping touches the dotless i.
        var folded = string.Concat(
            text.ToLowerInvariant()
                .ToUpperInvariant()
                .ToLowerInvariant()
                .Replace('\u0131', 'i')
                .Select(c => s_fullFolding.TryGetValue(c, out var folding) ? folding : c.ToString())
        );
        return windows ? folded.Split(':')[0].TrimEnd('.', ' ') : folded;
    }

    /// <summary>Status F of CaseFolding.txt in Unicode 17.0, less what the rest of FoldName folds.</summary>
    private static readonly Dictionary<char, string> s_fullFolding = (
        "\u00df=ss \u0149=\u02bcn \u0587=\u0565\u0582 \u1e9a=a\u02be \ufb00=ff \ufb01=fi \ufb02=fl \ufb03=ffi "
        + "\ufb04=ffl \ufb05=st \ufb06=st \ufb13=\u0574\u0576 \ufb14=\u0574\u0565 \ufb15=\u0574\u056b "
        + "\ufb16=\u057e\u0576 \ufb17=\u0574\u056d"
    )
        .Split(' ')
        .ToDictionary(entry => entry[0], entry => entry.Substring(2));

    /// <summary>Why a name from untrusted input is refused, or <c>null</c>.</summary>
    internal static string? NameProblem(string name, bool windows) =>
        // Half a surrogate pair is written to disk as U+FFFD, so two strings would name one file.
        Lookups.Unprintable.IsMatch(name)
            ? "the name has a character that cannot be shown"
        // What a listing leaves out, no input can name. Or an archive could plant what nobody sees.
        : Lookups.TempName.IsMatch(name) ? "the name is reserved for temporary files"
        : windows && Lookups.WindowsAlias.IsMatch(name)
            ? "Windows takes the name for another file or for a device"
        : null;

    /// <summary>
    /// For this module's tests only. anchoring: <c>null</c> picks by platform, false forces the portable lookup.
    /// beforeCall: runs right before each native call. Not 0: the call fails with that errno. uid: for the owner check.
    /// </summary>
    internal static void SetForTests(
        bool? anchoring,
        Func<string, int>? beforeCall = null,
        uint? uid = null
    ) => (Dir.Anchoring, Native.BeforeCall, Native.Uid) = (anchoring, beforeCall, uid);
}

/// <summary>
/// What a root is: a trusted directory, and the real names from there down to the root. Nothing is held open.
/// </summary>
file sealed record State(string Top, string[] Floor, bool KeepPermissions, string[] ReadOnly);

/// <summary>
/// Leaf: <c>null</c> for the root itself. Names: the real names from the top, after every link was resolved.
/// </summary>
file sealed record Found(Dir Dir, string? Leaf, string[] Names) : IDisposable
{
    public void Dispose() => Dir.Dispose();
}

file sealed record Data(
    Stream Stream,
    long MaxBytes = long.MaxValue,
    CancellationToken CancellationToken = default
);

file static class Lookups
{
    internal static List<string> Fold(IEnumerable<string> names) =>
        [.. names.Select(name => SecureFs.FoldName(name, Native.IsWindows))];

    internal static void CheckName(string name, string shown)
    {
        if (SecureFs.NameProblem(name, Native.IsWindows) is { } why)
        {
            throw new SecureFsException(InvalidPath, shown, detail: why);
        }
    }

    /// <summary>A relative path, as a list of names. The empty list is the root itself.</summary>
    internal static List<string> ParsePath(string path)
    {
        if (Encoding.UTF8.GetByteCount(path) > MaxPathBytes)
        {
            throw new SecureFsException(InvalidPath, path, detail: "the path is too long");
        }
        var parts = path.Split(s_separators);
        if (path.Length > 0 && parts[0].Length == 0)
        {
            throw new SecureFsException(InvalidPath, path, detail: "the path must be relative");
        }
        var names = new List<string>();
        foreach (var part in parts)
        {
            if (part.Length == 0 || part == ".")
            {
                continue;
            }
            // Collapsed before lookup, as Path.GetFullPath does: a/../b is b, whatever a is.
            if (part != "..")
            {
                names.Add(part);
            }
            else if (names.Count == 0)
            {
                throw new SecureFsException(EscapesRoot, path);
            }
            else
            {
                names.RemoveAt(names.Count - 1);
            }
        }
        if (names.Count > MaxLevels)
        {
            throw new SecureFsException(InvalidPath, path, detail: "the path is too long");
        }
        foreach (var name in names)
        {
            CheckName(name, path);
        }
        return names;
    }

    internal static string ParseName(string name)
    {
        if (name.Length == 0 || name == "." || name == ".." || name.IndexOfAny(s_separators) >= 0)
        {
            throw new SecureFsException(InvalidPath, name, detail: "one file name is expected");
        }
        CheckName(name, name);
        return name;
    }

    internal static string NewTempName()
    {
        var random = new byte[8];
        using var source = RandomNumberGenerator.Create();
        source.GetBytes(random);
        return ".secure-fs-tmp-" + string.Concat(random.Select(one => one.ToString("x2")));
    }

    internal static bool StartsWith(IEnumerable<string> names, IReadOnlyList<string> prefix) =>
        names.Take(prefix.Count).SequenceEqual(prefix);

    internal static List<string> SplitPath(string path) =>
        [.. path.Split(s_separators).Where(part => part.Length > 0 && part != ".")];

    // Kept outside the class so that no field, property or method can hand the path to a caller.
#pragma warning disable IDE0028 // The collection expression it asks for does not compile on netstandard2.0.
    internal static readonly ConditionalWeakTable<Root, State> States = new();
#pragma warning restore IDE0028

    internal static State StateOf(Root root) =>
        States.TryGetValue(root, out var state) ? state : throw new InvalidOperationException();

    /// <summary>Looks names up one at a time below the root and hands over the open parent of the last one.</summary>
    internal static Found Lookup(
        State state,
        IEnumerable<string> names,
        string shown,
        bool followLeaf,
        bool makeParents = false,
        bool changes = false,
        Action? onMkdir = null
    )
    {
        var floor = state.Floor.Length;
        var guard = changes && state.ReadOnly.Length > 0 ? ReadOnlyGuard(state, shown) : null;
        var parts = state.Floor.Concat(names).ToList();
        var links = 0;
        var steps = 0;
        void Follow(int i, string target)
        {
            if (i < floor || ++links > MaxLinks || Path.IsPathRooted(target))
            {
                throw new SecureFsException(EscapesRoot, shown);
            }
            var targetParts = SplitPath(target);
            foreach (var part in targetParts.Where(part => part != ".."))
            {
                CheckName(part, shown);
            }
            parts.RemoveAt(i);
            parts.InsertRange(i, targetParts);
        }
        while (true)
        {
            Dir? dir = null;
            var i = 0;
            try
            {
                dir = Dir.Host(shown).OpenTop(state.Top);
                var restart = false;
                for (; i < parts.Count && !restart; i++)
                {
                    var part = parts[i];
                    if (++steps > MaxSteps)
                    {
                        throw new SecureFsException(EscapesRoot, shown);
                    }
                    // Only a link's target has "..". What comes before it is real, so dropping one name is what the OS
                    // does.
                    if (part == "..")
                    {
                        if (i <= floor)
                        {
                            throw new SecureFsException(EscapesRoot, shown);
                        }
                        parts.RemoveRange(i - 1, 2);
                        restart = true;
                        continue;
                    }
                    // Everything before position i is real by the time this runs, so the comparison is on real names.
                    guard?.Invoke(parts.Take(i + 1), dir.TryStatus(part), false);
                    if (i == parts.Count - 1 && i >= floor)
                    {
                        if ((followLeaf ? dir.ReadLink(part) : null) is not { } leafLink)
                        {
                            break;
                        }
                        Follow(i, leafLink);
                        restart = true;
                        continue;
                    }
                    if (makeParents && i >= floor && dir.TryMakeDirectory(part))
                    {
                        onMkdir?.Invoke();
                    }
                    var child = dir.Open(part, out var link);
                    if (child is null)
                    {
                        Follow(i, link!);
                        restart = true;
                        continue;
                    }
                    dir.Dispose();
                    dir = child;
                }
                if (!restart)
                {
                    var leaf = parts.Count > floor ? parts.Last() : null;
                    guard?.Invoke(parts, dir.TryStatus(leaf ?? "."), true);
                    return new Found(dir, leaf, [.. parts]);
                }
            }
            catch (SecureFsException e) when (e.Code == NotADirectory && (dir is null || i < floor))
            {
                dir?.Dispose();
                throw new SecureFsException(
                    NotADirectory,
                    "",
                    detail: "the root is not a directory"
                );
            }
            catch
            {
                dir?.Dispose();
                throw;
            }
            dir.Dispose();
        }
    }

    /// <summary>For the root itself a second handle, because the caller closes what it is given.</summary>
    internal static Dir OpenLeafDir(Found found, string shown) =>
        found.Dir.Open(found.Leaf ?? ".", out _) ?? throw new SecureFsException(EscapesRoot, shown);

    /// <summary>
    /// Places: what ResolveTrustedAsync returns.
    /// Ups: each ".." on the way, as an entry of the directory it steps out of. Moving that directory moves the path.
    /// </summary>
    internal static (List<string> Places, List<string> Ups) WalkTrusted(string path, string shown)
    {
        var host = Dir.Host(shown);
        var (links, ups) = (new List<string>(), new List<string>());
        var at = Path.GetPathRoot(path) ?? "";
        var rest = new Stack<string>(Enumerable.Reverse(SplitPath(path.Substring(at.Length))));
        var steps = 0;
        while (rest.Count > 0)
        {
            if (++steps > MaxSteps)
            {
                throw new SecureFsException(Io, shown, "ELOOP");
            }
            var name = rest.Pop();
            // A link's target can contain "..", and so can a path that is handed over as written.
            var next = name == ".." ? Path.GetDirectoryName(at) ?? at : Path.Combine(at, name);
            if (name == "..")
            {
                ups.Add(at + Path.DirectorySeparatorChar + name);
            }
            if ((name == ".." ? null : host.ReadLink(next)) is not { } target)
            {
                at = next;
                continue;
            }
            links.Add(next);
            if (links.Count > MaxTrustedLinks)
            {
                throw new SecureFsException(Io, shown, "ELOOP");
            }
            var root = Path.IsPathRooted(target) ? Path.GetPathRoot(target)! : "";
            at = root.Length > 0 ? root : at;
            foreach (var part in Enumerable.Reverse(SplitPath(target.Substring(root.Length))))
            {
                rest.Push(part);
            }
        }
        return ([at, .. links], ups);
    }

    /// <summary>No managed call is realpath. As there, a path that leads to nothing is not found.</summary>
    internal static string RealPath(string path, string shown)
    {
        var real = WalkTrusted(path, shown).Places[0];
        Dir.Host(shown).Status(real);
        return real;
    }

    /// <summary>
    /// Refuses an entry, with its names counted from the top, that is inside a read-only directory.
    /// whole: or that contains one.
    /// Both sides are resolved first. Every link and every ".." that a read-only path goes through is read-only too.
    /// </summary>
    private static Action<IEnumerable<string>, Status?, bool> ReadOnlyGuard(
        State state,
        string shown
    )
    {
        // Some disks give an entry a second name, such as the short names of a Windows disk on Linux. So an entry counts
        // under the names of the first path that led to it. Windows itself has no such names left: ParsePath refuses
        // them.
        var known = new Dictionary<(long, long), List<string>>();
        List<string> Enter(List<string> parent, string name, Status? entry)
        {
            List<string> names = [.. parent, .. Fold([name])];
            if (entry?.Id is not { } id)
            {
                return names;
            }
            if (!known.TryGetValue(id, out var first))
            {
                known[id] = first = names;
            }
            return first;
        }
        var namesAt = new Dictionary<string, List<string>>();
        List<string> NamesOf(string path)
        {
            if (!namesAt.TryGetValue(path, out var names))
            {
                names = Path.GetDirectoryName(path) is { } up
                    ? Enter(NamesOf(up), Path.GetFileName(path), StatusOf(path))
                    : Fold(SplitPath(path));
                namesAt[path] = names;
            }
            return names;
        }
        Status? StatusOf(string path)
        {
            try
            {
                return Dir.Host(shown).TryStatus(path);
            }
            catch (SecureFsException e) when (e.Code is NotFound or NotADirectory)
            {
                return null;
            }
        }
        List<string> top;
        var dirs = new List<List<string>>();
        try
        {
            top = NamesOf(WalkTrusted(state.Top, shown).Places[0]);
            foreach (var path in state.ReadOnly)
            {
                var (places, ups) = WalkTrusted(path, shown);
                dirs.AddRange(places.Select(NamesOf));
                dirs.AddRange(
                    ups.Select<string, List<string>>(up =>
                        [.. NamesOf(Path.GetDirectoryName(up)!), ".."]
                    )
                );
            }
        }
        catch (SecureFsException)
        {
            throw new SecureFsException(
                ReadOnly,
                shown,
                detail: "a read-only directory could not be resolved"
            );
        }
        // What the names lead to so far, by their number. The lookup asks about each entry on the way in turn.
        var real = new Dictionary<int, List<string>> { [0] = top };
        return (names, entry, whole) =>
        {
            var last = names.Count();
            if (last > 0)
            {
                real[last] = Enter(real[last - 1], names.Last(), entry);
            }
            var target = real[last];
            if (dirs.Any(dir => StartsWith(target, dir) || (whole && StartsWith(dir, target))))
            {
                throw new SecureFsException(ReadOnly, shown);
            }
        };
    }

    internal static Stream OpenForReading(State state, string path, out long size)
    {
        using var found = Lookup(state, ParsePath(path), path, followLeaf: true);
        if (found.Leaf is null)
        {
            throw new SecureFsException(NotAFile, path);
        }
        var file = found.Dir.OpenFile(found.Leaf, out var status);
        size = status.Size;
        return file;
    }

    /// <summary>Reads to the end, not to the size stat reported: the file can grow in between.</summary>
    internal static byte[] ReadCapped(Stream file, long maxBytes, string shown)
    {
        using var all = new MemoryStream();
        var buffer = new byte[ReadChunkBytes];
        int count;
        while ((count = Dir.Managed(shown, () => file.Read(buffer, 0, buffer.Length))) > 0)
        {
            if (all.Length + count > maxBytes)
            {
                throw new SecureFsException(TooLarge, shown);
            }
            all.Write(buffer, 0, count);
        }
        return all.ToArray();
    }

    internal static byte[]? ReadChecked(TrustedPath path, int forbidden, string fix)
    {
        static string Octal(int mode) =>
            "0" + Convert.ToString(mode & 0b111_111_111, 8).PadLeft(3, '0');
        var shown = path.Value;
        try
        {
            using var file = Dir.Host(shown).OpenFile(shown, out var status, follow: true);
            // No managed call gives an owner, so it is known only from the anchored lookup and on macOS.
            // Windows has neither uids nor these mode bits.
            uint? uid = status.Uid is null ? null : Native.Uid ?? Native.geteuid();
            // A container that runs as the root user and reads a bind-mounted home is common.
            var ownerOk = uid is null or 0 || status.Uid == uid || status.Uid == 0;
            if (!ownerOk || (status.Mode & forbidden) != 0)
            {
                var found =
                    (uid is null ? "It has" : "It belongs to uid " + status.Uid + " with")
                    + " mode "
                    + Octal(status.Mode);
                var wanted =
                    (
                        uid is null
                            ? "It must have"
                            : "It must belong to uid " + uid + " or to the root user, with"
                    )
                    + " none of the bits "
                    + Octal(forbidden);
                throw new SecureFsException(
                    InsecurePermissions,
                    shown,
                    detail: found + ". " + wanted + ". Fix: " + (ownerOk ? fix : "chown " + uid)
                );
            }
            return ReadCapped(file, MaxCheckedBytes, shown);
        }
        catch (SecureFsException e) when (IsAbsent(e))
        {
            return null;
        }
    }

    internal static async Task WriteViaTemp(Dir dir, string leaf, int mode, Data data, string shown)
    {
        var temp = NewTempName();
        await WriteExclusive(dir, temp, mode, data, shown).ConfigureAwait(false);
        try
        {
            dir.Move(temp, dir, leaf);
        }
        catch (SecureFsException)
        {
            Quietly(() => dir.Delete(temp));
            throw;
        }
    }

    /// <summary>common: what is left of a limit on all the files of a tree together.</summary>
    internal static async Task WriteExclusive(
        Dir dir,
        string name,
        int mode,
        Data data,
        string shown,
        long[]? common = null
    )
    {
        var file = dir.CreateFile(name, mode);
        try
        {
            var budget = common ?? [data.MaxBytes];
            var buffer = new byte[ReadChunkBytes];
            int count;
#pragma warning disable CA1835 // The overload it asks for does not exist on netstandard2.0.
            while (
                (
                    count = await data
                        .Stream.ReadAsync(buffer, 0, buffer.Length, data.CancellationToken)
                        .ConfigureAwait(false)
                ) > 0
            )
#pragma warning restore CA1835
            {
                if ((budget[0] -= count) < 0)
                {
                    throw new SecureFsException(common != null ? LimitExceeded : TooLarge, shown);
                }
                Dir.Managed(shown, () => file.Write(buffer, 0, count));
            }
            // Not for an entry of a tree that is being staged: nothing syncs the rename that puts the tree in place.
            Dir.Finish(file, shown, sync: common is null);
        }
        catch
        {
            Quietly(file.Dispose);
            Quietly(() => dir.Delete(name));
            throw;
        }
    }

    /// <summary>For a call that removes or moves what is at the path. The root itself is refused.</summary>
    internal static Found WithEntry(State state, string path)
    {
        var found = Lookup(state, ParsePath(path), path, followLeaf: false, changes: true);
        if (found.Leaf != null)
        {
            return found;
        }
        found.Dispose();
        throw new SecureFsException(InvalidPath, path);
    }

    internal static void RemoveEntry(Dir dir, Name name, int depth = 1)
    {
        if (dir.Status(name).Kind != Kind.Dir)
        {
            dir.Delete(name);
            return;
        }
        // Each level holds a directory open.
        if (depth > MaxLevels + 1)
        {
            throw new SecureFsException(InvalidPath, dir.Shown);
        }
        using (var child = dir.Open(name, out _))
        {
            if (child is null)
            {
                dir.Delete(name);
                return;
            }
            foreach (var entry in child.List().ToList())
            {
                try
                {
                    RemoveEntry(child, entry.Name, depth + 1);
                }
                // Or RemoveTreeAsync would take an entry that someone else removed first for a missing tree, and leave
                // the rest.
                catch (SecureFsException e) when (e.Code == NotFound) { }
            }
        }
        dir.DeleteDirectory(name);
    }

    /// <summary>For what is done after a failure, which is the one to report.</summary>
    internal static void Quietly(Action call)
    {
        try
        {
            call();
        }
        catch (Exception e) when (e is SecureFsException or IOException) { }
    }

    /// <summary>
    /// A file that is not there, also because its parent is a file, is an ordinary answer. Every other refusal throws.
    /// So does a root that is itself no directory, which is the path "". Or a caller would take the root for gone.
    /// </summary>
    internal static bool IsAbsent(SecureFsException e) =>
        e.Code == NotFound || (e.Code == NotADirectory && e.Path.Length > 0);

    internal const int FileMode = 0b110_000_000; // 0600
    internal const int ExecutableMode = 0b111_000_000; // 0700, WriteTreeAsync entries only
    internal const int DirMode = 0b111_000_000; // 0700
    private const int MaxLinks = 8; // links followed in one lookup

    // Names looked at in one lookup. A link, and each ".." in its target, starts again from the top.
    private const int MaxSteps = 8192;

    // The OS limit for a path. The anchored lookup never hands the OS the whole path.
    internal const int MaxPathBytes = 4096;

    // Names in a path. WalkAsync and RemoveTreeAsync go one level deeper, for WriteTreeAsync's temporary directory.
    internal const int MaxLevels = 128;
    private const int MaxTrustedLinks = 40; // the kernel's limit, for a path the OS would resolve itself
    private const long MaxCheckedBytes = 1024 * 1024; // ReadSecretFileAsync and ReadConfigFile
#pragma warning disable SYSLIB1045 // GeneratedRegex does not exist on netstandard2.0.
    internal static readonly Regex TempName = new(@"\A\.secure-fs-tmp-[0-9a-f]{16}\z");
    private static readonly char[] s_separators = Native.IsWindows ? ['\\', '/'] : ['/'];

    // A trailing dot or space, a colon, a short name, a device with or without an extension.
    internal static readonly Regex WindowsAlias = new(
        @"[. ]\z|:|~[0-9]|\A(con|prn|aux|nul|(com|lpt)[1-9¹²³]|con(in|out)\$) *(\.|\z)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
    );

    // C0, DEL, C1, the line separators, the characters that reorder text, and half a surrogate pair.
    internal static readonly Regex Unprintable = new(
        @"[\x00-\x1f\x7f-\x9f\u061c\u200e\u200f\u2028-\u202e\u2066-\u2069]"
            + @"|[\ud800-\udbff](?![\udc00-\udfff])|(?<![\ud800-\udbff])[\udc00-\udfff]"
    );
    internal static readonly Regex HfsIgnored = new(
        @"[\u200c-\u200f\u202a-\u202e\u206a-\u206f\ufeff]"
    );
#pragma warning restore SYSLIB1045
    internal const int ReadChunkBytes = 64 * 1024;
}

/// <summary>
/// A directory reached during a lookup. Every operation on an entry goes through it.
/// Every failure is a SecureFsException that names Shown.
/// </summary>
file abstract class Dir(string shown) : IDisposable
{
    internal static bool? Anchoring;

    /// <summary>The path as the caller wrote it.</summary>
    internal string Shown { get; } = shown;

    /// <summary>Not a directory: names given to it are whole trusted paths. It holds nothing open.</summary>
    internal static Dir Host(string shown) =>
        Anchoring ?? Native.IsKnownSystem
            ? new AnchoredDir(new Descriptor(Native.AT_FDCWD, owns: false), shown)
            : new PlainDir("", shown);

    /// <summary>The child directory, or <c>null</c> and the link's target if the entry is a link.</summary>
    internal abstract Dir? Open(Name name, out string? link);

    /// <summary>For a trusted path.</summary>
    internal abstract Dir OpenTop(Name name);

    /// <summary><c>null</c>: no link is there.</summary>
    internal abstract string? ReadLink(Name name);

    /// <summary>Of the entry itself, never of what a link leads to. <c>null</c>: not there.</summary>
    internal abstract Status? TryStatus(Name name);

    /// <summary>False: something is there already.</summary>
    internal abstract bool TryMakeDirectory(Name name);

    /// <summary>A regular file, and the status of the open file. Anything else is refused.</summary>
    /// <param name="follow">For a trusted path. Otherwise a link is refused.</param>
    internal abstract Stream OpenFile(Name name, out Status status, bool follow = false);

    /// <summary>Exclusive. mode is set on the open file, which is owner-only until then.</summary>
    internal abstract Stream CreateFile(Name name, int mode);

    internal abstract void Delete(Name name);

    internal abstract void DeleteDirectory(Name name);

    /// <summary>rename(2): replaces a file, or an empty directory. A failure names to.Shown.</summary>
    internal abstract void Move(Name name, Dir to, Name toName);

    /// <summary>The directory itself, to the disk. Best effort: not every file system allows it.</summary>
    internal virtual void Sync() { }

    /// <summary>One at a time, so that a caller who stops takes no more of them from the OS.</summary>
    internal abstract IEnumerable<Listed> List();

    public abstract void Dispose();

    internal Status Status(Name name) =>
        TryStatus(name) ?? throw new SecureFsException(NotFound, Shown);

    internal void MakeDirectory(Name name)
    {
        if (!TryMakeDirectory(name))
        {
            throw new SecureFsException(Exists, Shown);
        }
    }

    /// <summary>
    /// To the disk if asked, and closed. Some network disks say only at the close that the data did not fit.
    /// </summary>
    internal static void Finish(Stream file, string shown, bool sync)
    {
        if (file is DescriptorStream native)
        {
            native.Finish(sync);
            return;
        }
        var managed = (FileStream)file;
        Managed(shown, () => managed.Flush(flushToDisk: sync && Native.IsWindows));
        // The flush to the disk of .NET itself does not say that it failed.
        if (sync && !Native.IsWindows)
        {
            Native.Sync(managed.SafeFileHandle, shown);
        }
        Managed(shown, managed.Dispose);
    }

    /// <summary>
    /// The errors of managed calls have host paths in their text, so they are translated.
    /// <c>null</c>: not an error of the file system.
    /// </summary>
    internal static SecureFsException? Translate(Exception e, string shown) =>
        e switch
        {
            FileNotFoundException or DirectoryNotFoundException => new(NotFound, shown),
            // Older runtimes have characters of their own that they refuse in a path.
            PathTooLongException or ArgumentException or NotSupportedException => new(
                InvalidPath,
                shown
            ),
            UnauthorizedAccessException => new(Io, shown, "EACCES"),
            // On Linux and macOS the HResult of a plain IOException is the errno.
            IOException when !Native.IsWindows && e.HResult is > 0 and < 200 => Native.Failure(
                e.HResult,
                shown
            ),
            // ERROR_FILE_EXISTS, ERROR_ALREADY_EXISTS.
            IOException when Native.IsWindows && (e.HResult & 0xFFFF) is 80 or 183 => new(
                Exists,
                shown
            ),
            IOException => new(Io, shown, "UNKNOWN"),
            _ => null,
        };

    internal static T Managed<T>(string shown, Func<T> call)
    {
        try
        {
            return call();
        }
        catch (Exception e) when (Translate(e, shown) is { } translated)
        {
            throw translated;
        }
    }

    internal static void Managed(string shown, Action call) =>
        Managed<object?>(
            shown,
            () =>
            {
                call();
                return null;
            }
        );
}

/// <summary>
/// A name as the bytes the OS is given, with the NUL. Only deleting meets one that is not valid UTF-8.
/// </summary>
file readonly record struct Name(byte[] Z)
{
    internal string Text => Encoding.UTF8.GetString(Z, 0, Z.Length - 1);

    public static implicit operator Name(string text) => new(Encoding.UTF8.GetBytes(text + "\0"));
}

/// <summary>
/// What lstat or fstat says. Mode has the type bits. Uid, and Id, the device and the inode number, are <c>null</c>
/// where they are not known.
/// </summary>
file readonly record struct Status(
    int Mode,
    long Size,
    long MtimeNs,
    long CtimeNs,
    uint? Uid = null,
    (long, long)? Id = null
)
{
    internal Kind Kind =>
        (Mode & 0xF000) switch
        {
            0x8000 => Kind.File,
            0x4000 => Kind.Dir,
            0xA000 => Kind.Link,
            _ => Kind.Other,
        };

    private bool Executable => (Mode & 0b001_000_000) != 0;

    internal Stat Stat => new(Kind, Size, MtimeNs, CtimeNs, Executable);

    internal Entry Entry(string path) => new(path, Kind, Size, MtimeNs, CtimeNs, Executable);
}

/// <summary>An entry of a listing. Text is <c>null</c> where no string names the entry.</summary>
file sealed record Listed(Name Name, string? Text);

/// <summary>Linux: names resolve against an open descriptor, so a swapped parent cannot redirect them.</summary>
file sealed class AnchoredDir : Dir
{
    private readonly Descriptor _fd;

    internal AnchoredDir(Descriptor fd, string shown)
        : base(shown) => _fd = fd;

    public override void Dispose() => _fd.Dispose();

    /// <summary>What Native.Call answered, if that is no errno.</summary>
    private long Must(long result) => result >= 0 ? result : throw Native.Failure(-result, Shown);

    internal override Dir? Open(Name name, out string? link)
    {
        var fd = Native.Open(_fd, name, Native.O_RDONLY | Native.O_DIRECTORY | Native.O_NOFOLLOW);
        link = -fd is Native.ELOOP or Native.ENOTDIR ? ReadLink(name) : null;
        return link is null ? new AnchoredDir(new Descriptor(Must(fd)), Shown) : null;
    }

    internal override Dir OpenTop(Name name) =>
        new AnchoredDir(
            new Descriptor(Must(Native.Open(_fd, name, Native.O_RDONLY | Native.O_DIRECTORY))),
            Shown
        );

    internal override string? ReadLink(Name name) =>
        Native.ReadLink(
            "readlinkat",
            buffer => Native.readlinkat(_fd, name.Z, buffer, buffer.Length),
            Shown
        );

    internal override Status? TryStatus(Name name)
    {
        var result = Native.Status(_fd, name, Native.AT_SYMLINK_NOFOLLOW, out var status);
        if (-result == Native.ENOENT)
        {
            return null;
        }
        Must(result);
        return status;
    }

    internal override bool TryMakeDirectory(Name name)
    {
        var result = Native.Call("mkdirat", () => Native.mkdirat(_fd, name.Z, Lookups.DirMode));
        return -result != Native.EEXIST && Must(result) == 0;
    }

    internal override Stream OpenFile(Name name, out Status status, bool follow = false)
    {
        var fd = new Descriptor(
            Must(
                Native.Open(
                    _fd,
                    name,
                    Native.O_RDONLY | Native.O_NONBLOCK | (follow ? 0 : Native.O_NOFOLLOW)
                )
            )
        );
        var result = Native.Status(fd, "", Native.AT_EMPTY_PATH, out status);
        if (result == 0 && status.Kind == Kind.File)
        {
            return new DescriptorStream(fd, Shown, writable: false);
        }
        fd.Dispose();
        Must(result);
        throw new SecureFsException(NotAFile, Shown);
    }

    internal override Stream CreateFile(Name name, int mode)
    {
        var fd = new Descriptor(
            Must(
                Native.Open(
                    _fd,
                    name,
                    Native.O_WRONLY | Native.O_CREAT | Native.O_EXCL | Native.O_NOFOLLOW,
                    Lookups.FileMode
                )
            )
        );
        // On the handle, and before any data is in the file. Without it the file stays owner-only.
        var result =
            mode == Lookups.FileMode ? 0 : Native.Call("fchmod", () => Native.fchmod(fd, mode));
        if (result == 0 || Native.IsNotOnThisDisk(-result))
        {
            return new DescriptorStream(fd, Shown, writable: true);
        }
        fd.Dispose();
        _ = Native.unlinkat(_fd, name.Z, 0);
        throw Native.Failure(-result, Shown);
    }

    internal override void Delete(Name name) =>
        Must(Native.Call("unlinkat", () => Native.unlinkat(_fd, name.Z, 0)));

    internal override void DeleteDirectory(Name name) =>
        Must(Native.Call("unlinkat", () => Native.unlinkat(_fd, name.Z, Native.AT_REMOVEDIR)));

    internal override void Move(Name name, Dir to, Name toName)
    {
        var result = Native.Call(
            "renameat",
            () => Native.renameat(_fd, name.Z, ((AnchoredDir)to)._fd, toName.Z)
        );
        if (result < 0)
        {
            throw Native.Failure(-result, to.Shown);
        }
    }

    internal override void Sync() => _ = Native.fsync(_fd);

    internal override IEnumerable<Listed> List()
    {
        var buffer = new byte[32 * 1024];
        while (true)
        {
            var count = Must(
                Native.Call(
                    "getdents64",
                    () => Native.syscall(Native.GetDents64, _fd, buffer, buffer.Length)
                )
            );
            if (count == 0)
            {
                yield break;
            }
            // struct linux_dirent64: ino 8, off 8, reclen 2, type 1, name.
            for (var at = 0; at < count; at += BitConverter.ToUInt16(buffer, at + 16))
            {
                var end = Array.IndexOf(buffer, (byte)0, at + 19);
                var name = new Name(buffer.AsSpan(at + 19, end + 1 - (at + 19)).ToArray());
                if (name.Text is var text && text != "." && text != "..")
                {
                    yield return new Listed(
                        name,
                        ((Name)text).Z.SequenceEqual(name.Z) ? text : null
                    );
                }
            }
        }
    }
}

/// <summary>
/// Everywhere else: names resolve against a path whose components were each looked at.
/// Managed calls, but for what none of them does.
/// </summary>
file sealed class PlainDir(string path, string shown) : Dir(shown)
{
    public override void Dispose() { }

    private string At(Name name) =>
        path.Length == 0 ? name.Text : path + Path.DirectorySeparatorChar + name.Text;

    private void Managed(Action call) => Managed(Shown, call);

    internal override Dir? Open(Name name, out string? link)
    {
        link = ReadLink(name);
        return link != null ? null
            : Status(name).Kind == Kind.Dir ? new PlainDir(At(name), Shown)
            : throw new SecureFsException(NotADirectory, Shown);
    }

    /// <summary>By its real path: a managed call drops a "." at the end, so none looks through a link there.</summary>
    internal override Dir OpenTop(Name name)
    {
#if NET
        var real = Lookups.WalkTrusted(At(name), Shown).Places[0];
#else
        // On Windows ReadLink refuses every link, so the OS follows those on the way.
        var real = Native.IsWindows ? At(name) : Lookups.WalkTrusted(At(name), Shown).Places[0];
#endif
        return Status(real).Kind == Kind.Dir || Directory.Exists(real)
            ? new PlainDir(real, Shown)
            : throw new SecureFsException(NotADirectory, Shown);
    }

    internal override string? ReadLink(Name name)
    {
        if (!Native.IsWindows)
        {
            var at = ((Name)At(name)).Z;
            return Native.ReadLink(
                "readlink",
                buffer => Native.readlink(at, buffer, buffer.Length),
                Shown
            );
        }
#if NET
        return Managed(Shown, () => new FileInfo(At(name)).LinkTarget);
#else
        // No managed call reads a link's target before .NET 6, so no link can be shown to stay inside.
        return TryStatus(name)?.Kind == Kind.Link
            ? throw new SecureFsException(EscapesRoot, Shown)
            : null;
#endif
    }

    /// <summary>
    /// No managed call tells a FIFO, a socket or a device from a file, gives the change time, or is finer than 100 ns.
    /// </summary>
    internal override Status? TryStatus(Name name) =>
        Managed<Status?>(
            Shown,
            () =>
            {
                var info = new FileInfo(At(name));
                var attributes = info.Attributes;
                if ((int)attributes == -1)
                {
                    return null;
                }
                var type =
                    (attributes & FileAttributes.ReparsePoint) != 0 ? 0xA000
                    : (attributes & FileAttributes.Directory) != 0 ? 0x4000
                    : 0x8000;
#if NET
                var permissions = Native.IsWindows ? 0 : (int)info.UnixFileMode & 0b111_111_111;
#else
                var permissions = 0;
#endif
                var mtimeNs =
                    (info.LastWriteTimeUtc.Ticks - DateTimeOffset.FromUnixTimeSeconds(0).UtcTicks)
                    * 100;
                return new Status(
                    type | permissions,
                    type == 0x8000 ? info.Length : 0,
                    mtimeNs,
                    mtimeNs
                );
            }
        );

    internal override bool TryMakeDirectory(Name name)
    {
        // One call that fails where the name is taken, and that takes a mode on every runtime. No managed call does.
        if (!Native.IsWindows)
        {
            var result = Native.Call(
                "mkdir",
                () => Native.mkdir(((Name)At(name)).Z, Lookups.DirMode)
            );
            return result == 0
                || (-result == Native.EEXIST ? false : throw Native.Failure(-result, Shown));
        }
        if (TryStatus(name) != null)
        {
            return false;
        }
        Managed(() => Directory.CreateDirectory(At(name)));
        return true;
    }

    /// <summary>
    /// A FIFO passes for a file, so the open waits for a writer. Only a trusted file is looked at once it is open.
    /// </summary>
    internal override Stream OpenFile(Name name, out Status status, bool follow = false)
    {
        status = follow
            ? new Status(Directory.Exists(At(name)) ? 0x4000 : 0x8000, 0, 0, 0)
            : Status(name);
        if (status.Kind != Kind.File)
        {
            throw new SecureFsException(NotAFile, Shown);
        }
        var file = Managed(
            Shown,
            () =>
                new FileStream(
                    At(name),
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete,
                    1
                )
        );
        if (follow && Native.IsMacOS)
        {
            var result = Native.Status(file.SafeFileHandle, out status);
            if (result < 0)
            {
                file.Dispose();
                throw Native.Failure(-result, Shown);
            }
        }
#if NET
        else if (follow && !Native.IsWindows)
        {
            status = new Status(0x8000 | (int)File.GetUnixFileMode(file.SafeFileHandle), 0, 0, 0);
        }
#endif
        return file;
    }

    internal override Stream CreateFile(Name name, int mode) =>
        Managed(
            Shown,
            () =>
            {
#if NET
                var options = new FileStreamOptions
                {
                    Mode = FileMode.CreateNew,
                    Access = FileAccess.Write,
                    Share = FileShare.None,
                    BufferSize = 0,
                };
                if (!Native.IsWindows)
                {
                    options.UnixCreateMode = (UnixFileMode)Lookups.FileMode;
                }
                var file = new FileStream(At(name), options);
                var chmod = mode != Lookups.FileMode;
#else
                var file = new FileStream(
                    At(name),
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    1
                );
                // No call on this build creates with a mode, so until the next one the umask decides, on an empty file.
                // Nor does one read a mode: 0 stands for that of a replaced file, which keeps what the umask leaves.
                var chmod = mode != 0;
#endif
                var result =
                    chmod && !Native.IsWindows
                        ? Native.Call("fchmod", () => Native.fchmod(file.SafeFileHandle, mode))
                        : 0;
                if (result == 0 || Native.IsNotOnThisDisk(-result))
                {
                    return file;
                }
                file.Dispose();
                File.Delete(At(name));
                throw Native.Failure(-result, Shown);
            }
        );

    /// <summary>On Windows a link to a directory is deleted as a directory. That deletes the link alone.</summary>
    internal override void Delete(Name name) =>
        Managed(() =>
        {
            if (
                Native.IsWindows
                && (new FileInfo(At(name)).Attributes & FileAttributes.Directory) != 0
            )
            {
                Directory.Delete(At(name), recursive: false);
                return;
            }
            File.Delete(At(name));
        });

    internal override void DeleteDirectory(Name name) =>
        Managed(() => Directory.Delete(At(name), recursive: false));

    internal override void Move(Name name, Dir to, Name toName)
    {
        var (source, target) = (At(name), ((PlainDir)to).At(toName));
        // One call that moves or fails. File.Move copies onto another mount, and the copy goes through a link.
        if (!Native.IsWindows)
        {
            var result = Native.Call(
                "rename",
                () => Native.rename(((Name)source).Z, ((Name)target).Z)
            );
            if (result < 0)
            {
                throw Native.Failure(-result, to.Shown);
            }
            return;
        }
        // File.Move takes a link that leads to a directory for no file. Directory.Move moves the link itself.
        var isDirectory = Status(name).Kind != Kind.File && Directory.Exists(source);
        Managed(
            to.Shown,
            () =>
            {
                if (isDirectory)
                {
                    Directory.Move(source, target);
                    return;
                }
#if NET
                File.Move(source, target, overwrite: true);
#else
                if (File.Exists(target))
                {
                    File.Replace(source, target, null);
                }
                else
                {
                    File.Move(source, target);
                }
#endif
            }
        );
    }

    internal override IEnumerable<Listed> List()
    {
        var seen = new HashSet<string>();
        using var paths = Managed(
            Shown,
            () => Directory.EnumerateFileSystemEntries(path).GetEnumerator()
        );
        while (Managed(Shown, paths.MoveNext))
        {
            var name = Path.GetFileName(paths.Current);
            // Bytes that are not UTF-8 arrive as U+FFFD. Such a string does not lead back to the entry.
            var leadsBack = !name.Contains('\ufffd') || (seen.Add(name) && TryStatus(name) != null);
            yield return new Listed(name, leadsBack ? name : null);
        }
    }
}

/// <summary>A descriptor this file opened. Not SafeFileHandle, whose release differs between runtimes.</summary>
file sealed class Descriptor : SafeHandleMinusOneIsInvalid
{
    internal Descriptor(long fd, bool owns = true)
        : base(owns) => SetHandle(new IntPtr(fd));

    protected override bool ReleaseHandle() => Native.close(handle) == 0;
}

/// <summary>Not FileStream, which refuses a handle that was opened without blocking.</summary>
file sealed class DescriptorStream(Descriptor fd, string shown, bool writable) : Stream
{
    public override bool CanRead => !writable;
    public override bool CanWrite => writable;
    public override bool CanSeek => false;
    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    private int Transfer(byte[] buffer, int offset, int count)
    {
        // The native call is given an address, so what the caller says about its buffer is checked first.
        if (new ArraySegment<byte>(buffer, offset, count).Count == 0)
        {
            return 0;
        }
        var done = writable
            ? Native.Call("write", () => Native.write(fd, ref buffer[offset], count))
            : Native.Call("read", () => Native.read(fd, ref buffer[offset], count));
        return done >= 0 ? (int)done : throw Native.Failure(-done, shown);
    }

    public override int Read(byte[] buffer, int offset, int count) =>
        Transfer(buffer, offset, count);

    public override void Write(byte[] buffer, int offset, int count)
    {
        for (int done; count > 0; offset += done, count -= done)
        {
            done = Transfer(buffer, offset, count);
        }
    }

    public override void Flush() { }

    /// <summary>To the disk if asked, where the disk can do that, and closed.</summary>
    internal void Finish(bool sync)
    {
        if (sync)
        {
            Native.Sync(fd, shown);
        }
        var number = fd.DangerousGetHandle();
        fd.SetHandleAsInvalid();
        // Not made again when it was interrupted: the descriptor is closed by then.
        if (
            Native.close(number) != 0
            && Marshal.GetLastWin32Error() is var errno and not Native.EINTR
        )
        {
            throw Native.Failure(errno, shown);
        }
    }

    protected override void Dispose(bool disposing)
    {
        fd.Dispose();
        base.Dispose(disposing);
    }
}

/// <summary>
/// .NET has no call that resolves a name against an open directory, refuses to follow a link or opens without blocking.
/// Flags and layouts are those of Linux. P/Invoke cannot make a variadic call, such as openat, on Apple silicon.
/// </summary>
file static class Native
{
    internal const int ENOENT = 2;
    internal const int EINTR = 4;
    internal const int EEXIST = 17;
    internal const int ENOTDIR = 20;
    internal const int EINVAL = 22;
    internal const int ELOOP = 40;

    internal const int AT_FDCWD = -100;
    internal const int AT_SYMLINK_NOFOLLOW = 0x100;
    internal const int AT_REMOVEDIR = 0x200;
    internal const int AT_EMPTY_PATH = 0x1000;

    internal const int O_RDONLY = 0;
    internal const int O_WRONLY = 1;
    internal const int O_CREAT = 0x40;
    internal const int O_EXCL = 0x80;
    internal const int O_NONBLOCK = 0x800;
    private const int O_CLOEXEC = 0x80000; // a child process must not inherit a directory
#if NET
    [System.Runtime.Versioning.SupportedOSPlatformGuard("windows")]
#endif
    internal static readonly bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
    internal static readonly bool IsMacOS = RuntimeInformation.IsOSPlatform(OSPlatform.OSX);
    private static readonly bool s_isArm =
        RuntimeInformation.ProcessArchitecture == Architecture.Arm64;

    internal static readonly bool IsKnownSystem =
        RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
        && (s_isArm || RuntimeInformation.ProcessArchitecture == Architecture.X64);

    // These differ between x64 and Arm64.
    internal static readonly int O_DIRECTORY = s_isArm ? 0x4000 : 0x10000;
    internal static readonly int O_NOFOLLOW = s_isArm ? 0x8000 : 0x20000;
    private static readonly nint s_statx = s_isArm ? 291 : 332;
    internal static readonly nint GetDents64 = s_isArm ? 61 : 217;

#pragma warning disable SYSLIB1054 // LibraryImport does not exist on netstandard2.0.
    [DllImport("libc", SetLastError = true)]
    private static extern int openat(SafeHandle dir, byte[] path, int flags, int mode);

    [DllImport("libc", SetLastError = true)]
    internal static extern int mkdirat(SafeHandle dir, byte[] path, int mode);

    [DllImport("libc", SetLastError = true)]
    internal static extern int mkdir(byte[] path, int mode);

    [DllImport("libc", SetLastError = true)]
    internal static extern int unlinkat(SafeHandle dir, byte[] path, int flags);

    [DllImport("libc", SetLastError = true)]
    internal static extern int renameat(
        SafeHandle fromDir,
        byte[] from,
        SafeHandle toDir,
        byte[] to
    );

    [DllImport("libc", SetLastError = true)]
    internal static extern int rename(byte[] from, byte[] to);

    [DllImport("libc", SetLastError = true)]
    internal static extern nint readlinkat(SafeHandle dir, byte[] path, byte[] buffer, nint size);

    [DllImport("libc", SetLastError = true)]
    internal static extern nint readlink(byte[] path, byte[] buffer, nint size);

    [DllImport("libc", SetLastError = true)]
    internal static extern int fchmod(SafeHandle fd, int mode);

    [DllImport("libc", SetLastError = true)]
    internal static extern int fsync(SafeHandle fd);

    [DllImport("libc", SetLastError = true)]
    internal static extern nint read(SafeHandle fd, ref byte buffer, nint count);

    [DllImport("libc", SetLastError = true)]
    internal static extern nint write(SafeHandle fd, ref byte buffer, nint count);

    [DllImport("libc", SetLastError = true)]
    internal static extern int close(IntPtr fd);

    [DllImport("libc")]
    internal static extern uint geteuid();

    // statx has one layout on every architecture, which struct stat does not.
    // Through syscall, because musl before 1.2.5 and glibc before 2.28 have no wrapper.
    [DllImport("libc", SetLastError = true)]
    private static extern nint syscall(
        nint number,
        SafeHandle dir,
        byte[] path,
        nint flags,
        nint mask,
        byte[] buffer
    );

    // getdents64 has one layout too, which struct dirent does not.
    [DllImport("libc", SetLastError = true)]
    internal static extern nint syscall(nint number, SafeHandle fd, byte[] buffer, nint size);

    // For macOS. On x64 the plain name fills the old struct stat, with 32 bits of inode number. Arm64 has only the new.
    [DllImport("libc", SetLastError = true)]
    private static extern int fstat(SafeHandle fd, byte[] buffer);

    [DllImport("libc", EntryPoint = "fstat$INODE64", SetLastError = true)]
    private static extern int fstat64(SafeHandle fd, byte[] buffer);
#pragma warning restore SYSLIB1054

    internal static Func<string, int>? BeforeCall;
    internal static uint? Uid;

    /// <summary>What a native call returns, or minus its errno. A call that was interrupted is made again.</summary>
    internal static long Call(string name, Func<long> call)
    {
        while (true)
        {
            if (BeforeCall?.Invoke(name) is { } fault and not 0)
            {
                return -fault;
            }
            if (call() is var result and >= 0)
            {
                return result;
            }
            if (Marshal.GetLastWin32Error() is var errno and not EINTR)
            {
                return -errno;
            }
        }
    }

    internal static long Open(SafeHandle dir, Name name, int flags, int mode = 0) =>
        Call("openat", () => openat(dir, name.Z, flags | O_CLOEXEC, mode));

    internal static long Status(SafeHandle dir, Name name, int flags, out Status status)
    {
        var buffer = new byte[256];
        // 0x7ff: STATX_BASIC_STATS.
        var result = Call("statx", () => syscall(s_statx, dir, name.Z, flags, 0x7ff, buffer));
        long Time(int at) =>
            BitConverter.ToInt64(buffer, at) * 1_000_000_000
            + BitConverter.ToUInt32(buffer, at + 8);
        status = new Status(
            BitConverter.ToUInt16(buffer, 0x1c),
            BitConverter.ToInt64(buffer, 0x28),
            MtimeNs: Time(0x70),
            CtimeNs: Time(0x60),
            Uid: BitConverter.ToUInt32(buffer, 0x14),
            Id: (BitConverter.ToInt64(buffer, 0x88), BitConverter.ToInt64(buffer, 0x20))
        );
        return result;
    }

    /// <summary>Of an open file, on macOS: the layout is its struct stat.</summary>
    internal static long Status(SafeHandle file, out Status status)
    {
        var buffer = new byte[256];
        var result = Call("fstat", () => s_isArm ? fstat(file, buffer) : fstat64(file, buffer));
        status = new Status(
            BitConverter.ToUInt16(buffer, 4),
            0,
            0,
            0,
            Uid: BitConverter.ToUInt32(buffer, 16)
        );
        return result;
    }

    /// <summary><c>null</c>: no link is there.</summary>
    internal static string? ReadLink(string name, Func<byte[], long> call, string shown)
    {
        var buffer = new byte[Lookups.MaxPathBytes + 1];
        var count = Call(name, () => call(buffer));
        if (-count is EINVAL or ENOENT or ENOTDIR)
        {
            return null;
        }
        if (count < 0)
        {
            throw Failure(-count, shown);
        }
        var target = Encoding.UTF8.GetString(buffer, 0, (int)count);
        // In a string, bytes that are not UTF-8 are U+FFFD, which names another entry.
        return Encoding.UTF8.GetBytes(target).AsSpan().SequenceEqual(buffer.AsSpan(0, (int)count))
            ? target
            : throw new SecureFsException(
                InvalidPath,
                shown,
                detail: "a link on the way has a target that is not valid UTF-8"
            );
    }

    /// <summary>To the disk, where the disk can do that.</summary>
    internal static void Sync(SafeHandle file, string shown)
    {
        var result = Call("fsync", () => fsync(file));
        if (result < 0 && !IsNotOnThisDisk(-result))
        {
            throw Failure(-result, shown);
        }
    }

    /// <summary>
    /// From a step that some disks cannot do at all, such as network and FUSE mounts.
    /// EINVAL, ENOTSUP, EOPNOTSUPP and ENOSYS.
    /// </summary>
    internal static bool IsNotOnThisDisk(long errno) =>
        IsMacOS ? errno is EINVAL or 45 or 102 or 78 : errno is EINVAL or 95 or 38;

    internal static SecureFsException Failure(long errno, string shown) =>
        errno switch
        {
            ENOENT => new(NotFound, shown),
            EEXIST => new(Exists, shown),
            ENOTDIR => new(NotADirectory, shown),
            21 => new(NotAFile, shown), // EISDIR
            36 when !IsMacOS => new(InvalidPath, shown), // ENAMETOOLONG
            63 when IsMacOS => new(InvalidPath, shown),
            _ => new(
                Io,
                shown,
                errno switch
                {
                    1 => "EPERM",
                    5 => "EIO",
                    6 => "ENXIO",
                    13 => "EACCES",
                    EINVAL => "EINVAL",
                    23 => "ENFILE",
                    24 => "EMFILE",
                    28 => "ENOSPC",
                    ELOOP when !IsMacOS => "ELOOP",
                    62 when IsMacOS => "ELOOP",
                    _ => "UNKNOWN",
                }
            ),
        };
}
