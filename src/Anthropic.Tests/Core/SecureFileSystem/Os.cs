#if NET
#pragma warning disable SYSLIB1054 // LibraryImport needs unsafe code, which this project does not allow.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Anthropic.Tests.Core.SecureFileSystem;

/// <summary>
/// What the tests do to the host, behind the module's back. Linux only, but for what FileOwnerTest calls.
/// Paths are bytes, because some fixtures have names that are not UTF-8.
/// </summary>
internal static class Os
{
    [DllImport("libc")]
    internal static extern uint umask(uint mask);

    [DllImport("libc")]
    internal static extern uint geteuid();

    [DllImport("libc", SetLastError = true)]
    private static extern int mkdir(byte[] path, uint mode);

    [DllImport("libc", SetLastError = true)]
    private static extern int mkfifo(byte[] path, uint mode);

    [DllImport("libc", SetLastError = true)]
    private static extern int chmod(byte[] path, uint mode);

    [DllImport("libc", SetLastError = true)]
    private static extern int symlink(byte[] target, byte[] path);

    [DllImport("libc", SetLastError = true)]
    private static extern int link(byte[] target, byte[] path);

    [DllImport("libc", SetLastError = true)]
    private static extern int rename(byte[] from, byte[] to);

    [DllImport("libc", SetLastError = true)]
    private static extern nint realpath(byte[] path, byte[] resolved);

    [DllImport("libc", SetLastError = true)]
    private static extern int open(byte[] path, int flags, uint mode);

    [DllImport("libc", SetLastError = true)]
    private static extern nint write(int fd, byte[] buffer, nint count);

    [DllImport("libc", SetLastError = true)]
    private static extern nint read(int fd, byte[] buffer, nint count);

    [DllImport("libc")]
    private static extern int close(int fd);

    [DllImport("libc", SetLastError = true)]
    private static extern nint syscall(
        nint number,
        nint dir,
        byte[] path,
        nint flags,
        nint mask,
        byte[] buffer
    );

    private static byte[] Z(string text) => Encoding.UTF8.GetBytes(text + "\0");

    private static byte[] Z(byte[] raw) => [.. raw, 0];

    private static void Must(int result, string what)
    {
        if (result != 0)
        {
            throw new IOException(what + ": errno " + Marshal.GetLastWin32Error());
        }
    }

    /// <summary>Everything after the first <paramref name="from"/> bytes, with mode 755.</summary>
    internal static void MkdirAll(byte[] path, int from)
    {
        for (var i = from + 1; i <= path.Length; i++)
        {
            // 17 is EEXIST.
            if (
                (i == path.Length || path[i] == '/')
                && mkdir(Z([.. path.Take(i)]), 0b111_101_101) != 0
                && Marshal.GetLastWin32Error() != 17
            )
            {
                throw new IOException("mkdir: errno " + Marshal.GetLastWin32Error());
            }
        }
    }

    internal static void Mkfifo(byte[] path) => Must(mkfifo(Z(path), 0b110_100_100), "mkfifo");

    internal static void Chmod(byte[] path, int mode) => Must(chmod(Z(path), (uint)mode), "chmod");

    internal static void Symlink(byte[] target, byte[] path) =>
        Must(symlink(Z(target), Z(path)), "symlink");

    internal static void Link(byte[] target, byte[] path) => Must(link(Z(target), Z(path)), "link");

    internal static void Rename(string from, string to) => Must(rename(Z(from), Z(to)), "rename");

    internal static void WriteFile(byte[] path, byte[] content)
    {
        // O_WRONLY | O_CREAT | O_TRUNC
        var fd = open(Z(path), 0x241, 0b110_110_110);
        Must(fd < 0 ? -1 : 0, "open");
        for (var done = 0; done < content.Length; )
        {
            done += (int)write(fd, [.. content.Skip(done)], content.Length - done);
        }
        _ = close(fd);
    }

    /// <summary>Not File.ReadAllBytes: the runtime refuses a file that this process has open for writing.</summary>
    internal static byte[] ReadFile(string path)
    {
        var fd = open(Z(path), 0, 0);
        Must(fd < 0 ? -1 : 0, "open");
        using var all = new MemoryStream();
        var buffer = new byte[65536];
        for (int count; (count = (int)read(fd, buffer, buffer.Length)) > 0; )
        {
            all.Write(buffer, 0, count);
        }
        _ = close(fd);
        return all.ToArray();
    }

