using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Anthropic.Core.SecureFileSystem;
using Ending = (int? Code, int? Signal);
using Proc = (int Pid, int Ppid, int Session, string Start, bool Over);

// The one way to start a process and to signal one. There is no shell, no bare program name, no inherited environment
// and no call without a time limit and a cap on the output.
// POSIX only: on Windows AtAsync and FindAsync refuse. Only the code for Linux has been run.

// What these ask for does not exist on netstandard2.0.
#pragma warning disable IDE0056, CA1837, CA1865, CA2249, SYSLIB1045
#pragma warning disable CA1806 // The calls of libc whose failure matters are looked at.

namespace Anthropic.Core.SecureProcesses;

internal enum SecureProcessErrorCode
{
    InvalidArgument,
    CannotStart,
    TimedOut,
    Aborted,
    UnexpectedExit,
    Killed,
    Closed,
}

internal sealed class SecureProcessException : Exception
{
    /// <param name="program">The file name only. Empty in Args.Of.</param>
    /// <param name="fact">The exit code, the signal or the system's words for the error.</param>
    internal SecureProcessException(
        SecureProcessErrorCode code,
        string program,
        object? fact = null,
        string? detail = null,
        string stderr = "",
        string output = "",
        CancellationToken cancellationToken = default
    )
        : base(
            (program.Length == 0 ? "" : program + " ")
                + Describe(code)
                + (fact == null ? "" : " (" + fact + ")")
                + (detail == null ? "" : ": " + detail),
            code == SecureProcessErrorCode.Aborted
                ? new OperationCanceledException(cancellationToken)
                : null
        )
    {
        Code = code;
        ExitCode = code == SecureProcessErrorCode.UnexpectedExit ? (int?)fact : null;
        Stderr = stderr;
        Output = output;
    }

    public SecureProcessErrorCode Code { get; }

    /// <summary>Of UnexpectedExit.</summary>
    public int? ExitCode { get; }

    /// <summary>Bounded and terminal-safe. It may contain host paths.</summary>
    public string Stderr { get; }

    /// <summary>
    /// What stdout brought before an exchange failed or a run hit its time limit. Bounded and terminal-safe.
    /// </summary>
    public string Output { get; }

    private static string Describe(SecureProcessErrorCode code) =>
        code switch
        {
            SecureProcessErrorCode.InvalidArgument => "not an argument this module accepts",
            SecureProcessErrorCode.CannotStart => "could not be started",
            SecureProcessErrorCode.TimedOut => "ran longer than its time limit",
            SecureProcessErrorCode.Aborted => "was aborted",
            SecureProcessErrorCode.UnexpectedExit => "ended with an exit code that is not expected",
            SecureProcessErrorCode.Killed => "was ended by a signal",
            _ => "is not running any more",
        };
}

/// <summary>File: what the kernel gets, every link followed. Argv0: what the program is told its name is.</summary>
file sealed record ProgramParts(string File, string Argv0, string Name) : Program;

/// <summary>A program file to run. Only <see cref="Programs"/> makes one.</summary>
internal abstract record Program;

/// <summary>
/// Makes every Program, none from a directory that untrusted parties can write. It looks at no "#!" line and no cwd.
/// </summary>
internal sealed class Programs
{
    private readonly IReadOnlyCollection<TrustedPath> _notInside;

    private Programs(IReadOnlyCollection<TrustedPath> dirs) => _notInside = dirs;

    /// <summary>dirs: what untrusted parties can write, such as the workdir.</summary>
    internal static Programs NotInside(IReadOnlyCollection<TrustedPath> dirs) => new(dirs);

    /// <summary>
    /// A fixed absolute path, such as /bin/bash. It must not lead into a notInside directory or through a link in one.
    /// CA1857 refuses anything but a constant, here and in FindAsync. Nothing looks at run time.
    /// </summary>
    internal async Task<Program> AtAsync([ConstantExpected] string path)
    {
        var name = Path.GetFileName(path);
        if (!path.StartsWith("/", StringComparison.Ordinal))
        {
            throw Check.Invalid("the program is not an absolute path", name);
        }
        var untrusted = await Untrusted(name).ConfigureAwait(false);
        var (places, errno) = await PlacesOf(path).ConfigureAwait(false);
        if (places == null)
        {
            throw Check.CannotStart(name, errno);
        }
        if (untrusted(places))
        {
            throw Check.Invalid(
                "the program is inside a notInside directory, or a link on the way to it is",
                name
            );
        }
        return new ProgramParts(places[0], path, name);
    }

    /// <summary>
    /// The first program of that name on the host PATH, or null. What AtAsync would refuse is passed over.
    /// </summary>
    internal async Task<Program?> FindAsync([ConstantExpected] string name)
    {
        var untrusted = await Untrusted(name).ConfigureAwait(false);
        var path = Environment.GetEnvironmentVariable("PATH") ?? "";
        foreach (var dir in Environments.KeptEntries("PATH", path))
        {
            if (
                (await PlacesOf(dir + "/" + name).ConfigureAwait(false)).Places is { } places
                && !untrusted(places)
                && Posix.IsExecutableFile(places[0])
            )
            {
                return new ProgramParts(places[0], name, name);
            }
        }
        return null;
    }

    /// <summary>Whether one of these places is inside one of the directories.</summary>
    private async Task<Func<List<string>, bool>> Untrusted(string name)
    {
        // Here and not at the start of a child: AtAsync and FindAsync call libc, which Windows does not have.
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            throw Check.CannotStart(name, detail: "Windows is not supported");
        }
        try
        {
            var inside = await SecureFs.InsideAnyAsync(_notInside).ConfigureAwait(false);
            return places => places.Any(inside);
        }
        catch (SecureFsException)
        {
            throw Check.Invalid("a notInside directory could not be resolved", name);
        }
    }

    /// <summary>Where a path leads, then where each link on the way sits. Null if nothing is there.</summary>
    private static async Task<(List<string>? Places, int Errno)> PlacesOf(string path)
    {
        if (Posix.Missing(path) is var errno and not 0)
        {
            return (null, errno);
        }
        try
        {
            return (await SecureFs.ResolveTrustedAsync(path).ConfigureAwait(false), 0);
        }
        catch (SecureFsException)
        {
            return (null, 0);
        }
    }
}

