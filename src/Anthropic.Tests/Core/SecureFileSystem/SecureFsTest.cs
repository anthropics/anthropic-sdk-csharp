#if NET
#pragma warning disable CA1861 // Advice on speed, which a test has no use for.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core.SecureFileSystem;

namespace Anthropic.Tests.Core.SecureFileSystem;

/// <summary>
/// The tests set the umask, environment variables and the module's hook for tests, which the whole process shares.
/// </summary>
[CollectionDefinition("SecureFs", DisableParallelization = true)]
public class SecureFsCollection;

[Collection("SecureFs")]
public sealed class AnchoredLookupTest() : SecureFsTest(anchored: true);

[Collection("SecureFs")]
public sealed class PortableLookupTest() : SecureFsTest(anchored: false);

/// <summary>
/// The tests need fifos, mode bits, /proc and names that are not UTF-8, and have only been run on Linux.
/// </summary>
public abstract class SecureFsTest : IDisposable
{
    private const string TempPrefix = ".secure-fs-tmp-";

    private static readonly JsonElement s_table = JsonDocument
        .Parse(File.ReadAllText(Path.Combine(Here(), "cases.json"), Encoding.UTF8))
        .RootElement;

    private readonly bool _anchored;
    private readonly uint _umask;
    private readonly string _base;
    private readonly Root _root;

    private static string Here([CallerFilePath] string file = "") => Path.GetDirectoryName(file)!;

    protected SecureFsTest(bool anchored)
    {
        Assert.SkipUnless(RuntimeInformation.IsOSPlatform(OSPlatform.Linux), "only on Linux");
        _anchored = anchored;
        // The modes the module sets must not depend on it.
        _umask = Os.umask(0);
        SecureFs.SetForTests(Anchoring);
        _base = Os.NewBase();
        Put("root/d/f", "inside");
        Put("root/a.txt", "A");
        _root = Root.At(At("root"), ReplacedFiles.KeepPermissions);
    }

    public void Dispose()
    {
        _ = Os.umask(_umask);
        SecureFs.SetForTests(null);
        Os.RemoveAll(_base);
        GC.SuppressFinalize(this);
    }

    public static TheoryData<string> AllCases() =>
        [.. s_table.GetProperty("cases").EnumerateArray().Select(c => RunCase.Text(c, "name")!)];

    // One broken open of a fifo blocks for ever.
    [Theory(Timeout = 60_000)]
    [MemberData(nameof(AllCases))]
    public async Task Case(string name)
    {
        // No managed call tells a fifo from a file, gives an owner, the change time or a time finer than 100 ns, or
        // takes a name that is no string.
        string[] unmet =
        [
            .. Os.geteuid() == 0 ? ["not-root-user"] : Array.Empty<string>(),
            .. _anchored
                ? ["portable-lookup"]
                : new[]
                {
                    "anchored-lookup",
                    "anchored-times",
                    "fifos",
                    "nanosecond-times",
                    "byte-names",
                    "file-owners",
                },
        ];
        var c = s_table
            .GetProperty("cases")
            .EnumerateArray()
            .Single(c => RunCase.Text(c, "name") == name);
        foreach (var need in RunCase.Items(c, "requires").Select(need => need.GetString()!))
        {
            Assert.SkipWhen(unmet.Contains(need), "needs " + need);
        }

        await RunCase.Run(c, s_table.GetProperty("fixtures"));
    }

    [Fact]
    public void AConfigFileThatTheRootUserOwnsIsRead()
    {
        Assert.SkipUnless(
            Os.Status("/etc/hostname") is { Kind: "file", Uid: 0 } status
                && (status.Mode & 0b000_010_010) == 0,
            "no /etc/hostname that only the root user can write"
        );

        var bytes = SecureFs.ReadConfigFile(TrustedPath.Trust("/etc/hostname"));

        Assert.Equal(File.ReadAllBytes("/etc/hostname"), bytes);
    }