    internal readonly record struct Lstat(int Mode, uint Uid, long Size, long MtimeNs, long CtimeNs)
    {
        internal string Kind =>
            (Mode & 0xF000) switch
            {
                0x8000 => "file",
                0x4000 => "dir",
                0xA000 => "link",
                _ => "other",
            };

        internal string Octal => Convert.ToString(Mode & 0xFFF, 8);
    }

    /// <summary><c>null</c>: nothing is there. x64 and arm64.</summary>
    internal static Lstat? Status(string path)
    {
        var buffer = new byte[256];
        if (
            syscall(
                RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? 291 : 332,
                -100,
                Z(path),
                0x100,
                0x7ff,
                buffer
            ) != 0
        )
        {
            return null;
        }
        long Time(int at) =>
            BitConverter.ToInt64(buffer, at) * 1_000_000_000
            + BitConverter.ToUInt32(buffer, at + 8);
        return new Lstat(
            BitConverter.ToUInt16(buffer, 0x1c),
            BitConverter.ToUInt32(buffer, 0x14),
            BitConverter.ToInt64(buffer, 0x28),
            Time(0x70),
            Time(0x60)
        );
    }

    /// <summary>Sorted by bytes. A name that is not UTF-8 shows as U+FFFD.</summary>
    internal static List<string> Names(string directory) =>
        [
            .. Directory
                .EnumerateFileSystemEntries(directory)
                .Select(path => path.Substring(path.LastIndexOf('/') + 1))
                .Order(
                    Comparer<string>.Create(
                        (a, b) =>
                            Encoding
                                .UTF8.GetBytes(a)
                                .AsSpan()
                                .SequenceCompareTo(Encoding.UTF8.GetBytes(b))
                    )
                ),
        ];

    /// <summary>Every entry at and below a path: its name, kind, mode, and content or link target.</summary>
    internal static List<string> Snapshot(string at, string shown = ".", List<string>? into = null)
    {
        into ??= [];
        var status = Status(at);
        into.Add(
            shown
                + " "
                + status?.Kind switch
                {
                    null => "missing",
                    "link" => "link " + new FileInfo(at).LinkTarget,
                    "file" => "file "
                        + status.Value.Octal
                        + " "
                        + Convert.ToHexString(ReadFile(at)),
                    var kind => kind + " " + status.Value.Octal,
                }
        );
        if (status?.Kind == "dir")
        {
            foreach (var name in Names(at))
            {
                Snapshot(at + "/" + name, shown + "/" + name, into);
            }
        }
        return into;
    }

    internal static void RemoveAll(string path)
    {
        try
        {
            if (Status(path)?.Kind == "dir")
            {
                Directory.Delete(path, recursive: true);
            }
            else
            {
                File.Delete(path);
            }
        }
        catch (Exception e)
            when (e is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Directories without permissions, names that are not UTF-8, trees too deep to recurse into, and host
            // paths longer than the OS takes.
            string[] remove = ["-c", "chmod -R u+rwx \"$1\"; rm -rf \"$1\"", "sh", path];
            using var process = Process.Start("sh", remove);
            process.WaitForExit();
            Assert.Equal(0, process.ExitCode);
        }
    }

    /// <summary>Descriptors of this process that lead to something at or below a directory.</summary>
    internal static List<string> OpenDescriptors(string directory) =>
        [
            .. Directory
                .EnumerateFileSystemEntries("/proc/self/fd")
                .Select(descriptor => new FileInfo(descriptor).LinkTarget ?? "")
                .Where(target => target.StartsWith(directory, StringComparison.Ordinal)),
        ];

    /// <summary>By its real path: the table compares host paths.</summary>
    internal static string NewBase()
    {
        var real = new byte[4097];
        _ = realpath(Z(Directory.CreateTempSubdirectory("secure-fs-").FullName), real);
        return Encoding.UTF8.GetString(real, 0, Array.IndexOf(real, (byte)0));
    }
}
#endif