file sealed record ArgsParts(List<string> List) : Args;

/// <summary>An argument list that only <see cref="Of"/> can build.</summary>
internal abstract record Args
{
    private static readonly Regex s_whitespace = new(@"[ \t\n\v\f\r]+");

    /// <summary>
    /// The literal text is split on whitespace and trusted. Each value is one argument and meets no shell.
    /// A value that starts with '-' is refused unless literal text is attached in front of it: --regexp={pattern}.
    /// </summary>
    internal static Args Of(ArgsHandler template)
    {
        var (strings, values) = template.Parts();
        var list = new List<string>();
        for (var i = 0; i < strings.Count; i++)
        {
            var words = s_whitespace.Split(strings[i]).ToList();
            // The first word touches the value before it, the last word touches the value after it.
            if (i > 0)
            {
                var touching = words[0];
                words.RemoveAt(0);
                if (touching.Length > 0 || (words.Count == 0 && i < values.Count))
                {
                    throw Check.Invalid("value " + i + " must be followed by whitespace");
                }
            }
            var prefix = "";
            if (i < values.Count)
            {
                prefix = words[words.Count - 1];
                words.RemoveAt(words.Count - 1);
            }
            list.AddRange(words.Where(word => word.Length > 0));
            if (i == values.Count)
            {
                break;
            }
            var (text, position) = (values[i], "value " + (i + 1));
            // A value from JSON that nobody looked at can be null, and the rules below are about strings.
            if (text == null)
            {
                throw Check.Invalid(
                    position + " is not a string, a TrustedPath or a SubprocessPath"
                );
            }
            if (text.IndexOf('\0') >= 0)
            {
                throw Check.Invalid(position + " contains a NUL");
            }
            if (Check.HalfPair.IsMatch(text))
            {
                throw Check.Invalid(position + " is not Unicode text");
            }
            // With nothing but dashes in front, the value would choose the option.
            if (prefix.Length > 0 && prefix.All(c => c == '-'))
            {
                throw Check.Invalid(position + " would name the option itself");
            }
            if (prefix.Length == 0 && text.StartsWith("-", StringComparison.Ordinal))
            {
                throw Check.Invalid(
                    position
                        + " starts with '-'. Attach it to literal text, as in --option={value} or ./{value}"
                );
            }
            list.Add(prefix + text);
        }
        return new ArgsParts(list);
    }
}

/// <summary>What the compiler turns $"..." into for a parameter of this type. No string converts to it.</summary>
[InterpolatedStringHandler]
internal readonly ref struct ArgsHandler
{
    private readonly List<string> _strings;
    private readonly List<string> _values;

    public ArgsHandler(int literalLength, int formattedCount)
    {
        _strings = new(formattedCount + 1) { "" };
        _values = new(formattedCount);
    }

    public void AppendLiteral([ConstantExpected] string text) =>
        _strings[_strings.Count - 1] += text;

    public void AppendFormatted(string value)
    {
        _values.Add(value);
        _strings.Add("");
    }

    public void AppendFormatted(EitherPath path) => AppendFormatted(path.Value);

    internal (List<string> Strings, List<string> Values) Parts() => (_strings, _values);
}

/// <summary>A TrustedPath or a SubprocessPath, which share no type. Each converts to it, and no string does.</summary>
internal readonly struct EitherPath
{
    private EitherPath(string value) => Value = value;

    internal string Value { get; }

    public static implicit operator EitherPath(TrustedPath path) => new(path.Value);

    public static implicit operator EitherPath(SubprocessPath path) => new(path.Value);
}

file sealed record EnvParts(
    IReadOnlyCollection<string> Without,
    IReadOnlyDictionary<string, string> Vars
) : Env;

/// <summary>
/// What the child of a Session sees. PATH and the loader's variables lose their empty and relative entries.
/// What a program reads for itself (PYTHONPATH, BASH_ENV) is handed on.
/// </summary>
internal abstract record Env
{
    /// <summary>
    /// The host's variables without names. An entry is a name, or a prefix that ends in '*'. This is no boundary.
    /// </summary>
    internal static Env HostWithout(
        IReadOnlyCollection<string> names,
        IReadOnlyDictionary<string, string>? add = null
    ) => new EnvParts(names, add ?? new Dictionary<string, string>());

    /// <summary>
    /// These, and a PATH if they have none. Here and in add, an empty name, '=' in a name and a NUL are refused.
    /// </summary>
    internal static Env Exactly(IReadOnlyDictionary<string, string> vars) =>
        new EnvParts(["*"], vars);
}

/// <summary>A cut result has a Head and no Stdout, so that it cannot be read as a whole one.</summary>
internal abstract record RunResult
{
    internal sealed record Whole(string Exit, string Stdout) : RunResult;

    internal sealed record Truncated(string Head) : RunResult;
}