    [Theory]
    [InlineData("another user", "insecure-permissions")]
    [InlineData("the root user", "ok")]
    public async Task AConfigFileThatSomeoneElseOwnsReadBy(string reader, string expected)
    {
        Assert.SkipUnless(_anchored, "no managed call gives an owner");
        var owner = Os.geteuid();
        Assert.SkipWhen(
            owner == 0 && reader != "the root user",
            "a file that the root user owns is fine for everyone"
        );
        Put("config", "");
        SecureFs.SetForTests(Anchoring, uid: reader == "the root user" ? 0 : owner + 1);

        var read = await Outcome(Task.Run(() => SecureFs.ReadConfigFile(At("config"))));

        Assert.Equal(expected, read);
    }

    [Fact]
    public async Task ANotFoundThatTheCallbackOfReadStreamThrowsDoesNotMeanThatThereIsNoFile()
    {
        var thrown = new SecureFsException(SecureFsErrorCode.NotFound, "elsewhere");

        var error = await Record.ExceptionAsync(() =>
            _root.ReadStreamAsync<string>("a.txt", _ => throw thrown)
        );

        Assert.Same(thrown, error);
    }

    [Fact]
    public async Task ReadOnlyAPathThroughALinkWhoseTargetIsNotValidUtf8RefusesEveryChange()
    {
        byte[] odd = [0xc3, 0x28];
        Os.Symlink("./"u8.ToArray(), [.. Encoding.UTF8.GetBytes(_base + "/root/"), .. odd]);
        Os.Symlink(odd, Encoding.UTF8.GetBytes(_base + "/root/to-odd"));
        var guarded = _root.WithReadOnly([At("root/to-odd")]);

        string[] outcomes =
        [
            await Outcome(guarded.WriteAsync("unrelated", "X"u8.ToArray(), IfExists.Replace)),
            await Outcome(guarded.EnsureRootAsync("unrelated")),
            await Outcome(guarded.ReadAsync("a.txt", 1000)),
            await Outcome(guarded.ReadAsync("to-odd/a.txt", 1000)),
            await Outcome(SecureFs.InsideAnyAsync([At("root/to-odd")])),
        ];

        Assert.Equal(["read-only", "read-only", "ok", "invalid-path", "invalid-path"], outcomes);
        Assert.Null(Os.Status(_base + "/root/unrelated"));
    }

    [Fact]
    public async Task RemoveTreeAnEntryThatSomeoneElseRemovesFirstIsNoFailureAndTheRestGoes()
    {
        Assert.SkipUnless(_anchored, ManagedCalls);
        Put("root/d/g", "");
        var listed = false;

        await WithCalls(
            op =>
            {
                listed |= op == "getdents64";
                if (listed && op == "statx")
                {
                    File.Delete(_base + "/root/d/f");
                }
                return 0;
            },
            () => _root.RemoveTreeAsync("d")
        );

        Assert.Null(Os.Status(_base + "/root/d"));
    }

    [Fact]
    public async Task TheTemporaryFileOfAReplacingWriteIsOwnerOnlyUntilItHasTheOldMode()
    {
        Assert.SkipUnless(_anchored, ManagedCalls);
        Put("root/d/f", "inside", 0b110_110_100);
        var seen = new List<string>();

        await WithCalls(
            op =>
            {
                if (op is "fchmod" or "write")
                {
                    var temp = Os.Names(_base + "/root/d")
                        .Single(name => name.StartsWith(TempPrefix));
                    seen.Add(op + " " + ModeOf("root/d/" + temp));
                }
                return 0;
            },
            () => _root.WriteAsync("d/f", "y"u8.ToArray(), IfExists.Replace)
        );

        Assert.Equal(["fchmod 600", "write 664"], seen);
        Assert.Equal("664", ModeOf("root/d/f"));
    }

