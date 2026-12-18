#if NET
#pragma warning disable CA1416 // Every case is passed over where this is not Linux.
#pragma warning disable CA1857 // The text comes from the table, so it is no constant.
#pragma warning disable SYSLIB1045 // Advice on speed, which a test has no use for.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Anthropic.Core.SecureFileSystem;
using Anthropic.Core.SecureProcesses;
using static Anthropic.Tests.Core.SecureFileSystem.RunCase;
using Outcome = (object? Got, object? Want);
using Program = Anthropic.Core.SecureProcesses.Program;

namespace Anthropic.Tests.Core.SecureProcesses;

/// <summary>
/// Runs the cases of cases.json. What the child got is read back from a file that it writes, because the module takes
/// escape sequences and control characters out of output.
/// </summary>
public sealed class Runner : IAsyncLifetime
{
    internal static readonly string Table = Path.Combine(Here(), "cases.json");
    internal static readonly TimeSpan Long = TimeSpan.FromSeconds(20); // ends a call that hangs, and measures nothing

    private string _base = "";
    private JsonElement _table;
    private Program? _sh;

    /// <summary>Prints what the marker cases say.</summary>
    private Session? _shell;

    private string Out => _base + "/out";

    private static string Here([CallerFilePath] string file = "") => Path.GetDirectoryName(file)!;

