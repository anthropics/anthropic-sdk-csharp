#if NET
#pragma warning disable SYSLIB1045 // Advice on speed, which a test has no use for.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Anthropic.Tests.Core;

/// <summary>
/// The library reaches the file system and starts processes through <c>Core/SecureFileSystem</c> and
/// <c>Core/SecureProcesses</c> alone. This reads the sources as text and looks for the types that do either.
/// </summary>
public class LintTest
{
    private static readonly string s_root = Root();

    private static readonly Regex s_notCode = new(
        """
        //.*?$ | /\*.*?\*/ | \"{3,}.*?\"{3,} | @"(?:""|[^"])*" | "(?:\\.|[^"\\\n])*" | '(?:\\.|[^'\\\n])+'
        """,
        RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace
    );

    // To ask whether a stream is a FileStream opens nothing. Text cannot tell a path from a stream, and the library
    // reads streams through a StreamReader, so that name is left out.
    private static readonly Regex s_rawFS = new(
        """
        (?<! \bis\s+ ) (?<![\w.]) (?: (?:System\s*\.\s*)? IO\s*\.\s* (?:Compression\s*\.\s*)? )?
        (?: (?:File|Directory|ZipFile) (?= \s*\. | \s*; )
          | (?:FileInfo|DirectoryInfo|DriveInfo|FileStream|FileSystemWatcher) \b
          | Path\s*\.\s*GetTempFileName \b )
        | \busing\s+\w+\s*=\s*System\s*\.\s*IO\s*;
        | \b (?: StreamWriter | MemoryMappedFile ) \b
        """,
        RegexOptions.IgnorePatternWhitespace
    );

    // The files that are let off, by their paths from the root of the repository.
    private static readonly string[] s_rawFSFiles =
    [
        "src/Anthropic/Core/SecureFileSystem/SecureFs.cs",
        // It reads `/proc`, and looks programs up on the `PATH`.
        "src/Anthropic/Core/SecureProcesses/SecureProcess.cs",
    ];

    private static readonly Regex s_rawProcess = new(
        """
        (?<![\w.]) (?: (?:System\s*\.\s*)? Diagnostics\s*\.\s* )?
        (?: Process (?= \s*\. | \s*; | \s+\w ) | ProcessStartInfo \b )
        | (?<= \bnew\s+ ) (?: (?:System\s*\.\s*)? Diagnostics\s*\.\s* )? Process \b
        | \busing\s+\w+\s*=\s*System\s*\.\s*Diagnostics\s*;
        """,
        RegexOptions.IgnorePatternWhitespace
    );

    private static readonly string[] s_rawProcessFiles =
    [
        "src/Anthropic/Core/SecureProcesses/SecureProcess.cs",
    ];

    private static IEnumerable<string> Find(Regex banned, string source)
    {
        // An interpolated string holds code.
        var code = s_notCode.Replace(
            source,
            match =>
                match.Index > 0 && source[match.Index - 1] == '$'
                    ? match.Value
                    : Regex.Replace(match.Value, @"[^\n]", " ")
        );
        return banned
            .Matches(code)
            .Select(match =>
                code.Take(match.Index).Count(c => c == '\n') + 1 + ": " + match.Value.Trim()
            );
    }