internal static class SecureProcess
{
    /// <summary>
    /// Starts the program with an empty stdin, a short list of variables and a fixed PATH, and waits for its end.
    /// </summary>
    /// <param name="maxBytes">The cap on stdout. At the cap the child is stopped, and the result is the head.</param>
    /// <param name="exits">
    /// The expected exit codes, and what each one means: { 0: "found", 1: "nothing" }. Any other one throws.
    /// </param>
    internal static async Task<RunResult> RunAsync(
        Program program,
        Args args,
        EitherPath cwd,
        TimeSpan timeout,
        int maxBytes,
        IReadOnlyDictionary<int, string> exits,
        CancellationToken cancellationToken = default
    )
    {
        var parts = (ProgramParts)program;
        Check.Timeout(timeout, parts.Name);
        Check.MaxBytes(maxBytes, parts.Name);
        var stdout = new Head(maxBytes);
        var stderr = new Head(StderrMaxBytes);
        SecureProcessException Failure(
            SecureProcessErrorCode code,
            object? fact = null,
            string output = ""
        ) => new(code, parts.Name, fact, null, stderr.Text(), output, cancellationToken);
        if (cancellationToken.IsCancellationRequested)
        {
            throw Failure(SecureProcessErrorCode.Aborted);
        }

        object? stopped = null; // the first reason to stop the child: a code, or "full"
        bool First(object why)
        {
            Interlocked.CompareExchange(ref stopped, why, null);
            return true;
        }
        var child = new Child(
            parts,
            args,
            Environments.MinimalEnv(),
            cwd.Value,
            isSession: false,
            (bytes, count) =>
            {
                stdout.Add(bytes, count);
                return stdout.Overflowed && First("full");
            },
            // Read to the end even when full, so that a noisy child never blocks on a full pipe.
            (bytes, count) =>
            {
                stderr.Add(bytes, count);
                return false;
            }
        );
        void Stop(SecureProcessErrorCode why)
        {
            First(why);
            child.Stop();
        }
        Ending ending;
        using (Check.Limits(timeout, Stop, cancellationToken))
        {
            ending = await child.Ended.ConfigureAwait(false);
        }

        switch (stopped)
        {
            case SecureProcessErrorCode.Aborted:
                throw Failure(SecureProcessErrorCode.Aborted);
            case SecureProcessErrorCode.TimedOut:
                throw Failure(SecureProcessErrorCode.TimedOut, output: stdout.Text());
            case "full":
                return new RunResult.Truncated(stdout.Text());
        }
        if (ending.Code is not { } code)
        {
            throw Failure(SecureProcessErrorCode.Killed, ending.Signal ?? (object)"unknown");
        }
        return exits.TryGetValue(code, out var word)
            ? new RunResult.Whole(word, stdout.Text())
            : throw Failure(SecureProcessErrorCode.UnexpectedExit, code);
    }

    /// <summary>Test hook: runs between the spawn of a process and the note of it.</summary>
    internal static Action AfterSpawn = () => { };

    private const int StderrMaxBytes = 8 * 1024;
}

/// <summary>
/// Rest: what follows the marker on its line of stdout. The cap counts for each stream, and the head is kept.
/// </summary>
internal abstract record Exchange(string Rest)
{
    internal sealed record Whole(string Stdout, string Stderr, string Rest) : Exchange(Rest);

    internal sealed record Truncated(string StdoutHead, string StderrHead, string Rest)
        : Exchange(Rest);
}

/// <summary>A program that stays, such as a shell, and answers one exchange after the other.</summary>
internal sealed class Session
{
    private readonly string _name;
    private readonly object _child; // a Child, which only this file can name
    private readonly object _lock = new();
    private bool _closed;
    private object? _waiting; // a Waiting
    private Task _turn = Task.CompletedTask;

    private Session(Program program, Args args, Env env, EitherPath cwd)
    {
        var parts = (ProgramParts)program;
        _name = parts.Name;
        var child = new Child(
            parts,
            args,
            Environments.SessionEnv(env),
            cwd.Value,
            isSession: true,
            Take(waiting => waiting.Stdout),
            Take(waiting => waiting.Stderr)
        );
        _child = child;
        child.Ended.ContinueWith(
            ended =>
                ended.Result.Code is { } code
                    ? Stop(SecureProcessErrorCode.UnexpectedExit, code)
                    : Stop(SecureProcessErrorCode.Killed, ended.Result.Signal ?? (object)"unknown"),
            TaskScheduler.Default
        );

        Func<byte[], int, bool> Take(Func<Waiting, Answer> stream) =>
            (chunk, count) =>
            {
                lock (_lock)
                {
                    // Output that nobody waits for, such as a background job's, is read and dropped, so that its
                    // writer never blocks.
                    if (_waiting is Waiting waiting && stream(waiting) is { Rest: null } answer)
                    {
                        answer.Add(chunk, count);
                        if (waiting is { Stdout.Rest: not null, Stderr.Rest: not null })
                        {
                            _waiting = null;
                            waiting.Done.TrySetResult(true);
                        }
                    }
                    return false;
                }
            };
    }

    /// <summary>Throws if the child cannot be started.</summary>
    internal static Session Start(Program program, Args args, Env env, EitherPath cwd) =>
        new(program, args, env, cwd);

    /// <summary>True from a time limit, a cancellation, CloseAsync or the exit of the child on.</summary>
    internal bool Closed => _closed || ((Child)_child).Exited;

    /// <summary>
    /// Writes what input returns, then reads stdout and stderr, each up to the marker and the end of its line.
    /// Calls run one at a time. A time limit, a cancellation or the end of the child closes the session.
    /// </summary>
    internal Task<Exchange> ExchangeAsync(
        Func<string, string> input,
        int maxBytes,
        TimeSpan timeout,
        CancellationToken cancellationToken = default
    )
    {
        lock (_lock)
        {
            var answer = _turn
                .ContinueWith(
                    _ => InTurn(input, maxBytes, timeout, cancellationToken),
                    TaskScheduler.Default
                )
                .Unwrap();
            _turn = answer;
            return answer;
        }
    }

    /// <summary>
    /// Stops the child and what it started, any number of times. Completes once they are gone, and never fails.
    /// </summary>
    internal Task CloseAsync() => Stop(SecureProcessErrorCode.Closed);

