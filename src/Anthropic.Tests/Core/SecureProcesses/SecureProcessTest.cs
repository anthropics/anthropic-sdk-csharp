#if NET
#pragma warning disable CA1416 // The constructor passes every test over where this is not Linux.
#pragma warning disable CA1857 // The tests build their programs, so these paths are no constants.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core.SecureFileSystem;
using Anthropic.Core.SecureProcesses;
using static Anthropic.Tests.Core.SecureFileSystem.RunCase;
using static Anthropic.Tests.Core.SecureProcesses.Runner;
using Program = Anthropic.Core.SecureProcesses.Program;

namespace Anthropic.Tests.Core.SecureProcesses;

/// <summary>The cases set the environment variables of the whole process.</summary>
[CollectionDefinition("SecureProcess", DisableParallelization = true)]
public class SecureProcessCollection;

/// <summary>The tests read /proc and have only been run on Linux.</summary>
[Collection("SecureProcess")]
public sealed class SecureProcessTest : IClassFixture<Runner>, IAsyncLifetime
{
    private static readonly string[] s_areas = ["args", "env", "programs", "clean", "marker"];
    private static readonly Programs s_anywhere = Programs.NotInside([]);
    private readonly Runner _runner;
    private readonly List<Session> _sessions = [];
    private string _base = "";

    public SecureProcessTest(Runner runner)
    {
        Assert.SkipUnless(RuntimeInformation.IsOSPlatform(OSPlatform.Linux), "only on Linux");
        _runner = runner;
    }

    public async ValueTask InitializeAsync()
    {
        var made = Directory.CreateTempSubdirectory("secure-process-").FullName;
        _base = (await SecureFs.ResolveTrustedAsync(made))[0];
    }

    public async ValueTask DisposeAsync()
    {
        await Task.WhenAll(_sessions.Select(session => session.CloseAsync()));
        Directory.Delete(_base, true);
    }

    private static bool IsRunning(int pid)
    {
        try
        {
            var stat = File.ReadAllText("/proc/" + pid + "/stat");
            return !"ZX".Contains(stat[stat.LastIndexOf(')') + 2]);
        }
        catch (IOException)
        {
            return false;
        }
    }

    private static async Task Until(Func<bool> fact, string what)
    {
        for (var clock = Stopwatch.StartNew(); !fact(); await Task.Delay(10))
        {
            Assert.True(clock.Elapsed < Long, "never: " + what);
        }
    }