    // On Linux EOPNOTSUPP is the number of ENOTSUP.
    [Theory]
    [InlineData("fsync", 22, "EINVAL")]
    [InlineData("fsync", 95, "ENOTSUP")]
    [InlineData("fsync", 38, "ENOSYS")]
    [InlineData("fchmod", 95, "ENOTSUP")]
    public async Task ADiskThatCannotDoAStepIsWrittenAllTheSame(string op, int errno, string _)
    {
        await WithCalls(
            Failing(op, errno),
            () => _root.WriteAsync("a.txt", "new"u8.ToArray(), IfExists.Replace)
        );

        Assert.Equal("new", File.ReadAllText(_base + "/root/a.txt"));
    }

    [Theory]
    [InlineData("fsync", 5, "EIO")]
    [InlineData("write", 28, "ENOSPC")]
    [InlineData("rename", 5, "EIO")]
    public async Task AReplacingWriteThatFailsLeavesTheOldFileAndNothingElse(
        string op,
        int errno,
        string name
    )
    {
        Assert.SkipWhen(!_anchored && op == "write", ManagedCalls);
        var before = State("root");

        var failed = await Outcome(
            WithCalls(
                Failing(op, errno),
                () => _root.WriteAsync("a.txt", "new"u8.ToArray(), IfExists.Replace)
            )
        );

        Assert.Equal("io " + name, failed);
        Assert.Equal(before, State("root"));
        Assert.Empty(Os.OpenDescriptors(_base));
    }

    public static TheoryData<string, string> Swaps() =>
        [
            .. from swapped in new[] { "the parent", "the entry", "the temporary name" }
            from op in Ops(null!).Keys
            where swapped != "the temporary name" || op is "write, replace" or "writeTree"
            select (swapped, op),
        ];

    [Theory]
    [MemberData(nameof(Swaps))]
    public async Task ALinkThatLeavesPutThereRightBeforeAnyOneOsCall(string swapped, string op)
    {
        Assert.SkipUnless(
            _anchored,
            "the portable lookup holds nothing in place, so there a swapped directory wins"
        );
        var parent = _base + "/root/d";
        void Fill(string dir, string tag)
        {
            foreach (var name in new[] { "f", "g", "h", "m", "t/u/x" })
            {
                Put(dir + "/" + name, tag);
            }
        }
        void Renew()
        {
            Os.RemoveAll(_base + "/root");
            Fill("root/d", "inside");
            // A mode that a replacing write has to set, and that nothing outside has.
            Put("root/d/g", "inside", 0b110_100_000);
            Put("root/top", "in");
        }
        Fill("outside", "OUTSIDE");
        Put("outside/only-outside", "");
        var before = State("outside");
        var (entry, run) = Ops(_root)[op];
        void Swap()
        {
            if (swapped == "the parent")
            {
                Os.Rename(parent, parent + ".was");
                File.CreateSymbolicLink(parent, "../outside");
                return;
            }
            foreach (
                var name in swapped == "the entry"
                    ? [entry]
                    : Os.Names(parent).Where(name => name.StartsWith(TempPrefix))
            )
            {
                // A directory for a directory: through a link to a file, a module that follows it would only fail.
                var alike = Os.Status(parent + "/" + name)?.Kind == "dir" ? "t" : "f";
                Os.RemoveAll(parent + "/" + name);
                File.CreateSymbolicLink(parent + "/" + name, "../../outside/" + alike);
            }
        }
        Renew();
        var calls = 0;
        await WithCalls(_ => 0 * ++calls, run);
        var wins = new List<string>();

        for (var k = 1; k <= calls; k++)
        {
            Renew();
            var (n, at, value) = (0, "", (string?)null);
            await Outcome(
                WithCalls(
                    call =>
                    {
                        if (++n == k)
                        {
                            at = call;
                            Swap();
                        }
                        return 0;
                    },
                    async () => value = await run()
                )
            );
            if (
                State("outside") != before
                || State("root").Contains(TempPrefix)
                || value?.Contains("OUTSIDE") == true
                || value?.Contains("only-outside") == true
            )
            {
                wins.Add($"call {k} ({at})");
            }
        }

        Assert.Empty(wins);
        Assert.Empty(Os.OpenDescriptors(_base));
    }