    private async Task<Exchange> InTurn(
        Func<string, string> input,
        int maxBytes,
        TimeSpan timeout,
        CancellationToken cancellationToken
    )
    {
        Check.Timeout(timeout, _name);
        Check.MaxBytes(maxBytes, _name);
        // Fresh for every call, and nothing in it needs quoting in a shell. This rules out a match by accident, not one
        // on purpose: the child can read the marker, and so can whatever an earlier call left running.
        var marker = "end-" + Guid.NewGuid().ToString("N");
        var (stdout, stderr) = (new Answer(marker, maxBytes), new Answer(marker, maxBytes));
        var done = new TaskCompletionSource<bool>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        SecureProcessException Failure(SecureProcessErrorCode why, object? fact = null) =>
            new(why, _name, fact, null, stderr.Text(), stdout.Text(), cancellationToken);
        // Nothing has been written yet, so the session is still good for the next call.
        if (cancellationToken.IsCancellationRequested)
        {
            throw Failure(SecureProcessErrorCode.Aborted);
        }
        var text = input(marker);
        if (Check.HalfPair.IsMatch(text))
        {
            throw Check.Invalid("input is not Unicode text", _name);
        }
        bool gone;
        lock (_lock)
        {
            // Under the lock, so that a close is either seen here or sees the exchange.
            gone = Closed;
            _waiting = gone ? null : new Waiting(stdout, stderr, done, Failure);
        }
        if (gone)
        {
            await CloseAsync().ConfigureAwait(false);
            throw Failure(SecureProcessErrorCode.Closed);
        }
        void Limit(SecureProcessErrorCode why)
        {
            lock (_lock)
            {
                // An answer that came in at the same moment wins, and the session goes on.
                if (!done.Task.IsCompleted)
                {
                    Stop(why);
                }
            }
        }
        using (Check.Limits(timeout, Limit, cancellationToken))
        {
            // On a thread of its own: a child that does not read would block the write, and the time limit has to hold.
            // A broken pipe only means that the child went away.
            _ = Child.InBackground(() =>
            {
                try
                {
                    var bytes = Encoding.UTF8.GetBytes(text);
                    ((Child)_child).Stdin!.Write(bytes, 0, bytes.Length);
                }
                catch (Exception e) when (e is IOException or ObjectDisposedException) { }
            });
            await done.Task.ConfigureAwait(false);
        }
        return stdout.Output.Overflowed || stderr.Output.Overflowed
            ? new Exchange.Truncated(stdout.Text(), stderr.Text(), stdout.Rest!)
            : new Exchange.Whole(stdout.Text(), stderr.Text(), stdout.Rest!);
    }

    /// <summary>The exchange in flight hears why once the stop is over. Its output ends here.</summary>
    private Task<Ending> Stop(SecureProcessErrorCode why, object? fact = null)
    {
        var child = (Child)_child;
        lock (_lock)
        {
            if (!_closed)
            {
                _closed = true;
                child.Stop();
                if (_waiting is Waiting waiting)
                {
                    _waiting = null;
                    var failure = waiting.Failure(why, fact);
                    child.Ended.ContinueWith(
                        _ => waiting.Done.TrySetException(failure),
                        TaskScheduler.Default
                    );
                }
            }
        }
        return child.Ended;
    }
}

/// <summary>The exchange in flight.</summary>
file sealed record Waiting(
    Answer Stdout,
    Answer Stderr,
    TaskCompletionSource<bool> Done,
    Func<SecureProcessErrorCode, object?, SecureProcessException> Failure
);