    private string Plant(string file, string body)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_base + "/" + file)!);
        File.WriteAllText(_base + "/" + file, "#!/bin/sh\n" + body + "\n");
        File.SetUnixFileMode(_base + "/" + file, (UnixFileMode)0b111_101_101);
        return _base + "/" + file;
    }

    private Task<Program> Script(string body) => s_anywhere.AtAsync(Plant("bin/script", body));

    private Task<RunResult> Run(
        Program program,
        Args args,
        EitherPath? cwd = null,
        TimeSpan? timeout = null,
        int maxBytes = 1000,
        Dictionary<int, string>? exits = null,
        CancellationToken? cancellationToken = null
    ) =>
        SecureProcess.RunAsync(
            program,
            args,
            cwd ?? TrustedPath.Trust(_base),
            timeout ?? Long,
            maxBytes,
            exits ?? new() { [0] = "ok" },
            cancellationToken ?? TestContext.Current.CancellationToken
        );

    /// <summary>Closed when the test is over, however it ends.</summary>
    private Session SessionOf(Program program, Env? env = null, string? cwd = null)
    {
        _sessions.Add(
            Session.Start(
                program,
                Args.Of($""),
                env ?? Env.Exactly(new Dictionary<string, string>()),
                TrustedPath.Trust(cwd ?? _base)
            )
        );
        return _sessions[^1];
    }

    private async Task<Session> Shell(Env? env = null, string? cwd = null) =>
        SessionOf(await s_anywhere.AtAsync("/bin/sh"), env, cwd);

    /// <summary>What ends an exchange of a shell.</summary>
    private static string End(string marker) => $"echo {marker} $?; echo {marker} >&2\n";

    private static async Task<string> Ask(Session session, string command)
    {
        var answer = await session.ExchangeAsync(m => command + "; " + End(m), 100, Long);
        return ((Exchange.Whole)answer).Stdout.Trim();
    }

    /// <summary>What the file in the base holds, once it holds that many lines.</summary>
    private async Task<string[]> Written(string file, int lines = 1)
    {
        string[] text = [];
        await Until(
            () =>
                File.Exists(_base + "/" + file)
                && (text = File.ReadAllText(_base + "/" + file).Split('\n')).Length == lines + 1,
            lines + " lines in " + file
        );
        return text;
    }

    private static Task<SecureProcessException> Failure(Func<Task> call) =>
        Assert.ThrowsAsync<SecureProcessException>(call);

    private static string Uncalled(string marker) =>
        throw new InvalidOperationException("input was called");

    /// <summary>
    /// Starts this assembly again, as a host process of its own that runs the one test that is named.
    /// Said: what that test wrote after "said: ", or all the output if there is no such line.
    /// </summary>
    private static async Task<(int Code, string Said)> Host(string test, params string[] wrap)
    {
        using var host = Process.Start(
            new ProcessStartInfo(
                "/bin/sh",
                [
                    "-c",
                    "exec \"$@\" 2>&1",
                    "sh",
                    .. wrap,
                    "dotnet",
                    "exec",
                    typeof(SecureProcessTest).Assembly.Location,
                    "-explicit",
                    "only",
                    "-method",
                    typeof(SecureProcessTest).FullName + "." + test,
                ]
            )
            {
                RedirectStandardOutput = true,
            }
        )!;
        var output = await host.StandardOutput.ReadToEndAsync();
        await host.WaitForExitAsync();
        var said = output.Split('\n').LastOrDefault(line => line.Contains("said: "));
        return (host.ExitCode, said?.Split("said: ")[1] ?? output);
    }

    /// <summary>With the directories taken away first, because nothing runs after the exit.</summary>
    private async Task Exit()
    {
        await _runner.DisposeAsync();
        Directory.Delete(_base, true);
        Environment.Exit(3);
    }

    private static async Task<string> Unshared(string test)
    {
        var (_, said) = await Host(test, "unshare", "-Urm");
        Assert.SkipWhen(
            said.Contains("unshare:") || said.Contains("mount:"),
            "this machine does not allow it"
        );
        return said;
    }

    /// <summary>
    /// Puts a /proc of our own making over the real one. self: the number that it has for this process.
    /// The processes are not what it says, so a signal reaches one only by its own number.
    /// </summary>
    private static void FillProc(int self, params (int Pid, int Ppid)[] rows)
    {
        using var mount = Process.Start("/bin/sh", ["-c", "mount -t tmpfs none /proc"]);
        mount.WaitForExit();
        foreach (var (pid, ppid) in rows.Prepend((self, 1)))
        {
            var dir = Directory.CreateDirectory("/proc/" + (pid == self ? "self" : pid));
            File.WriteAllText(
                dir + "/stat",
                $"{pid} (x) S {ppid} {pid} {pid}" + string.Concat(Enumerable.Repeat(" 1", 20))
            );
        }
    }

    public static TheoryData<string, string> AllCases()
    {
        using var table = JsonDocument.Parse(File.ReadAllText(Table));
        return
        [
            .. from area in s_areas
            from c in table.RootElement.GetProperty(area).EnumerateArray()
            select (area, c.GetProperty("name").GetString()!),
        ];
    }

    [Theory]
    [MemberData(nameof(AllCases))]
    public async Task Case(string area, string name)
    {
        var (got, want) = await _runner.Run(area, name);

        Same(got, want, name);
    }

    [Fact]
    public async Task WhatPathForSubprocessReturnsIsAWorkingDirectoryOrAnArgument()
    {
        Plant("work/tool", "true");
        var root = Root.At(TrustedPath.Trust(_base), ReplacedFiles.OwnerOnly);
        var work = await root.PathForSubprocessAsync("work");
        var tool = await root.PathForSubprocessAsync("work/tool");

        var result = await Run(await Script("pwd; echo \"$1\""), Args.Of($"{tool}"), work);

        Assert.Equal(new RunResult.Whole("ok", _base + "/work\n" + _base + "/work/tool\n"), result);
    }

    [Fact]
    public async Task AnExpectedExitCodeComesBackAsTheCallersWordAndAnyOtherThrowsWithATerminalSafeStderr()
    {
        var program = await Script("printf \"\\033[31mproblem\\n\" >&2; exit \"$1\"");
        var exits = new Dictionary<int, string> { [0] = "found", [1] = "nothing" };

        var result = await Run(program, Args.Of($"1"), exits: exits);
        var error = await Failure(() => Run(program, Args.Of($"3"), exits: exits));

        Assert.Equal(new RunResult.Whole("nothing", ""), result);
        Assert.Equal(SecureProcessErrorCode.UnexpectedExit, error.Code);
        Assert.Equal("script ended with an exit code that is not expected (3)", error.Message);
        Assert.Equal((3, "problem\n"), (error.ExitCode, error.Stderr));
    }

    [Fact]
    public async Task TheEndByASignalIsNotAnExitCode()
    {
        var error = await Failure(async () =>
            await Run(await Script("kill -KILL $$"), Args.Of($""))
        );

        Assert.Equal(SecureProcessErrorCode.Killed, error.Code);
        Assert.Contains("(9)", error.Message);
    }

    [Fact]
    public async Task AChildProcessThatRunAsyncStartsReadsNothingFromStdin()
    {
        var result = await Run(await s_anywhere.AtAsync("/bin/cat"), Args.Of($""));

        Assert.Equal(new RunResult.Whole("ok", ""), result);
    }

    [Fact]
    public async Task AtTheTimeLimitTheChildAndItsChildrenAreGoneAndTheErrorHasWhatWasReadTerminalSafe()
    {
        var program = await Script("/bin/sleep 60 & printf \"\\033[31m$!\\n\"; wait");

        var error = await Failure(() =>
            Run(program, Args.Of($""), timeout: TimeSpan.FromSeconds(5))
        );

        Assert.Equal(SecureProcessErrorCode.TimedOut, error.Code);
        Assert.Matches(@"^\d+\n$", error.Output);
        await Until(() => !IsRunning(int.Parse(error.Output)), "the end of the child's child");
    }

    [Fact]
    public async Task AtTheCapTheChildIsStoppedAndTheResultHasAHeadAndNoStdout()
    {
        var program = await Script("echo $$ > pid; while :; do echo 123456789; done");

        var cut = await Run(program, Args.Of($""), maxBytes: 15);

        Assert.Equal(new RunResult.Truncated("123456789\n12345"), cut);
        Assert.False(IsRunning(int.Parse((await Written("pid"))[0])));
    }

    [Fact]
    public async Task AfterTheExitOfTheChildItsOutputIsReadToTheEndOfThePipesForAtMost2SAndNeverPastTheTimeLimit()
    {
        Assert.SkipWhen(await s_anywhere.FindAsync("setsid") is null, "no setsid on the PATH");
        var program = await Script(
            "setsid /bin/sh -c 'echo $$ > \"$0\"; while kill -0 \"$1\" 2> /dev/null; do /bin/sleep 0.01; done;"
                + " echo late; exec /bin/sleep 30' \"$1\" $$ &"
                + " until [ -s \"$1\" ]; do /bin/sleep 0.01; done; echo bye"
        );

        var result = await Run(program, Args.Of($"one"));
        var clock = Stopwatch.StartNew();
        var error = await Failure(() =>
            Run(program, Args.Of($"two"), timeout: TimeSpan.FromSeconds(1))
        );
        var took = clock.ElapsedMilliseconds;
        // On a slow machine the second background process can be gone already, or its file missing.
        await Run(await Script("kill -KILL $(cat one two); true"), Args.Of($""));

        Assert.Equal(new RunResult.Whole("ok", "bye\nlate\n"), result);
        Assert.Equal(SecureProcessErrorCode.TimedOut, error.Code);
        Assert.True(took < 2000, took + " ms");
    }

    [Fact]
    public async Task ACancellationThatHasFiredStartsNothingAndALaterOneStopsTheChild()
    {
        var program = await Script("echo $$ > started; exec /bin/sleep 60");
        var started = _base + "/started";
        using var source = new CancellationTokenSource();

        var before = await Failure(() =>
            Run(program, Args.Of($""), cancellationToken: new CancellationToken(true))
        );
        var startedBefore = File.Exists(started);
        var call = Failure(() => Run(program, Args.Of($""), cancellationToken: source.Token));
        var pid = int.Parse((await Written("started"))[0]);
        source.Cancel();
        var during = await call;

        Assert.Equal(SecureProcessErrorCode.Aborted, before.Code);
        Assert.IsType<OperationCanceledException>(before.InnerException);
        Assert.False(startedBefore);
        Assert.Equal(SecureProcessErrorCode.Aborted, during.Code);
        Assert.IsType<OperationCanceledException>(during.InnerException);
        Assert.False(IsRunning(pid));
    }

    [Fact]
    public async Task AMissingWorkingDirectoryIsToldApartFromAMissingProgram()
    {
        var program = await Script("true");

        var noDirectory = await Failure(() =>
            Run(program, Args.Of($""), TrustedPath.Trust(_base + "/missing"))
        );
        File.Delete(_base + "/bin/script");
        var noProgram = await Failure(() => Run(program, Args.Of($"")));

        Assert.Equal(SecureProcessErrorCode.CannotStart, noDirectory.Code);
        Assert.Equal(SecureProcessErrorCode.CannotStart, noProgram.Code);
        Assert.Contains("the working directory is missing", noDirectory.Message);
        Assert.DoesNotContain("the working directory is missing", noProgram.Message);
    }

    [Fact]
    public async Task ASessionAnswersCallsOneAtATime()
    {
        var session = await Shell();
        Task<Exchange> Say(string word) =>
            session.ExchangeAsync(
                marker => $"echo {word}; echo not {word} >&2; {End(marker)}",
                100,
                Long
            );

        var answers = await Task.WhenAll(Say("one"), Say("two"));

        Assert.Equal(
            [
                new Exchange.Whole("one\n", "not one\n", " 0"),
                new Exchange.Whole("two\n", "not two\n", " 0"),
            ],
            answers
        );
    }

    [Fact]
    public async Task ATimeLimitClosesTheSessionAndStopsWhatTheShellStartedAlsoOutsideItsGroup()
    {
        Assert.SkipWhen(await s_anywhere.FindAsync("setsid") is null, "no setsid on the PATH");
        var session = await Shell(Env.HostWithout([]));

        var error = await Failure(() =>
            session.ExchangeAsync(
                _ =>
                    "setsid /bin/sh -c 'setsid /bin/sleep 60 & printf \"\\033[31m$!\\n\"; wait' & wait\n",
                100,
                TimeSpan.FromSeconds(5)
            )
        );
        var next = await Failure(() => session.ExchangeAsync(_ => "", 100, Long));

        Assert.Equal(SecureProcessErrorCode.TimedOut, error.Code);
        Assert.Matches(@"^\d+\n$", error.Output);
        Assert.False(IsRunning(int.Parse(error.Output)));
        Assert.True(session.Closed);
        Assert.Equal(SecureProcessErrorCode.Closed, next.Code);
    }

    [Fact]
    public async Task AShellThatEndsInTheMiddleOfAnExchangeIsAnErrorWithWhatItSaid()
    {
        var session = await Shell();

        var error = await Failure(() =>
            session.ExchangeAsync(
                _ => "printf 'a\\033[31mb\\n'; printf 'c\\033[31md\\n' >&2; exit 3\n",
                100,
                Long
            )
        );
        var other = await Shell();
        var killed = await Failure(() =>
            other.ExchangeAsync(_ => "echo out; kill -KILL $$\n", 100, Long)
        );

        Assert.Equal(
            (SecureProcessErrorCode.UnexpectedExit, 3, "ab\n", "cd\n"),
            (error.Code, error.ExitCode, error.Output, error.Stderr)
        );
        Assert.True(session.Closed);
        Assert.Equal(
            (SecureProcessErrorCode.Killed, null, "out\n"),
            (killed.Code, killed.ExitCode, killed.Output)
        );
        Assert.Contains("(9)", killed.Message);
    }

    [Fact]
    public async Task InputForAChildThatNeverReadsDoesNotOutlastTheTimeLimit()
    {
        var session = SessionOf(await Script("exec /bin/sleep 60"));

        var error = await Failure(() =>
            session.ExchangeAsync(_ => new string('x', 4 << 20), 10, TimeSpan.FromSeconds(1))
        );

        Assert.Equal(SecureProcessErrorCode.TimedOut, error.Code);
    }

    [Fact]
    public async Task ASessionThatCannotStartSaysSoAtTheStart()
    {
        var error = await Failure(() => Shell(cwd: _base + "/missing"));

        Assert.Equal(SecureProcessErrorCode.CannotStart, error.Code);
        Assert.Equal(
            "sh could not be started (No such file or directory): the working directory is missing",
            error.Message
        );
    }

    [Fact]
    public async Task AnEmptyOrRelativePathEntryIsNotSearchedAlthoughTheWorkingDirectoryHasTheProgram()
    {
        var (cwd, path) = (
            Directory.GetCurrentDirectory(),
            Environment.GetEnvironmentVariable("PATH")
        );
        Plant("tool", "true");
        try
        {
            Directory.SetCurrentDirectory(_base);
            Environment.SetEnvironmentVariable("PATH", ":.:");

            Assert.Null(await s_anywhere.FindAsync("tool"));
        }
        finally
        {
            Environment.SetEnvironmentVariable("PATH", path);
            Directory.SetCurrentDirectory(cwd);
        }
    }

    [Fact]
    public void ArgsRefusesNullAndHalfASurrogatePairInThePlaceOfAString()
    {
        var errors = new[] { null!, "a\ud800b" }.SelectMany(value =>
            new[]
            {
                Assert.Throws<SecureProcessException>(() => Args.Of($"{value}")),
                Assert.Throws<SecureProcessException>(() => Args.Of($"--option={value}")),
            }
        );

        Assert.All(errors, e => Assert.Equal(SecureProcessErrorCode.InvalidArgument, e.Code));
    }

    [Fact]
    public async Task TimeoutAndMaxBytesAreCheckedBeforeAnythingStarts()
    {
        var program = await Script("echo > started");
        var session = await Shell();
        var errors = new List<SecureProcessException>();

        foreach (var ms in new[] { 0, -1, 0.5, 1L << 31 })
        {
            var timeout = TimeSpan.FromMilliseconds(ms);
            errors.Add(await Failure(() => Run(program, Args.Of($""), timeout: timeout)));
            errors.Add(await Failure(() => session.ExchangeAsync(Uncalled, 100, timeout)));
        }
        foreach (var maxBytes in new[] { -1, (1 << 29) + 1 })
        {
            errors.Add(await Failure(() => Run(program, Args.Of($""), maxBytes: maxBytes)));
            errors.Add(await Failure(() => session.ExchangeAsync(Uncalled, maxBytes, Long)));
        }

        Assert.All(errors, e => Assert.Equal(SecureProcessErrorCode.InvalidArgument, e.Code));
        Assert.False(File.Exists(_base + "/started"));
    }

    [Fact]
    public async Task ACancellationThatHasFiredLeavesTheSessionUsableAndALaterOneClosesIt()
    {
        var session = await Shell();
        using var source = new CancellationTokenSource();

        var before = await Failure(() =>
            session.ExchangeAsync(Uncalled, 100, Long, new CancellationToken(true))
        );
        var halfPair = await Failure(() => session.ExchangeAsync(_ => "\ud800", 100, Long));
        var call = Failure(() =>
            session.ExchangeAsync(_ => "echo $$ > pid; /bin/sleep 60\n", 100, Long, source.Token)
        );
        var pid = int.Parse((await Written("pid"))[0]);
        source.Cancel();
        var during = await call;

        Assert.Equal(SecureProcessErrorCode.Aborted, before.Code);
        Assert.IsType<OperationCanceledException>(before.InnerException);
        Assert.Equal(
            "sh not an argument this module accepts: input is not Unicode text",
            halfPair.Message
        );
        Assert.Equal(SecureProcessErrorCode.Aborted, during.Code);
        Assert.IsType<OperationCanceledException>(during.InnerException);
        Assert.True(session.Closed);
        Assert.False(IsRunning(pid));
    }

    [Fact]
    public async Task AStopOfASessionDoesNotRunATrapForSigterm()
    {
        var program = await Script(
            "trap 'echo > ran; exit' TERM; echo > ready; while :; do /bin/sleep 0.05; done"
        );
        var session = SessionOf(program);
        await Written("ready");

        await session.CloseAsync();

        Assert.False(File.Exists(_base + "/ran"));
    }

    [Fact]
    public async Task AStopSendsNothingButSigkillToEachProcessByItsOwnNumber() =>
        Assert.Equal("137", await Unshared(nameof(AHostWhoseProcHasAChildOfTheLeader)));

    [Fact(Explicit = true)]
    public async Task AHostWhoseProcHasAChildOfTheLeader()
    {
        using var job = Process.Start("/bin/sleep", "60");
        var session = await Shell();
        var leader = int.Parse(await Ask(session, "echo $$"));
        FillProc(Environment.ProcessId, (job.Id, leader));

        await session.CloseAsync();

        job.WaitForExit();
        Console.WriteLine("said: " + job.ExitCode);
    }

    [Fact]
    public async Task AStopFindsAProcessInTheSessionOfTheChildThatHasLeftTheGroupAndLostItsParent()
    {
        Assert.SkipWhen(await s_anywhere.FindAsync("timeout") is null, "no timeout on the PATH");
        var session = await Shell(Env.HostWithout([]));
        // timeout makes a group of its own, and the shell in brackets is gone at once.
        await Ask(session, "(timeout 60 /bin/sh -c \"echo \\$\\$ > pid; exec /bin/sleep 60\" &)");
        var pid = int.Parse((await Written("pid"))[0]);

        await session.CloseAsync();

        Assert.False(IsRunning(pid));
    }

    [Fact]
    public async Task AStopFindsWhatStartsWhileItListsTheProcesses()
    {
        Assert.SkipWhen(await s_anywhere.FindAsync("timeout") is null, "no timeout on the PATH");
        var session = await Shell(Env.HostWithout([]));
        var loop = "while :; do (sleep 0.3; echo >> late) & /bin/true; done";
        await Ask(session, $"(timeout 60 /bin/sh -c 'echo > late; echo > ready; {loop}' &)");
        await Written("ready");

        await session.CloseAsync();

        var before = new FileInfo(_base + "/late").Length;
        await Task.Delay(600, TestContext.Current.CancellationToken);
        Assert.Equal(before, new FileInfo(_base + "/late").Length);
    }

    [Fact]
    public async Task AProcOfAnotherPidNamespaceIsNotUsedSoNobodyOutsideTheGroupGetsASignal() =>
        Assert.Equal("runs", await Unshared(nameof(AHostWithAProcOfAnotherPidNamespace)));

    [Fact(Explicit = true)]
    public async Task AHostWithAProcOfAnotherPidNamespace()
    {
        using var other = Process.Start("/bin/sleep", "60");
        var session = await Shell();
        var leader = int.Parse(await Ask(session, "echo $$"));
        FillProc(Environment.ProcessId + 1, (other.Id, leader));

        await session.CloseAsync();

        Console.WriteLine("said: " + (other.WaitForExit(500) ? "gone" : "runs"));
        other.Kill();
    }

    [Theory]
    [InlineData(nameof(AHostThatExits))]
    [InlineData(nameof(AHostThatExitsWhileAStartIsInProgress))]
    public async Task WhenTheHostProcessExitsTheChildrenAndWhatTheyStartedAreStoppedAlsoOutsideTheGroup(
        string host
    )
    {
        Assert.SkipWhen(await s_anywhere.FindAsync("setsid") is null, "no setsid on the PATH");

        var (code, pids) = await Host(host);

        Assert.Equal(3, code);
        await Until(
            () => !pids.Split(' ').Any(pid => IsRunning(int.Parse(pid))),
            "the end of " + pids
        );
    }

    [Fact(Explicit = true)]
    public async Task AHostThatExits()
    {
        var session = await Shell(Env.HostWithout([]));
        Console.WriteLine("said: " + await Ask(session, "setsid /bin/sleep 60 & echo $$ $!"));
        await Exit();
    }

    [Fact(Explicit = true)]
    public async Task AHostThatExitsWhileAStartIsInProgress()
    {
        var program = await Script("echo $$ > pid; exec /bin/sleep 60");
        SecureProcess.AfterSpawn = () => Thread.Sleep(500);
        _ = Task.Run(() => Run(program, Args.Of($"")));
        Console.WriteLine("said: " + (await Written("pid"))[0]);
        await Exit();
    }

    [Fact]
    public async Task WhenASignalKillsTheHostProcessTheChildIsStopped()
    {
        var (code, pid) = await Host(nameof(AHostThatASignalKills));

        Assert.Equal(137, code);
        await Until(() => !IsRunning(int.Parse(pid)), "the end of " + pid);
    }

    [Fact(Explicit = true)]
    public async Task AHostThatASignalKills()
    {
        SessionOf(await Script("echo $$ > pid; exec /bin/sleep 60"));
        Console.WriteLine("said: " + (await Written("pid"))[0]);
        await _runner.DisposeAsync();
        Directory.Delete(_base, true);
        Process.GetCurrentProcess().Kill();
    }
}
#endif