    /// <summary>For each call, the entry in d that it works on, and what comes back from the disk.</summary>
    private static Dictionary<string, (string Entry, Func<Task<string?>> Run)> Ops(Root root)
    {
        static Func<Task<string?>> Quiet(Func<Task> call) =>
            async () =>
            {
                await call();
                return null;
            };
        async Task<string?> Listed(IfUnlistable ifUnlistable)
        {
            var seen = new List<string>();
            await root.WalkAsync(
                "d",
                ifUnlistable,
                null,
                null,
                e =>
                {
                    seen.Add(e.Path + (e.Kind == Kind.File && e.Size == 7 ? " OUTSIDE" : ""));
                    return Task.FromResult(Verdict.Continue);
                }
            );
            return string.Join(",", seen);
        }
        Task<Root> D() => root.EnsureRootAsync("d");
        var data = "DATA"u8.ToArray();
        async IAsyncEnumerable<TreeEntry> Entries()
        {
            await Task.Yield();
            yield return new TreeFile("a/b", true, data);
            yield return new TreeFile("c", false, data);
        }
        return new()
        {
            ["read"] = (
                "f",
                async () => Encoding.UTF8.GetString(await root.ReadAsync("d/f", 1000) ?? [])
            ),
            ["readStream"] = (
                "f",
                () =>
                    root.ReadStreamAsync(
                        "d/f",
                        file => new StreamReader(file.Content).ReadToEndAsync()
                    )
            ),
            ["stat"] = ("f", async () => (await root.StatAsync("d/f"))?.Size == 7 ? "OUTSIDE" : ""),
            ["walk, skip"] = ("t", () => Listed(IfUnlistable.Skip)),
            ["walk, refuse"] = ("t", () => Listed(IfUnlistable.Refuse)),
            ["write, refuse"] = ("w", Quiet(() => root.WriteAsync("d/w", data, IfExists.Refuse))),
            ["write, replace"] = ("g", Quiet(() => root.WriteAsync("d/g", data, IfExists.Replace))),
            ["remove"] = ("h", Quiet(() => root.RemoveAsync("d/h"))),
            ["removeTree"] = ("t", Quiet(() => root.RemoveTreeAsync("d/t"))),
            ["rename, from"] = ("m", Quiet(() => root.RenameAsync("d/m", "got"))),
            ["rename, to"] = ("n", Quiet(() => root.RenameAsync("top", "d/n"))),
            ["createRoot"] = ("c", Quiet(async () => await (await D()).CreateRootAsync("c"))),
            ["ensureRoot"] = (
                "e",
                Quiet(async () =>
                    await (await (await D()).EnsureRootAsync("e")).EnsureRootAsync("e")
                )
            ),
            ["writeTree"] = (
                "i",
                Quiet(async () => await (await D()).WriteTreeAsync("i", Entries(), null, null))
            ),
            ["destroy"] = (
                "o",
                Quiet(async () => await (await (await D()).CreateRootAsync("o")).DestroyAsync())
            ),
            ["pathForSubprocess"] = ("f", Quiet(() => root.PathForSubprocessAsync("d/f"))),
        };
    }

    [Theory]
    [InlineData("a.txt")]
    [InlineData("new")]
    public async Task AWriteWhoseTokenIsCanceledLeavesNothing(string path)
    {
        var ifExists = path == "new" ? IfExists.Refuse : IfExists.Replace;
        var before = State("root");
        using var source = new CancellationTokenSource();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            WithCalls(
                _ =>
                {
                    source.Cancel();
                    return 0;
                },
                () => _root.WriteAsync(path, new MemoryStream([1]), null, ifExists, source.Token)
            )
        );