/// <summary>One spawned process and what it started.</summary>
file sealed class Child
{
    // The children have a session of their own, so the end of the host does not reach them by itself. Two events stop
    // them, and the watchdogs do if a signal kills the host: a signal handler would change what the signal does to it.
    private static readonly HashSet<Child> s_live = [];

    static Child()
    {
        AppDomain.CurrentDomain.ProcessExit += (_, _) => StopAll();
        AppDomain.CurrentDomain.UnhandledException += (_, _) => StopAll();
    }

    private static void StopAll()
    {
        Child[] live;
        lock (s_live)
        {
            live = [.. s_live];
        }
        // The hook can come during a start, whose thread stands still once the host process has ended. So it waits for
        // the note of the process. The limit is for a start that never returns.
        SpinWait.SpinUntil(
            () => live.All(child => child._pid != 0 || child.Ended.IsCompleted),
            ReapMs
        );
        Sweep(
            [.. live.Where(child => child._pid != 0)],
            () => ProcessTable.Linux ? ProcessTable.ProcTable() : []
        );
    }

    /// <summary>
    /// A listing misses what starts while it is made. So on Linux another one follows until it adds nothing, because a
    /// process that got SIGKILL starts no more.
    /// </summary>
    private static void Sweep(Child[] children, Func<List<Proc>> list)
    {
        var clock = Stopwatch.StartNew();
        var more = true;
        while (more && clock.ElapsedMilliseconds < ReapMs)
        {
            var table = list();
            more = false;
            foreach (var child in children)
            {
                more |= child.Sweep(table) && ProcessTable.Linux;
            }
        }
    }

    internal AnonymousPipeServerStream? Stdin { get; }

    /// <summary>
    /// Completes once the child is gone and its output has been read. Never fails.
    /// Neither number: the child was still there when the module stopped waiting.
    /// </summary>
    internal Task<Ending> Ended => _ended.Task;

    /// <summary>True from the moment the child itself is gone, even if something else still holds its pipes.</summary>
    internal volatile bool Exited;

    private readonly TaskCompletionSource<Ending> _ended = new(
        TaskCreationOptions.RunContinuationsAsynchronously
    );
    private readonly TaskCompletionSource<bool> _stopped = new(
        TaskCreationOptions.RunContinuationsAsynchronously
    );
    private readonly object _lock = new();
    private Task? _stopping;
    private readonly bool _isSession;

    /// <summary>0: the start is still going on, or it has failed.</summary>
    private readonly int _pid;

    /// <summary>Kills the group once this process is gone.</summary>
    private readonly int _watchdog;
    private readonly AnonymousPipeServerStream? _watchdogStdin;

    /// <summary>What the sweep signaled, by pid.</summary>
    private readonly Dictionary<int, Proc> _found = [];

    /// <summary>
    /// isSession: stdin is a pipe, and a stop also finds what has left the group. Else stdin is empty.
    /// </summary>
    internal Child(
        ProgramParts program,
        Args args,
        Dictionary<string, string> env,
        string cwd,
        bool isSession,
        // Each is called on a thread of its own. True: stop the child.
        Func<byte[], int, bool> onStdout,
        Func<byte[], int, bool> onStderr
    )
    {
        _isSession = isSession;
        // On the list before the spawn, so that the exit hook knows of a start in progress.
        lock (s_live)
        {
            s_live.Add(this);
        }
        var pipes = new List<AnonymousPipeServerStream>();
        // Close-on-exec on both ends, so that no other child gets them.
        AnonymousPipeServerStream Pipe(PipeDirection direction)
        {
            pipes.Add(new(direction, HandleInheritability.None));
            return pipes[pipes.Count - 1];
        }
        static int End(AnonymousPipeServerStream? pipe) =>
            pipe?.ClientSafePipeHandle.DangerousGetHandle().ToInt32() ?? -1;
        AnonymousPipeServerStream? stdout = null,
            stderr = null;
        int pid;
        string? detail = null;
        try
        {
            Stdin = isSession ? Pipe(PipeDirection.Out) : null;
            stdout = Pipe(PipeDirection.In);
            stderr = Pipe(PipeDirection.In);
            pid = Posix.Spawn(
                program.File,
                [program.Argv0, .. ((ArgsParts)args).List],
                env.Select(pair => pair.Key + "=" + pair.Value),
                cwd,
                End(Stdin),
                End(stdout),
                End(stderr)
            );
        }
        catch (Exception e) when (e is IOException or EntryPointNotFoundException)
        {
            // On Linux and macOS the HResult of a plain IOException is the errno.
            pid = e is IOException { HResult: > 0 } ? -e.HResult : 0;
            detail = e is IOException ? null : "the C library is too old";
        }
        pipes.ForEach(pipe => pipe.DisposeLocalCopyOfClientHandle());
        if (pid <= 0)
        {
            pipes.ForEach(pipe => pipe.Dispose());
            Finish((null, null));
            // ENOENT does not say which of the two is missing.
            detail ??= Directory.Exists(cwd) ? null : "the working directory is missing";
            throw Check.CannotStart(program.Name, -pid, detail);
        }
        SecureProcess.AfterSpawn();
        _pid = pid;
        try
        {
            // It ends when this process does, whatever ends it.
            _watchdogStdin = new(PipeDirection.Out, HandleInheritability.None);
            _watchdog = Posix.Spawn(
                "/bin/sh",
                ["/bin/sh", "-c", "read _; kill -KILL -$0", "" + pid],
                [],
                "/",
                End(_watchdogStdin),
                // A pipe that nobody reads ends a writer with SIGPIPE, and the shell that started it then goes on.
                stdout!.SafePipeHandle.DangerousGetHandle().ToInt32(),
                stderr!.SafePipeHandle.DangerousGetHandle().ToInt32()
            );
            _watchdogStdin.DisposeLocalCopyOfClientHandle();
        }
        catch (IOException) { }
        var read = Task.WhenAll(Read(stdout!, onStdout), Read(stderr!, onStderr));
        InBackground(() =>
        {
            var ending = Posix.Wait(pid);
            Exited = true;
            // What the child wrote last is still in the pipes, and they end once it is read. Only a process that no
            // sweep finds can keep them open. A stop ends the wait at once.
            var drained = Task.WhenAny(read, _stopped.Task, Task.Delay(DrainMs));
            Task.WhenAll(drained, StopTree())
                .ContinueWith(_ => Finish(ending), TaskScheduler.Default);
        });
    }

    /// <summary>Stops the child and what it started, any number of times.</summary>
    // The pipes stay open until the end, read and dropped: a writer would die of a broken pipe, and the shell that
    // started it would go on.
    internal void Stop() =>
        StopTree().ContinueWith(_ => _stopped.TrySetResult(true), TaskScheduler.Default);

    /// <summary>
    /// Sends SIGKILL to the group and to every process in the table that descends from the leader or (Linux) is in its
    /// session. For a Session, returns whether one of them is new.
    /// </summary>
    private bool Sweep(List<Proc> table)
    {
        lock (_lock)
        {
            // Until the leader is reaped the number is ours. After that it stays reserved while its group or its
            // session has members, so a process that answers to it now is a stranger.
            var ours = !Exited || !Posix.Send(_pid, 0);
            var found = new Dictionary<int, Proc>();
            for (var before = -1; before != found.Count; )
            {
                before = found.Count;
                foreach (var proc in table)
                {
                    if (
                        found.ContainsKey(proc.Ppid)
                        || (ours && (proc.Ppid == _pid || proc.Session == _pid))
                    )
                    {
                        found[proc.Pid] = proc;
                    }
                }
            }
            var known = new HashSet<int>(_found.Keys) { -_pid };
            foreach (var proc in found)
            {
                _found[proc.Key] = proc.Value;
            }
            // To each by its own number as well, or one that leaves the group right after the listing would get none.
            var more = false;
            foreach (var pid in ours ? found.Keys.Prepend(-_pid) : [])
            {
                // One that belongs to another user does not count: it goes on, and so would the listings.
                var sent = Posix.Send(pid, Posix.SIGKILL) || !Posix.Send(pid, 0);
                more |= sent && !known.Contains(pid);
            }
            return more && _isSession;
        }
    }

    private void Finish(Ending ending)
    {
        bool live;
        lock (s_live)
        {
            live = s_live.Remove(this);
        }
        // Once, because a later process can get the same pid.
        if (live)
        {
            if (_watchdog > 0)
            {
                Posix.Send(_watchdog, Posix.SIGKILL);
                InBackground(() => Posix.Wait(_watchdog));
            }
            _watchdogStdin?.Dispose();
        }
        _ended.TrySetResult(ending);
        // To dispose of a pipe waits for the write that is going on. A read or a write that still blocks keeps its
        // descriptor and its thread until whoever holds the other end is gone.
        if (Stdin != null)
        {
            InBackground(Stdin.Dispose);
        }
    }

    private Task StopTree()
    {
        lock (_lock)
        {
            return _stopping ??= Once();
        }
        async Task Once()
        {
            // Once a parent is gone, nothing leads to a child that left the group, and a ps has nothing to go by.
            var table =
                _isSession && !ProcessTable.Linux && !Exited
                    ? await ProcessTable.PsTable().ConfigureAwait(false)
                    : [];
            Sweep(
                [this],
                () => _isSession && ProcessTable.Linux ? ProcessTable.ProcTable() : table
            );
            // So that the leader and what was listed are gone when the call returns. A process that is stuck in the
            // kernel does not die on time, and the caller's time limit still has to hold.
            var clock = Stopwatch.StartNew();
            while (Left() && clock.ElapsedMilliseconds < ReapMs)
            {
                await Task.Delay(PollMs).ConfigureAwait(false);
            }
            if (!Exited)
            {
                Finish((null, null));
            }
        }
    }

    /// <summary>Whether the leader, or something that the sweep signaled, is still running.</summary>
    private bool Left()
    {
        // A process that has ended answers to signal 0 until it is reaped, and in a container nobody may ever reap it.
        // So Linux looks at the state.
        lock (_lock)
        {
            return !Exited
                || _found.Values.Any(known =>
                    ProcessTable.Linux
                        ? ProcessTable.ReadProc(known.Pid) is { Over: false } proc
                            && proc.Start == known.Start
                        : Posix.Send(known.Pid, 0)
                )
                || (!ProcessTable.Linux && Posix.Send(-_pid, 0));
        }
    }

    /// <summary>For a call that blocks: a thread of its own, which does not keep the host process alive.</summary>
    internal static Task InBackground(Action body) =>
        Task.Factory.StartNew(
            body,
            CancellationToken.None,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default
        );

    private Task Read(Stream pipe, Func<byte[], int, bool> take) =>
        InBackground(() =>
        {
            var buffer = new byte[64 * 1024];
            for (int count; (count = pipe.Read(buffer, 0, buffer.Length)) > 0; )
            {
                if (take(buffer, count))
                {
                    Stop();
                }
            }
            // Here and not from outside: to dispose of a pipe waits for the read that is going on.
            pipe.Dispose();
        });

    // How long a process outside the group may hold the pipes open after the child has exited.
    private const int DrainMs = 2000;

    // How long what got SIGKILL has to disappear before the call returns without it.
    private const int ReapMs = 2000;

    // How often that wait looks whether they are gone.
    private const int PollMs = 20;
}