    public async ValueTask InitializeAsync()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return;
        }
        var made = Directory.CreateTempSubdirectory("secure-process-").FullName;
        _base = (await SecureFs.ResolveTrustedAsync(made))[0];
        _table = JsonDocument.Parse(File.ReadAllText(Table).Replace("${BASE}", _base)).RootElement;
        foreach (var entry in Items(_table, "tree"))
        {
            if (Text(entry, "dir") is { } dir)
            {
                Directory.CreateDirectory(_base + "/" + dir);
            }
            else if (Text(entry, "link") is { } link)
            {
                File.CreateSymbolicLink(_base + "/" + link, Text(entry, "to")!);
            }
            else
            {
                var file = _base + "/" + Text(entry, "file");
                File.WriteAllText(file, "#!/bin/sh\n" + Text(entry, "script") + "\n");
                File.SetUnixFileMode(
                    file,
                    (UnixFileMode)(
                        entry.GetProperty("executable").GetBoolean() ? 0b111_101_101 : 0b110_100_100
                    )
                );
            }
        }
        _sh = await Programs.NotInside([]).AtAsync("/bin/sh");
        _shell = Session.Start(
            _sh,
            Args.Of($""),
            Env.Exactly(new Dictionary<string, string>()),
            TrustedPath.Trust(_base)
        );
    }

    public async ValueTask DisposeAsync()
    {
        if (_shell != null)
        {
            await _shell.CloseAsync();
            Directory.Delete(_base, true);
        }
    }

    internal async Task<Outcome> Run(string area, string name)
    {
        // A list in a hole that is typed string does not compile.
        // Before .NET 9 a program cannot give itself a variable with an empty value.
        string[] unmet =
        [
            "untyped-values",
            .. Environment.Version.Major < 9 ? ["empty-host-values"] : Array.Empty<string>(),
        ];
        var c = Items(_table, area).Single(c => Text(c, "name") == name);
        foreach (var need in Texts(c, "requires"))
        {
            Assert.SkipWhen(unmet.Contains(need), "needs " + need);
        }
        File.Delete(Out);
        return await (
            area switch
            {
                "args" => ArgsCase(c),
                "env" => EnvCase(c),
                "programs" => ProgramsCase(c),
                "clean" => CleanCase(c),
                _ => MarkerCase(c),
            }
        );
    }

    private Task<RunResult> Start(Program program, Args args, int maxBytes = 1 << 20) =>
        SecureProcess.RunAsync(
            program,
            args,
            TrustedPath.Trust(_base),
            Long,
            maxBytes,
            new Dictionary<int, string> { [0] = "ok" }
        );

    private static Dictionary<string, string>? Map(JsonElement c, string name) =>
        c.TryGetProperty(name, out var map)
            ? map.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString()!)
            : null;

    private static List<string> Texts(JsonElement c, string name) =>
        [.. Items(c, name).Select(x => x.GetString()!)];

    /// <summary>What the compiler makes of an interpolated string, by hand.</summary>
    private static Args Tag(List<string> strings, List<JsonElement> values)
    {
        var handler = new ArgsHandler(0, values.Count);
        for (var i = 0; i < strings.Count; i++)
        {
            handler.AppendLiteral(strings[i]);
            if (i == values.Count)
            {
                break;
            }
            if (Text(values[i], "value") is { } value)
            {
                handler.AppendFormatted(value);
            }
            else
            {
                handler.AppendFormatted(TrustedPath.Trust(Text(values[i], "path")!));
            }
        }
        return Args.Of(handler);
    }

    /// <summary>Parts stand apart, with one space between them.</summary>
    private static Args Build(IEnumerable<JsonElement> parts)
    {
        var strings = new List<string> { "" };
        var between = "";
        foreach (var part in parts)
        {
            strings[^1] += between + (Text(part, "literal") ?? Text(part, "attached"));
            between = " ";
            if (!Has(part, "literal"))
            {
                strings.Add("");
            }
        }
        return Tag(strings, [.. parts.Where(part => !Has(part, "literal"))]);
    }

    private string[] Written() => File.ReadAllText(Out).Split('\0')[..^1];

    private static string Octal(string hex) =>
        string.Concat(
            Convert.FromHexString(hex).Select(b => "\\" + Convert.ToString(b, 8).PadLeft(3, '0'))
        );

    /// <summary>While the body runs, the host has the variables of the case and no other.</summary>
    private static async Task<Outcome> WithHost(
        JsonElement c,
        object? want,
        Func<Task<object?>> body
    )
    {
        want = Has(c, "refused") ? "refused" : want;
        var before = Environment.GetEnvironmentVariables();
        static void SetHost(IEnumerable<(string Name, string? Value)> vars)
        {
            foreach (string name in Environment.GetEnvironmentVariables().Keys)
            {
                Environment.SetEnvironmentVariable(name, null);
            }
            foreach (var (name, value) in vars)
            {
                Environment.SetEnvironmentVariable(name, value);
            }
        }
        SetHost(Map(c, "host")!.Select(pair => (pair.Key, (string?)pair.Value)));
        try
        {
            return (await body(), want);
        }
        catch (SecureProcessException e) when (e.Code == SecureProcessErrorCode.InvalidArgument)
        {
            return ("refused", want);
        }
        finally
        {
            SetHost(before.Keys.Cast<string>().Select(name => (name, (string?)before[name])));
        }
    }

    private async Task<Outcome> ArgsCase(JsonElement c)
    {
        const string Dump = "out=$1; shift; for a; do printf \"%s\\0\" \"$a\"; done > \"$out\"";
        var (dump, @out) = (
            JsonSerializer.SerializeToElement(new { value = Dump }),
            JsonSerializer.SerializeToElement(new { path = Out })
        );
        static JsonElement Literal(string literal) =>
            JsonSerializer.SerializeToElement(new { literal });
        var template = Texts(c, "template");
        object want = Has(c, "refused") ? "refused" : Texts(c, "argv");
        Args built;
        try
        {
            built = Has(c, "parts")
                ? Build([Literal("-c"), dump, Literal("sh"), @out, .. Items(c, "parts")])
                : Tag(
                    ["-c ", " sh ", " " + template[0], .. template.Skip(1)],
                    [dump, @out, .. Items(c, "values")]
                );
        }
        catch (SecureProcessException e) when (e.Code == SecureProcessErrorCode.InvalidArgument)
        {
            return ("refused", want);
        }
        await Start(_sh!, built);
        return (Written(), want);
    }

    private Task<Outcome> EnvCase(JsonElement c) =>
        WithHost(
            c,
            new SortedDictionary<string, string>(Map(c, "sees") ?? [], StringComparer.Ordinal),
            async () =>
            {
                // With no shell in between: a shell adds variables of its own.
                var cp = await Programs.NotInside([]).AtAsync("/usr/bin/cp");
                var argv = Args.Of($"/proc/self/environ {TrustedPath.Trust(Out)}");
                var call = c.GetProperty("call");
                if (Text(call, "kind") == "run")
                {
                    await Start(cp, argv);
                }
                else
                {
                    var session = Session.Start(
                        cp,
                        argv,
                        Map(call, "vars") is { } vars
                            ? Env.Exactly(vars)
                            : Env.HostWithout(Texts(call, "names"), Map(call, "add")),
                        TrustedPath.Trust(_base)
                    );
                    try
                    {
                        await session.ExchangeAsync(_ => "", 10, Long);
                    }
                    // Closed: it was over before the exchange began.
                    catch (SecureProcessException e)
                        when (e.Code
                                is SecureProcessErrorCode.UnexpectedExit
                                    or SecureProcessErrorCode.Closed
                        ) { }
                    finally
                    {
                        await session.CloseAsync();
                    }
                }
                var sees = Written()
                    .ToDictionary(
                        line => line[..line.IndexOf('=')],
                        line => line[(line.IndexOf('=') + 1)..]
                    );
                return new SortedDictionary<string, string>(sees, StringComparer.Ordinal);
            }
        );

    private Task<Outcome> ProgramsCase(JsonElement c) =>
        WithHost(
            c,
            Text(c, "answer") ?? Text(c, "prints"),
            async () =>
            {
                var dirs = Texts(c, "notInside").Select(TrustedPath.Trust);
                var programs = Programs.NotInside([.. dirs]);
                try
                {
                    var program = Text(c, "find") is { } name
                        ? await programs.FindAsync(name)
                        : await programs.AtAsync(Text(c, "at")!);
                    return program is null
                        ? "none"
                        : (
                            await Start(program, Build(Items(c, "parts"))) as RunResult.Whole
                        )?.Stdout;
                }
                catch (SecureProcessException e) when (e.Code == SecureProcessErrorCode.CannotStart)
                {
                    return "cannot-start";
                }
            }
        );

    private async Task<Outcome> CleanCase(JsonElement c)
    {
        var result = await Start(
            _sh!,
            Args.Of($"-c {"printf '" + Octal(Text(c, "hex")!) + "'"}"),
            (int)(Number(c, "maxBytes") ?? 1 << 20)
        );
        return (
            result,
            Text(c, "head") is { } head
                ? new RunResult.Truncated(head)
                : new RunResult.Whole("ok", Text(c, "text")!)
        );
    }

    private async Task<Outcome> MarkerCase(JsonElement c)
    {
        var (previous, marker) = ("", "");
        string Filled(string text) =>
            Regex.Replace(
                text.Replace("{PREVIOUS}", previous),
                @"\{MARK(?::(\d+):(\d+))?\}",
                m =>
                    m.Groups[1].Success
                        ? marker[int.Parse(m.Groups[1].Value)..int.Parse(m.Groups[2].Value)]
                        : marker
            );
        // The call before this one, so that there is a marker that no longer counts. It also takes in whatever followed
        // the marker's line in the case before.
        await _shell!.ExchangeAsync(made => $"echo {previous = made}; echo {made} >&2\n", 10, Long);
        var answer = await _shell.ExchangeAsync(
            made =>
            {
                marker = made;
                string Printf(string w) =>
                    "printf '" + (w.StartsWith('{') ? Filled(w) : Octal(w)) + "'";
                var writes = Texts(c, "stdout")
                    .Select(Printf)
                    .Concat(Texts(c, "stderr").Select(w => Printf(w) + " >&2"));
                return string.Join(Has(c, "pause") ? "; /bin/sleep 0.02; " : "; ", writes) + "\n";
            },
            (int)Number(c, "maxBytes")!,
            Long
        );
        using var want = JsonDocument.Parse(Filled(c.GetProperty("answer").GetRawText()));
        string Want(string name) => Text(want.RootElement, name)!;
        return (
            answer,
            want.RootElement.GetProperty("truncated").GetBoolean()
                ? new Exchange.Truncated(Want("stdoutHead"), Want("stderrHead"), Want("rest"))
                : new Exchange.Whole(Want("stdout"), Want("stderr"), Want("rest"))
        );
    }
}
#endif
