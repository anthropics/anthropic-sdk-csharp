#if NET
#pragma warning disable SYSLIB1045, CA1845, CA1846, CA1859 // Advice on speed, which a test has no use for.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Anthropic.Core.SecureFileSystem;

namespace Anthropic.Tests.Core.SecureFileSystem;

/// <summary>Runs one case of cases.json.</summary>
internal static class RunCase
{
    private static readonly Regex s_tempName = new(@"\A\.secure-fs-tmp-[0-9a-f]{16}\z");

    internal static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) ? value.GetString() : null;

    internal static bool Has(JsonElement element, string name) =>
        element.TryGetProperty(name, out _);

    internal static long? Number(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetInt64()
            : null;

    internal static IEnumerable<JsonElement> Items(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) ? value.EnumerateArray() : [];

    private static string Show(object? value)
    {
        var text = value is JsonElement json ? json.GetRawText() : JsonSerializer.Serialize(value);
        return text.Length > 300 ? text.Substring(0, 300) + "..." : text;
    }

    internal static void Same(object? got, object? want, string what)
    {
        if (JsonSerializer.Serialize(got) != JsonSerializer.Serialize(want))
        {
            Assert.Fail(what + ": expected " + Show(want) + ", got " + Show(got));
        }
    }

    /// <summary>NotAFile is not-a-file in the table.</summary>
    internal static string Spelled(Enum code) =>
        Regex.Replace(code.ToString(), "(?<=.)[A-Z]", m => "-" + m.Value).ToLowerInvariant();

    private static T Enum<T>(JsonElement step, string name)
        where T : struct =>
        System.Enum.Parse<T>(Text(step, name)!.Replace("-", ""), ignoreCase: true);

    private static bool HasContent(JsonElement c) => Has(c, "text") || Has(c, "hex");

    private static byte[] BytesOf(JsonElement c)
    {
        var piece = Text(c, "hex") is { } hex
            ? Convert.FromHexString(hex)
            : Encoding.UTF8.GetBytes(Text(c, "text") ?? "");
        return [.. Enumerable.Repeat(piece, (int)(Number(c, "times") ?? 1)).SelectMany(one => one)];
    }

    private static void ExpectBytes(byte[] got, JsonElement want, string what)
    {
        if (!BytesOf(want).AsSpan().SequenceEqual(got))
        {
            var start = Show(Encoding.Latin1.GetString([.. got.Take(40)]));
            Assert.Fail($"{what}: expected {Show(want)}, got {got.Length} bytes {start}");
        }
    }

    private static byte[] RawBytes(string raw) =>
        Encoding.Latin1.GetBytes(
            Regex.Replace(
                raw,
                "%(..)",
                m => ((char)Convert.ToByte(m.Groups[1].Value, 16)).ToString()
            )
        );

    /// <summary>The temp directory of one case, and what the runner itself does to the disk.</summary>
    private sealed class Sandbox : IDisposable
    {
        internal string Base { get; } = Os.NewBase();
        internal Dictionary<string, Root> Roots { get; } = [];

        /// <summary>Temp names the case itself put there.</summary>
        internal HashSet<string> Planted { get; } = [];
        internal Dictionary<string, List<string>> Before { get; } = [];
        private readonly Dictionary<string, string?> _environment = [];

        internal string At(string relative) => Base + "/" + relative;

        internal void Make(JsonElement entry)
        {
            byte[] at =
            [
                .. Encoding.UTF8.GetBytes(Base + "/"),
                .. Text(entry, "rawPath") is { } raw
                    ? RawBytes(raw)
                    : Encoding.UTF8.GetBytes(Text(entry, "path")!),
            ];
            Os.MkdirAll([.. at.Take(Array.LastIndexOf(at, (byte)'/'))], Base.Length);
            if (Text(entry, "path") is { } path && s_tempName.IsMatch(Path.GetFileName(path)))
            {
                Planted.Add("./" + path);
            }
            var kind = Text(entry, "kind")!;
            switch (kind)
            {
                case "link":
                    Os.Symlink(Encoding.UTF8.GetBytes(Text(entry, "target")!), at);
                    return;
                case "hard-link":
                    Os.Link(Encoding.UTF8.GetBytes(At(Text(entry, "target")!)), at);
                    return;
                case "dir":
                    Os.MkdirAll(at, Base.Length);
                    break;
                case "file":
                    Os.WriteFile(at, BytesOf(entry));
                    break;
                case "fifo":
                    Os.Mkfifo(at);
                    break;
                default:
                    throw new InvalidOperationException("unknown kind " + Show(entry));
            }
            Os.Chmod(
                at,
                Convert.ToInt32(Text(entry, "mode") ?? (kind == "dir" ? "755" : "644"), 8)
            );
        }

        private void Host(JsonElement step)
        {
            switch (Text(step, "host"))
            {
                case "add":
                    foreach (var entry in Items(step, "entries"))
                    {
                        Make(entry);
                    }
                    break;
                case "remove":
                    _ =
                        Os.Status(At(Text(step, "path")!))
                        ?? throw new IOException("nothing is there");
                    Os.RemoveAll(At(Text(step, "path")!));
                    break;
                case "rename":
                    Os.Rename(At(Text(step, "from")!), At(Text(step, "to")!));
                    break;
                case "chmod":
                    Os.Chmod(
                        Encoding.UTF8.GetBytes(At(Text(step, "path")!)),
                        Convert.ToInt32(Text(step, "mode")!, 8)
                    );
                    break;
                case "umask":
                    _ = Os.umask(Convert.ToUInt32(Text(step, "mode")!, 8));
                    break;
                case "set-env" or "unset-env":
                    var name = Text(step, "name")!;
                    _environment.TryAdd(name, Environment.GetEnvironmentVariable(name));
                    Environment.SetEnvironmentVariable(name, Text(step, "value"));
                    break;
                default:
                    throw new InvalidOperationException("unknown host step " + Show(step));
            }
        }

        /// <summary>What the runner's own code does in the middle of a call.</summary>
        internal void During(IEnumerable<JsonElement> steps)
        {
            foreach (var step in steps)
            {
                if (Has(step, "host"))
                {
                    Host(step);
                    continue;
                }
                foreach (var a in step.GetProperty("check").EnumerateArray())
                {
                    Check(a);
                }
            }
        }

        internal void Check(JsonElement a)
        {
            var path = Text(a, "path")!;
            var at = At(path);
            var what = path + " is " + Text(a, "is");
            if (Text(a, "is") == "unchanged")
            {
                Same(Os.Snapshot(at), Before[path], what);
                return;
            }
            var status = Os.Status(at);
            Same(status?.Kind ?? "missing", Text(a, "is"), what);
            if (Text(a, "mode") is { } mode)
            {
                Same(status!.Value.Octal, mode, "mode of " + path);
            }
            if (HasContent(a))
            {
                ExpectBytes(Os.ReadFile(at), a, "content of " + path);
            }
            if (Has(a, "names"))
            {
                Same(
                    Os.Names(at),
                    Items(a, "names").Select(name => name.GetString()),
                    "names in " + path
                );
            }
            if (Text(a, "target") is { } target)
            {
                Same(new FileInfo(at).LinkTarget, target, "target of " + path);
            }
        }

        internal IEnumerable<string> LeftoverTempNames() =>
            Os.Snapshot(Base)
                .Select(line => line.Substring(0, line.IndexOf(' ')))
                .Where(name =>
                    s_tempName.IsMatch(Path.GetFileName(name)) && !Planted.Contains(name)
                );

        public void Dispose()
        {
            foreach (var (name, value) in _environment)
            {
                Environment.SetEnvironmentVariable(name, value);
            }
            Os.RemoveAll(Base);
        }
    }

    /// <summary>A string from its UTF-16 units in hex, for strings that JSON cannot be trusted to hold.</summary>
    private static string FromUtf16(string hex) =>
        string.Concat(hex.Chunk(4).Select(unit => (char)Convert.ToInt32(new string(unit), 16)));

    private static TrustedPath? Trusted(JsonElement t)
    {
        var at =
            Text(t, "trust") is { } path ? TrustedPath.Trust(path)
            : Text(t, "fromEnv") is { } variable ? TrustedPath.FromEnv(variable)
            : Has(t, "home") ? TrustedPath.Home()
            : throw new InvalidOperationException("unknown trusted path " + Show(t));
        foreach (
            var name in Items(t, "child")
                .Select(name => name.GetString()!)
                .Concat(Items(t, "childUtf16").Select(units => FromUtf16(units.GetString()!)))
        )
        {
            at = at!.Child(name);
        }
        return at;
    }

    /// <summary>Hands out one chunk per read.</summary>
    private sealed class Chunks(IEnumerable<string> chunks, Action atTheEnd) : MemoryStream
    {
        private readonly Queue<string> _left = new(chunks);

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (_left.TryDequeue(out var chunk))
            {
                return Encoding.UTF8.GetBytes(chunk, 0, chunk.Length, buffer, offset);
            }
            atTheEnd();
            return 0;
        }
    }

    private sealed record Streamed(long Size, byte[] Bytes);

    /// <summary>Makes the call a step describes.</summary>
    private static async Task<object?> Call(JsonElement step, Root root, Sandbox box)
    {
        var at = Text(step, "pathUtf16") is { } units ? FromUtf16(units) : Text(step, "path")!;
        TrustedPath The(string name) => Trusted(step.GetProperty(name))!;
        IEnumerable<TrustedPath> Dirs() => Items(step, "dirs").Select(dir => Trusted(dir)!);
        bool Windows() => step.GetProperty("windows").GetBoolean();
        switch (Text(step, "call"))
        {
            case "trusted-path":
                return Trusted(step.GetProperty("trusted"));
            case "root-at":
                return Root.At(The("dir"), Enum<ReplacedFiles>(step, "replacedFiles"));
            case "root-ensure":
                return await Root.EnsureAsync(
                    The("dir"),
                    Enum<ReplacedFiles>(step, "replacedFiles")
                );
            case "locate":
            {
                var found = await Root.LocateAsync(
                    [.. Dirs()],
                    at,
                    Enum<ReplacedFiles>(step, "replacedFiles")
                );
                if (Text(step, "as") is { } name)
                {
                    box.Roots[name] = found.Root;
                }
                return found.Path;
            }
            case "read-secret-file":
                return await SecureFs.ReadSecretFileAsync(The("file"));
            case "read-config-file":
                // Off this thread, so that a call that blocks runs into the time limit of the test.
                return await Task.Run(() => SecureFs.ReadConfigFile(The("file")));
            case "read-unchecked-file":
                return await SecureFs.ReadUncheckedFileAsync(The("file"));
            case "write-secret-file":
                await SecureFs.WriteSecretFileAsync(The("file"), BytesOf(step));
                return null;
            case "open-upload-file":
            {
                using var file = await SecureFs.OpenUploadFileAsync(The("file"));
                using var got = new MemoryStream();
                await file.CopyToAsync(got);
                return got.ToArray();
            }
            case "write-download-file":
                await SecureFs.WriteDownloadFileAsync(
                    The("file"),
                    new MemoryStream(BytesOf(step)),
                    Enum<IfExists>(step, "ifExists")
                );
                return null;
            case "read":
                return await root.ReadAsync(at, Number(step, "maxBytes"));
            case "read-stream":
                return await root.ReadStreamAsync(
                    at,
                    async file =>
                    {
                        using var got = new MemoryStream();
                        if (!step.TryGetProperty("readChunks", out var read) || read.GetBoolean())
                        {
                            await file.Content.CopyToAsync(got);
                        }
                        return new Streamed(file.Size, got.ToArray());
                    }
                );
            case "stat":
                return await root.StatAsync(at);
            case "walk":
            {
                var entries = new List<Entry>();
                await root.WalkAsync(
                    at,
                    Enum<IfUnlistable>(step, "ifUnlistable"),
                    Number(step, "maxEntries"),
                    (int?)Number(step, "maxDepth"),
                    async entry =>
                    {
                        await Task.Yield();
                        entries.Add(entry);
                        if (entry.Path == Text(step, "duringAt"))
                        {
                            box.During(Items(step, "during"));
                        }
                        return entry.Path == Text(step, "stopAt") ? Verdict.Stop
                            : Items(step, "skipAt").Any(skip => skip.GetString() == entry.Path)
                                ? Verdict.Skip
                            : Verdict.Continue;
                    }
                );
                return entries;
            }
            case "write" when Has(step, "chunks"):
                await root.WriteAsync(
                    at,
                    new Chunks(
                        Items(step, "chunks").Select(chunk => chunk.GetString()!),
                        () => box.During(Items(step, "during"))
                    ),
                    Number(step, "maxBytes"),
                    Enum<IfExists>(step, "ifExists")
                );
                return null;
            case "write":
                await root.WriteAsync(at, BytesOf(step), Enum<IfExists>(step, "ifExists"));
                return null;
            case "remove":
                await root.RemoveAsync(at);
                return null;
            case "remove-tree":
                await root.RemoveTreeAsync(at);
                return null;
            case "rename":
                await root.RenameAsync(Text(step, "from")!, Text(step, "to")!);
                return null;
            case "write-tree":
            {
                async IAsyncEnumerable<TreeEntry> Entries()
                {
                    foreach (var e in Items(step, "entries"))
                    {
                        await Task.Yield();
                        if (Has(e, "host") || Has(e, "check"))
                        {
                            box.During([e]);
                        }
                        else if (Text(e, "kind") == "dir")
                        {
                            yield return new TreeDir(Text(e, "path")!);
                        }
                        else
                        {
                            yield return new TreeFile(
                                Text(e, "path")!,
                                e.GetProperty("executable").GetBoolean(),
                                BytesOf(e)
                            );
                        }
                    }
                }
                return await root.WriteTreeAsync(
                    at,
                    Entries(),
                    Number(step, "maxEntries"),
                    Number(step, "maxTotalBytes")
                );
            }
            case "ensure-root":
                return await root.EnsureRootAsync(at);
            case "create-root":
                return await root.CreateRootAsync(at);
            case "with-read-only":
                return root.WithReadOnly(Dirs());
            case "path-for-subprocess":
                return (await root.PathForSubprocessAsync(at)).Value;
            case "inside-any":
                return (await SecureFs.InsideAnyAsync(Dirs()))(Text(step, "resolved")!);
            case "name-accepted":
                return SecureFs.NameProblem(Text(step, "name")!, Windows()) is null;
            case "same-name":
                return SecureFs.FoldName(Text(step, "a")!, Windows())
                    == SecureFs.FoldName(Text(step, "b")!, Windows());
            case "destroy":
                await ((OwnedRoot)root).DestroyAsync();
                return null;
            default:
                throw new InvalidOperationException("unknown call " + Show(step));
        }
    }

    private static void ExpectInfo(Stat got, JsonElement want, Sandbox box, string what)
    {
        if (Number(want, "size") is { } size)
        {
            Same(got.Size, size, "size of " + what);
        }
        if (want.TryGetProperty("executable", out var executable))
        {
            Same(got.Executable, executable.GetBoolean(), "executable bit of " + what);
        }
        if (Text(want, "sameTimesAs") is { } other)
        {
            var status = Os.Status(box.At(other))!.Value;
            Same(
                new[] { got.MtimeNs, got.CtimeNs },
                new[] { status.MtimeNs, status.CtimeNs },
                "times of " + what
            );
        }
    }

    private static void ExpectValue(JsonElement step, object? got, Sandbox box)
    {
        var want = step.GetProperty("expect");
        if (Has(want, "error"))
        {
            Assert.Fail("expected " + Show(want) + ", but it succeeded with " + Show(got));
        }
        if (Has(want, "absent"))
        {
            Assert.Null(got);
        }
        else if (Has(want, "ok"))
        {
            Assert.True(Text(step, "call") != "trusted-path" || got is TrustedPath);
        }
        else if (got is null)
        {
            Assert.Fail("expected " + Show(want) + ", got absent");
        }
        else if (Text(want, "root") is { } kind)
        {
            Assert.IsType<Root>(got, exactMatch: false);
            Same(got is OwnedRoot ? "owned" : "plain", kind, "kind of root");
        }
        else if (Text(want, "string") is { } text)
        {
            Same(got, text, "string");
        }
        else if (want.TryGetProperty("boolean", out var boolean))
        {
            Same(got, boolean.GetBoolean(), "boolean");
        }
        else if (want.TryGetProperty("stat", out var stat))
        {
            Same(Spelled(((Stat)got).Kind), Text(stat, "kind"), "kind");
            ExpectInfo((Stat)got, stat, box, Text(step, "path")!);
        }
        else if (Has(want, "entries"))
        {
            var (walked, wanted) = ((List<Entry>)got, Items(want, "entries").ToList());
            Same(
                walked.Select(e => Spelled(e.Kind) + " " + e.Path),
                wanted.Select(e => Text(e, "kind") + " " + Text(e, "path")),
                "entries"
            );
            foreach (var (entry, wantedEntry) in walked.Zip(wanted))
            {
                ExpectInfo(entry, wantedEntry, box, entry.Path);
            }
        }
        else if (HasContent(want) || Has(want, "size"))
        {
            if (Number(want, "size") is { } size)
            {
                Same(((Streamed)got).Size, size, "reported size");
            }
            if (HasContent(want))
            {
                ExpectBytes(
                    got is Streamed streamed ? streamed.Bytes : (byte[])got,
                    want,
                    "content"
                );
            }
        }
        else
        {
            throw new InvalidOperationException("unknown expectation " + Show(want));
        }
    }

    private static void ExpectError(JsonElement step, SecureFsException e, Sandbox box)
    {
        var want = step.GetProperty("expect");
        Same(Spelled(e.Code), Text(want, "error"), e.Message.Replace(box.Base, "<BASE>"));
        if (Text(want, "errno") is { } errno)
        {
            Same(e.Errno, errno, "errno");
        }
        if (Text(want, "errorPath") is { } errorPath)
        {
            Same(e.Path, errorPath, "path on the error");
        }
        if (Has(step, "on"))
        {
            Assert.DoesNotContain(box.Base, e.Message, StringComparison.Ordinal);
        }
        foreach (var part in Items(want, "messageHas"))
        {
            Assert.Contains(part.GetString()!, e.Message, StringComparison.Ordinal);
        }
        foreach (var part in Items(want, "messageLacks"))
        {
            Assert.DoesNotContain(part.GetString()!, e.Message, StringComparison.Ordinal);
        }
    }

    private static async Task RunStep(JsonElement step, Sandbox box)
    {
        if (Has(step, "host") || Has(step, "check"))
        {
            box.During([step]);
            return;
        }
        object? got;
        try
        {
            got = await Call(step, Text(step, "on") is { } on ? box.Roots[on] : null!, box);
        }
        catch (SecureFsException e)
        {
            ExpectError(step, e, box);
            return;
        }
        ExpectValue(step, got, box);
        if (Text(step, "as") is { } name && got is Root made)
        {
            box.Roots[name] = made;
        }
    }

    internal static async Task Run(JsonElement c, JsonElement fixtures)
    {
        using var box = new Sandbox();
        // The placeholder is filled in the text, before parsing. A temp directory's name needs no escaping in JSON.
        JsonElement Fill(JsonElement value) =>
            JsonDocument.Parse(value.GetRawText().Replace("$" + "{BASE}", box.Base)).RootElement;
        (c, fixtures) = (Fill(c), Fill(fixtures));
        foreach (
            var entry in Items(c, "fixtures")
                .SelectMany(name => fixtures.GetProperty(name.GetString()!).EnumerateArray())
                .Concat(Items(c, "tree"))
        )
        {
            box.Make(entry);
        }
        var steps = Items(c, "steps").ToList();
        // No case changes anything outside its roots.
        var outside = JsonDocument
            .Parse("""{ "path": "outside", "is": "unchanged" }""")
            .RootElement;
        var after = Items(c, "after").Append(outside).ToList();
        foreach (
            var path in steps
                .SelectMany(step => Items(step, "check"))
                .Concat(after)
                .Where(a => Text(a, "is") == "unchanged")
                .Select(a => Text(a, "path")!)
        )
        {
            box.Before[path] = Os.Snapshot(box.At(path));
        }
        for (var i = 0; i < steps.Count; i++)
        {
            try
            {
                await RunStep(steps[i], box);
            }
            catch (Exception e)
            {
                throw new InvalidOperationException(
                    $"step {i + 1} {Show(steps[i]).Replace(box.Base, "<BASE>")}",
                    e
                );
            }
        }
        foreach (var a in after)
        {
            box.Check(a);
        }
        string[] open = [box.Base, "/proc/" + Environment.ProcessId + "/mem"];
        Same(open.SelectMany(Os.OpenDescriptors), Array.Empty<string>(), "open descriptors");
        Same(box.LeftoverTempNames(), Array.Empty<string>(), "temp names left behind");
    }
}
#endif