file static class ProcessTable
{
    /// <summary>
    /// Start tells a process from a later one with the same pid. Over: it has ended and only waits to be reaped.
    /// </summary>
    internal static Proc? ReadProc(int pid)
    {
        try
        {
            var stat = File.ReadAllText("/proc/" + pid + "/stat");
            // The name, in brackets, can hold anything. After the last bracket come the state, the parent, the group
            // and the session. The start time is the 20th.
            var fields = stat.Substring(stat.LastIndexOf(')') + 2).Split(' ');
            return (
                pid,
                int.Parse(fields[1]),
                int.Parse(fields[3]),
                fields[19],
                fields[0] is "Z" or "X"
            );
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null; // it is gone
        }
    }

    /// <summary>Linux. Starts no process and does not wait, so the exit hook can use it too.</summary>
    internal static List<Proc> ProcTable()
    {
        try
        {
            // A /proc that was mounted for another pid namespace has other numbers for the same processes, so a signal
            // would go to a stranger.
            if (!File.ReadAllText("/proc/self/stat").StartsWith(s_self, StringComparison.Ordinal))
            {
                return [];
            }
            return
            [
                .. Directory
                    .EnumerateDirectories("/proc")
                    .Select(dir =>
                        int.TryParse(Path.GetFileName(dir), out var pid) ? ReadProc(pid) : null
                    )
                    .OfType<Proc>(),
            ];
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    /// <summary>Elsewhere. Some ps read "pid=,ppid=" as one column with a heading, so each has its own -o.</summary>
    internal static async Task<List<Proc>> PsTable()
    {
        var stdout = new Head(1 << 20);
        try
        {
            var ps = new Child(
                new ProgramParts("/bin/ps", "/bin/ps", "ps"),
                Args.Of($"-A -o pid= -o ppid= -o lstart="),
                new() { ["LC_ALL"] = "C", ["TZ"] = "UTC" },
                "/",
                isSession: false,
                (bytes, count) =>
                {
                    stdout.Add(bytes, count);
                    return stdout.Overflowed;
                },
                (_, _) => false
            );
            using (Check.Limits(TimeSpan.FromMilliseconds(PsMs), _ => ps.Stop(), default))
            {
                await ps.Ended.ConfigureAwait(false);
            }
        }
        catch (SecureProcessException)
        {
            // Without a ps nothing is listed.
        }
        return
        [
            .. Regex
                .Matches(stdout.Text(), @"^\s*(\d+)\s+(\d+)\s+(.+)$", RegexOptions.Multiline)
                .Cast<Match>()
                .Select(line =>
                    (
                        int.Parse(line.Groups[1].Value),
                        int.Parse(line.Groups[2].Value),
                        -1,
                        line.Groups[3].Value,
                        false
                    )
                ),
        ];
    }

    internal static readonly bool Linux = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
    private static readonly string s_self = Process.GetCurrentProcess().Id + " (";
    private const int PsMs = 500; // how long the listing may take where it needs a process of its own
}

file static class Environments
{
    /// <summary>A short allow-list and a fixed PATH. No HOME.</summary>
    internal static Dictionary<string, string> MinimalEnv()
    {
        var vars = new Dictionary<string, string> { ["PATH"] = FallbackPath };
        foreach (var name in new[] { "LANG", "LC_ALL", "LC_CTYPE", "TZ", "TMPDIR" })
        {
            if (Environment.GetEnvironmentVariable(name) is { } value)
            {
                vars[name] = value;
            }
        }
        return vars;
    }

    internal static Dictionary<string, string> SessionEnv(Env env)
    {
        var (without, add) = (EnvParts)env;
        if (
            add.Any(pair =>
                Regex.IsMatch(pair.Key, @"^\z|[=\x00]") || pair.Value.IndexOf('\0') >= 0
            )
        )
        {
            throw Check.Invalid(
                "a variable has an empty name, '=' or a NUL in its name, or a NUL in its value"
            );
        }
        var given = Environment
            .GetEnvironmentVariables()
            .Cast<DictionaryEntry>()
            .Where(pair =>
                !without.Any(entry =>
                    entry.EndsWith("*", StringComparison.Ordinal)
                        ? ((string)pair.Key).StartsWith(
                            entry.Substring(0, entry.Length - 1),
                            StringComparison.Ordinal
                        )
                        : (string)pair.Key == entry
                )
            )
            .ToDictionary(pair => (string)pair.Key, pair => (string)pair.Value!);
        foreach (var pair in add)
        {
            given[pair.Key] = pair.Value;
        }
        var vars = new Dictionary<string, string> { ["PATH"] = FallbackPath };
        foreach (var pair in given)
        {
            var (name, value) = (pair.Key, pair.Value);
            if (name == "PATH" || s_loaderPath.IsMatch(name) || s_loaderFiles.IsMatch(name))
            {
                value = string.Join(":", KeptEntries(name, value));
                // A variable of the loader's of which nothing is left is not passed on.
                if (value.Length == 0)
                {
                    continue;
                }
            }
            vars[name] = value;
        }
        return vars;
    }

    // Where the loader looks for the libraries of a program, and which files it pulls in, before the program runs a
    // line of its own. The DYLD_ names are those of macOS.
    private static readonly Regex s_loaderPath = new(
        @"^(LD_LIBRARY|DYLD_([A-Z]+_)?(LIBRARY|FRAMEWORK))_PATH\z"
    );
    private static readonly Regex s_loaderFiles = new(
        @"^(LD_PRELOAD|LD_AUDIT|DYLD_INSERT_LIBRARIES)\z"
    );

    /// <summary>
    /// An empty or relative entry means the working directory. glibc takes ';' in its search path too, ' ' in
    /// LD_PRELOAD. It looks for a file name with no slash on that path, not in the working directory, so it stays.
    /// </summary>
    internal static IEnumerable<string> KeptEntries(string name, string value) =>
        value
            .Split(
                s_loaderPath.IsMatch(name) ? [':', ';']
                : name == "LD_PRELOAD" ? [':', ' ']
                : [':']
            )
            .Where(entry =>
                entry.StartsWith("/", StringComparison.Ordinal)
                || (
                    name is "LD_PRELOAD" or "LD_AUDIT" && entry.Length > 0 && entry.IndexOf('/') < 0
                )
            );

    // The PATH of every child process of RunAsync, and of a session with nothing left of its own. To glibc and to bash
    // an empty PATH means the working directory, and without one bash takes the PATH it was built with.
    private const string FallbackPath = "/usr/bin:/bin";
}

file static class TerminalSafe
{
    // String sequences (DCS, SOS, OSC, PM, APC) end at BEL, at ST or with their line, so none swallows the rest.
    // Every ESC and C1 character is matched by some branch, so the text that is left cannot form a sequence again.
    private static readonly Regex s_unprintable = new(
        @"\x1b[PX\]^_][^\x07\x1b\x9c\n]*(?:\x07|\x1b\\|\x9c)?"
            + @"|\x1b\[[0-?]*[ -/]*[@-~]" // CSI
            + @"|\x1b[ -/]*[0-~]" // every other escape
            + @"|[\x00-\x08\x0b-\x1f\x7f-\x9f]" // control characters, except tab and newline
    );

    internal static string Text(byte[] bytes, int count) =>
        s_unprintable.Replace(Encoding.UTF8.GetString(bytes, 0, count), "");
}

/// <summary>Keeps the first bytes and counts the rest as overflow. Its reader and the caller are two threads.</summary>
file sealed class Head(int maxBytes)
{
    private readonly MemoryStream _bytes = new();

    internal bool Overflowed { get; private set; }

    internal void Add(byte[] bytes, int count)
    {
        lock (_bytes)
        {
            var room = maxBytes - (int)_bytes.Length;
            Overflowed |= count > room;
            _bytes.Write(bytes, 0, Math.Min(count, room));
        }
    }

    internal string Text()
    {
        lock (_bytes)
        {
            return TerminalSafe.Text(_bytes.GetBuffer(), (int)_bytes.Length);
        }
    }
}

/// <summary>What one stream brings of an exchange.</summary>
file sealed class Answer(string marker, int maxBytes)
{
    private readonly byte[] _marker = Encoding.ASCII.GetBytes(marker);

    /// <summary>From the marker on. Until it comes, the last bytes, which may be its start.</summary>
    private byte[] _held = [];

    /// <summary>What came before the marker.</summary>
    internal Head Output { get; } = new(maxBytes);

    /// <summary>What follows the marker on its line, once the line is over.</summary>
    internal string? Rest { get; private set; }

    internal void Add(byte[] chunk, int count)
    {
        byte[] bytes = [.. _held, .. chunk.AsSpan(0, count)];
        var at = bytes.AsSpan().IndexOf(_marker);
        var before = at < 0 ? Math.Max(0, bytes.Length - _marker.Length + 1) : at;
        Output.Add(bytes, before);
        _held = bytes.AsSpan(before).ToArray();
        // Empty until the marker is there.
        var line = _held.Skip(_marker.Length).Take(RestMaxBytes).ToArray();
        var end = Array.IndexOf(line, (byte)'\n');
        if (end >= 0 || line.Length == RestMaxBytes)
        {
            Rest = TerminalSafe.Text(line, end < 0 ? line.Length : end);
        }
    }

    /// <summary>The output. If the marker never came, all that did.</summary>
    internal string Text()
    {
        if (_held.AsSpan().IndexOf(_marker) < 0)
        {
            Output.Add(_held, _held.Length);
        }
        return Output.Text();
    }

    private const int RestMaxBytes = 1024;
}

file static class Check
{
    internal static void Timeout(TimeSpan timeout, string program)
    {
        if (
            timeout < TimeSpan.FromMilliseconds(1)
            || timeout > TimeSpan.FromMilliseconds(MaxTimeoutMs)
        )
        {
            throw Invalid("timeout must be from 1 ms to " + MaxTimeoutMs + " ms", program);
        }
    }

    /// <summary>0 is a cap like any other.</summary>
    internal static void MaxBytes(int maxBytes, string program)
    {
        if (maxBytes < 0 || maxBytes > LargestCap)
        {
            throw Invalid(
                "maxBytes must be a whole number that is not negative, and at most " + LargestCap,
                program
            );
        }
    }

    /// <returns>What ends both limits when it is disposed of.</returns>
    internal static IDisposable Limits(
        TimeSpan timeout,
        Action<SecureProcessErrorCode> stop,
        CancellationToken cancellationToken
    )
    {
        var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(timeout);
        limit.Token.Register(() =>
            stop(
                cancellationToken.IsCancellationRequested
                    ? SecureProcessErrorCode.Aborted
                    : SecureProcessErrorCode.TimedOut
            )
        );
        return limit;
    }

    internal static SecureProcessException Invalid(string detail, string program = "") =>
        new(SecureProcessErrorCode.InvalidArgument, program, detail: detail);

    internal static SecureProcessException CannotStart(
        string program,
        int errno = 0,
        string? detail = null
    ) =>
        new(
            SecureProcessErrorCode.CannotStart,
            program,
            errno == 0 ? null : new Win32Exception(errno).Message,
            detail
        );

    /// <summary>Half a surrogate pair, which would reach the child as another character.</summary>
    internal static readonly Regex HalfPair = new(
        @"[\ud800-\udbff](?![\udc00-\udfff])|(?<![\ud800-\udbff])[\udc00-\udfff]"
    );
    private const int MaxTimeoutMs = int.MaxValue;

    // The output becomes a string, which has fewer than 1 << 30 characters.
    private const int LargestCap = 1 << 29;
}

/// <summary>What .NET lacks: "may I execute this", a signal to a group, a session leader, a wait status.</summary>
file static class Posix
{
    /// <summary>No managed call tells a FIFO or device from a file, so FindAsync takes one. Its start fails.</summary>
    internal static bool IsExecutableFile(string path) =>
        File.Exists(path) && access(path, X_OK) == 0;

    /// <summary>0 if something is at the path, else the errno that says why not.</summary>
    internal static int Missing(string path) =>
        access(path, 0) == 0 ? 0 : Marshal.GetLastWin32Error();

    /// <summary>False: it did not get the signal. With 0, which only asks: nobody is there.</summary>
    internal static bool Send(int pid, int signal)
    {
        if (Math.Abs(pid) <= 1)
        {
            return false; // 0 is this process's own group, 1 is init, -1 is everything this user runs
        }
        // EPERM: somebody is there, and belongs to another user.
        return kill(pid, signal) == 0 || (signal == 0 && Marshal.GetLastWin32Error() == EPERM);
    }

    /// <summary>
    /// A new session: the child leads a group that can be signaled as one, and has no terminal to prompt on.
    /// No signal is ignored: .NET ignores SIGPIPE, and a child would inherit that.
    /// </summary>
    internal static int Spawn(
        string file,
        IEnumerable<string> argv,
        IEnumerable<string> env,
        string cwd,
        int stdin, // -1: the null device
        int stdout,
        int stderr
    )
    {
        // Three structures that are opaque to us. The largest has 336 bytes, in glibc.
        var memory = Marshal.AllocHGlobal(3 * 1024);
        IntPtr attributes = memory,
            actions = memory + 1024,
            all = memory + 2048;
        posix_spawnattr_init(attributes);
        posix_spawn_file_actions_init(actions);
        sigfillset(all);
        try
        {
            // A child without one of these would run in another directory, or on the descriptors of this process.
            var errno = new[]
            {
                posix_spawnattr_setsigdefault(attributes, all),
                posix_spawnattr_setflags(attributes, (short)(SETSIGDEF | s_setsid)),
                posix_spawn_file_actions_addchdir_np(actions, cwd),
                stdin < 0
                    ? posix_spawn_file_actions_addopen(actions, 0, "/dev/null", 0, 0)
                    : posix_spawn_file_actions_adddup2(actions, stdin, 0),
                posix_spawn_file_actions_adddup2(actions, stdout, 1),
                posix_spawn_file_actions_adddup2(actions, stderr, 2),
            }.FirstOrDefault(failure => failure != 0);
            var pid = 0;
            if (errno == 0)
            {
                errno = posix_spawn(
                    out pid,
                    file,
                    actions,
                    attributes,
                    [.. argv, null],
                    [.. env, null]
                );
            }
            return errno == 0 ? pid : -errno;
        }
        finally
        {
            posix_spawn_file_actions_destroy(actions);
            posix_spawnattr_destroy(attributes);
            Marshal.FreeHGlobal(memory);
        }
    }

    /// <summary>Blocks until the child has ended, and reaps it.</summary>
    internal static Ending Wait(int pid)
    {
        int status;
        while (waitpid(pid, out status, 0) < 0)
        {
            if (Marshal.GetLastWin32Error() != EINTR)
            {
                return (null, null); // someone else has reaped it
            }
        }
        return (status & 0x7f) == 0 ? ((status >> 8) & 0xff, null) : (null, status & 0x7f);
    }

    internal const int SIGKILL = 9;
    private const int EPERM = 1;
    private const int EINTR = 4;
    private const int X_OK = 1;
    private const int SETSIGDEF = 0x04;
    private static readonly int s_setsid = RuntimeInformation.IsOSPlatform(OSPlatform.OSX)
        ? 0x400
        : 0x80;

#pragma warning disable SYSLIB1054 // LibraryImport does not exist on netstandard2.0.
#pragma warning disable CA2101 // Where this runs, a string goes over as UTF-8.
    [DllImport("libc", SetLastError = true)]
    private static extern int access(string path, int mode);

    [DllImport("libc", SetLastError = true)]
    private static extern int kill(int pid, int signal);

    [DllImport("libc")]
    private static extern int posix_spawn(
        out int pid,
        string path,
        IntPtr actions,
        IntPtr attributes,
        string?[] argv,
        string?[] envp
    );

    [DllImport("libc")]
    private static extern int posix_spawnattr_init(IntPtr attributes);

    [DllImport("libc")]
    private static extern int posix_spawnattr_destroy(IntPtr attributes);

    [DllImport("libc")]
    private static extern int posix_spawnattr_setflags(IntPtr attributes, short flags);

    [DllImport("libc")]
    private static extern int posix_spawnattr_setsigdefault(IntPtr attributes, IntPtr signals);

    [DllImport("libc")]
    private static extern int sigfillset(IntPtr signals);

    [DllImport("libc")]
    private static extern int posix_spawn_file_actions_init(IntPtr actions);

    [DllImport("libc")]
    private static extern int posix_spawn_file_actions_destroy(IntPtr actions);

    [DllImport("libc")]
    private static extern int posix_spawn_file_actions_adddup2(IntPtr actions, int from, int to);

    [DllImport("libc")]
    private static extern int posix_spawn_file_actions_addopen(
        IntPtr actions,
        int descriptor,
        string path,
        int flags,
        uint mode
    );

    // glibc 2.29, musl 1.1.24, macOS 10.15.
    [DllImport("libc")]
    private static extern int posix_spawn_file_actions_addchdir_np(IntPtr actions, string path);

    [DllImport("libc", SetLastError = true)]
    private static extern int waitpid(int pid, out int status, int options);
#pragma warning restore CA2101
#pragma warning restore SYSLIB1054
}