    private static string Root([CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(file, "../../../.."));

    private static List<string> FindInSources(Regex banned, string[] listed) =>
        [
            .. (
                from path in Directory
                    .EnumerateFiles(
                        Path.Combine(s_root, "src"),
                        "*.cs",
                        SearchOption.AllDirectories
                    )
                    .Order(StringComparer.Ordinal)
                let shown = Path.GetRelativePath(s_root, path).Replace('\\', '/')
                where !Regex.IsMatch(shown, @"^src/[^/]+(\.Tests|/bin|/obj)/")
                where !listed.Contains(shown)
                from found in Find(banned, File.ReadAllText(path))
                select shown + ":" + found
            ),
        ];

    // Assert.Empty shows the first five alone.
    private static void AssertNone(List<string> found, string module) =>
        Assert.True(found.Count == 0, "Use " + module + " instead:\n" + string.Join("\n", found));

    [Fact]
    public void OnlyListedFilesCallTheFileSystemThemselves() =>
        AssertNone(FindInSources(s_rawFS, s_rawFSFiles), "Core/SecureFileSystem");

    [Fact]
    public void WithNoFileLetOffTheFileSystemModuleIsFound() =>
        Assert.NotEmpty(FindInSources(s_rawFS, []));

    [Fact]
    public void OnlyListedFilesStartProcessesThemselves() =>
        AssertNone(FindInSources(s_rawProcess, s_rawProcessFiles), "Core/SecureProcesses");

    [Fact]
    public void WithNoFileLetOffTheProcessModuleIsFound() =>
        Assert.NotEmpty(FindInSources(s_rawProcess, []));

    [Theory]
    [InlineData("File.ReadAllText(path);")]
    [InlineData("System.IO.File.Delete(path);")]
    [InlineData("IO.File.Delete(path);")]
    [InlineData("Directory . CreateDirectory(path);")]
    [InlineData("using static System.IO.File;")]
    [InlineData("using Disk = System.IO.Directory;")]
    [InlineData("using Disk = System.IO;")]
    [InlineData("using var stream = new FileStream(path, FileMode.Open);")]
    [InlineData("new FileInfo(path).Length")]
    [InlineData("ZipFile.OpenRead(path);")]
    [InlineData("System.IO.Compression.ZipFile.ExtractToDirectory(path, to);")]
    [InlineData("var temp = Path.GetTempFileName();")]
    [InlineData("using var writer = new StreamWriter(path);")]
    [InlineData("System.IO.MemoryMappedFiles.MemoryMappedFile.CreateFromFile(path);")]
    [InlineData("var text = \"a\" + File.ReadAllText(path) + \"b\";")]
    [InlineData("var text = $\"{File.ReadAllText(path)}\";")]
    [InlineData("var text = $\"size {new FileInfo(path).Length}\";")]
    public void ARawCallIsFound(string code) => Assert.Single(Find(s_rawFS, code));

    [Theory]
    [InlineData("Path.GetFileName(name);")]
    [InlineData("parameters.File.Validate();")]
    [InlineData("public required BinaryContent File { get; init; }")]
    [InlineData("// File.ReadAllText(path)")]
    [InlineData("/* new FileStream(path) */")]
    [InlineData("var text = \"File.ReadAllText(path)\";")]
    [InlineData("catch (FileNotFoundException) { }")]
    [InlineData("MyFile.Open();")]
    [InlineData("using var reader = new StreamReader(stream);")]
    [InlineData("if (stream is FileStream file) { }")]
    [InlineData("if (stream is System.IO.FileStream file) { }")]
    public void OtherCodeIsNotFound(string code) => Assert.Empty(Find(s_rawFS, code));

    [Theory]
    [InlineData("Process.Start(\"ls\");")]
    [InlineData("System.Diagnostics.Process.GetCurrentProcess().Kill();")]
    [InlineData("Diagnostics.Process.Start(\"ls\");")]
    [InlineData("using var child = new Process { StartInfo = info };")]
    [InlineData("using var child = new System.Diagnostics.Process { StartInfo = info };")]
    [InlineData("Process child = Start();")]
    [InlineData("using static System.Diagnostics.Process;")]
    [InlineData("using Run = System.Diagnostics;")]
    [InlineData("var info = new ProcessStartInfo(\"ls\");")]
    [InlineData("var text = $\"{Process.Start(name)}\";")]
    public void ARawStartIsFound(string code) => Assert.Single(Find(s_rawProcess, code));

    [Theory]
    [InlineData("Process(item);")]
    [InlineData("public Task Process(Item item) => Task.CompletedTask;")]
    [InlineData("parameters.Process.Validate();")]
    [InlineData("public required string Process { get; init; }")]
    [InlineData("Environment.ProcessId")]
    [InlineData("// Process.Start(name)")]
    [InlineData("using System.Diagnostics;")]
    public void CodeThatStartsNothingIsNotFound(string code) =>
        Assert.Empty(Find(s_rawProcess, code));
}
#endif
