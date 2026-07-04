using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using KodePet.Domain;

namespace KodePet.Infrastructure;

public interface IActiveWindowMonitor
{
    WindowContext GetCurrentWindow(DateTimeOffset now);
}

public sealed class ActiveWindowMonitor : IActiveWindowMonitor
{
    private nint lastHwnd;
    private DateTimeOffset startedAt;

    public WindowContext GetCurrentWindow(DateTimeOffset now)
    {
        var hwnd = NativeMethods.GetForegroundWindow();
        if (hwnd == nint.Zero)
        {
            return new WindowContext(nint.Zero, 0, "unknown", null, null, now, TimeSpan.Zero);
        }

        if (hwnd != lastHwnd)
        {
            lastHwnd = hwnd;
            startedAt = now;
        }

        NativeMethods.GetWindowThreadProcessId(hwnd, out var processId);

        var title = GetWindowTitle(hwnd);
        var processName = "unknown";
        string? executablePath = null;

        try
        {
            using var process = Process.GetProcessById((int)processId);
            processName = process.ProcessName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
                ? process.ProcessName
                : process.ProcessName + ".exe";
            executablePath = process.MainModule?.FileName;
        }
        catch
        {
            // 権限やプロセス終了タイミングにより取得できない場合は監視を継続する
        }

        return new WindowContext(
            hwnd,
            (int)processId,
            processName,
            executablePath,
            title,
            startedAt == default ? now : startedAt,
            now - (startedAt == default ? now : startedAt));
    }

    private static string? GetWindowTitle(nint hwnd)
    {
        var length = NativeMethods.GetWindowTextLength(hwnd);
        if (length <= 0)
        {
            return null;
        }

        var builder = new StringBuilder(length + 1);
        NativeMethods.GetWindowText(hwnd, builder, builder.Capacity);
        return builder.ToString();
    }
}

public interface IIdleTimeMonitor
{
    TimeSpan GetIdleTime();
}

public sealed class IdleTimeMonitor : IIdleTimeMonitor
{
    public TimeSpan GetIdleTime()
    {
        var info = new NativeMethods.LastInputInfo
        {
            CbSize = (uint)Marshal.SizeOf<NativeMethods.LastInputInfo>()
        };

        if (!NativeMethods.GetLastInputInfo(ref info))
        {
            return TimeSpan.Zero;
        }

        var elapsed = unchecked(Environment.TickCount - (int)info.DwTime);
        return TimeSpan.FromMilliseconds(Math.Max(0, elapsed));
    }
}

internal static partial class NativeMethods
{
    [DllImport("user32.dll")]
    internal static extern nint GetForegroundWindow();

    [DllImport("user32.dll")]
    internal static extern uint GetWindowThreadProcessId(nint hWnd, out uint processId);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern int GetWindowText(nint hWnd, StringBuilder text, int count);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    internal static extern int GetWindowTextLength(nint hWnd);

    [DllImport("user32.dll")]
    internal static extern bool GetLastInputInfo(ref LastInputInfo info);

    [StructLayout(LayoutKind.Sequential)]
    internal struct LastInputInfo
    {
        public uint CbSize;
        public uint DwTime;
    }
}