        Assert.Equal(before, State("root"));
        Assert.Empty(Os.OpenDescriptors(_base));
    }

    [Fact]
    public void AnOptionThatNobodySetIsTheStrictOne() =>
        Assert.Equal((ReplacedFiles.OwnerOnly, IfUnlistable.Refuse, IfExists.Refuse), default);

    private const string ManagedCalls =
        "the hook does not see the managed calls of the portable lookup";

    private bool? Anchoring => _anchored ? null : false;

    private TrustedPath At(string path) => TrustedPath.Trust(_base + "/" + path);

    private void Put(string path, string text, int mode = 0b110_100_100)
    {
        var at = Encoding.UTF8.GetBytes(_base + "/" + path);
        Os.MkdirAll([.. at.Take(Array.LastIndexOf(at, (byte)'/'))], _base.Length);
        Os.WriteFile(at, Encoding.UTF8.GetBytes(text));
        Os.Chmod(at, mode);
    }

    private string ModeOf(string path) => Os.Status(_base + "/" + path)!.Value.Octal;

    /// <summary>Everything at and below a directory, to compare.</summary>
    private string State(string path) => string.Join("\n", Os.Snapshot(_base + "/" + path));

    /// <summary>"ok", or the code of the refusal, with its errno if it has one.</summary>
    private static async Task<string> Outcome(Task call)
    {
        try
        {
            await call;
            return "ok";
        }
        catch (SecureFsException e)
        {
            return RunCase.Spelled(e.Code) + (e.Errno != null ? " " + e.Errno : "");
        }
    }

    /// <summary>
    /// before runs right before each native call of the module. It can change the disk, or return the errno that the
    /// call is to fail with.
    /// </summary>
    private async Task WithCalls(Func<string, int> before, Func<Task> run)
    {
        SecureFs.SetForTests(Anchoring, before);
        try
        {
            await run();
        }
        finally
        {
            SecureFs.SetForTests(Anchoring);
        }
    }

    /// <summary>The first call of op, or of its twin that takes a directory, fails with errno.</summary>
    private static Func<string, int> Failing(string op, int errno)
    {
        var done = false;
        return name =>
        {
            if ((name != op && name != op + "at") || done)
            {
                return 0;
            }
            done = true;
            return errno;
        };
    }
}

/// <summary>
/// The owner of a file comes from a native call of its own on macOS, so these run there too, on the lookup that a
/// program gets.
/// </summary>
[Collection("SecureFs")]
public sealed class FileOwnerTest : IDisposable
{
    private readonly string _base;

    public FileOwnerTest()
    {
        Assert.SkipUnless(
            RuntimeInformation.IsOSPlatform(OSPlatform.Linux)
                || RuntimeInformation.IsOSPlatform(OSPlatform.OSX),
            "only on Linux and macOS"
        );
        _base = Os.NewBase();
    }

    public void Dispose() => Directory.Delete(_base, recursive: true);

    private TrustedPath NewFile(int mode)
    {
        File.WriteAllText(_base + "/secret", "secret");
        Os.Chmod(Encoding.UTF8.GetBytes(_base + "/secret"), mode);
        return TrustedPath.Trust(_base + "/secret");
    }

    [Fact]
    public async Task ASecretFileOfThisUserIsRead()
    {
        var path = NewFile(0b110_000_000);

        var bytes = await SecureFs.ReadSecretFileAsync(path);

        Assert.Equal("secret", Encoding.UTF8.GetString(bytes!));
    }

    [Fact]
    public async Task ARefusalNamesTheOwnerAndTheMode()
    {
        var path = NewFile(0b110_000_100);

        var error = await Assert.ThrowsAsync<SecureFsException>(() =>
            SecureFs.ReadSecretFileAsync(path)
        );

        Assert.Equal(SecureFsErrorCode.InsecurePermissions, error.Code);
        Assert.Contains("It belongs to uid " + Os.geteuid() + " with mode 0604.", error.Message);
    }
}
#endif
