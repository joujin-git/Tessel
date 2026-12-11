// SPDX-License-Identifier: GPL-3.0-or-later
//
// 실험: CsWin32 AOT 모드(LibraryImport + GeneratedComInterface)로 만든 선언이 NativeAOT exe 에서
// 실제로 동작하는가 — 일반 함수와 COM 인터페이스 둘 다. 실행법·결과는 spikes/README.md.

using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Graphics.Dwm;
using Windows.Win32.System.Com;
using Windows.Win32.UI.Shell;

var failures = 0;
void Report(string name, bool ok, string detail)
{
    Console.WriteLine($"{(ok ? "OK  " : "FAIL")} {name}: {detail}");
    if (!ok) failures++;
}

static string Show(RECT r) => $"({r.left},{r.top})-({r.right},{r.bottom})";

unsafe
{
    // ── 1) 일반 함수 (LibraryImport) ──
    HWND taskbar = PInvoke.FindWindow("Shell_TrayWnd", null);
    Report("FindWindow(Shell_TrayWnd)", !taskbar.IsNull, $"0x{(nint)taskbar.Value:X}");

    HWND fg = PInvoke.GetForegroundWindow();
    Report("GetForegroundWindow", !fg.IsNull, $"0x{(nint)fg.Value:X}");

    if (!fg.IsNull)
    {
        bool gotRect = PInvoke.GetWindowRect(fg, out RECT rect);
        Report("GetWindowRect", gotRect, Show(rect));

        // CLAUDE.md 구현 원칙: 창 좌표는 DWMWA_EXTENDED_FRAME_BOUNDS 기준.
        RECT frame = default;
        HRESULT hr = PInvoke.DwmGetWindowAttribute(fg, DWMWINDOWATTRIBUTE.DWMWA_EXTENDED_FRAME_BOUNDS,
            MemoryMarshal.AsBytes(new Span<RECT>(ref frame)));
        Report("DwmGetWindowAttribute(EXTENDED_FRAME_BOUNDS)", hr.Succeeded, $"{Show(frame)} hr=0x{hr.Value:X8}");

        uint dpi = PInvoke.GetDpiForWindow(fg);
        Report("GetDpiForWindow", dpi >= 96, dpi.ToString());
    }

    // ── 2) COM (GeneratedComInterface) — 가상 데스크톱 관리자 (공개 문서화된 인터페이스) ──
    // 콘솔 앱의 주 스레드는 .NET 런타임이 이미 MTA 로 초기화해 두므로 STA 요청은 RPC_E_CHANGED_MODE 가 정상이다.
    // (Tessella 앱은 Main 에 [STAThread] 가 있어 런타임이 STA 로 초기화한다.)
    HRESULT init = PInvoke.CoInitializeEx(COINIT.COINIT_APARTMENTTHREADED);
    bool alreadyMta = init == HRESULT.RPC_E_CHANGED_MODE;
    Report("CoInitializeEx", init.Succeeded || alreadyMta, $"hr=0x{init.Value:X8}{(alreadyMta ? " (런타임이 이미 MTA 로 초기화 — 정상)" : "")}");

    try
    {
        IVirtualDesktopManager vdm = VirtualDesktopManager.CreateInstance<IVirtualDesktopManager>();
        Report("CoCreateInstance(VirtualDesktopManager)", vdm is not null, vdm?.GetType().Name ?? "null");

        if (vdm is not null && !fg.IsNull)
        {
            vdm.IsWindowOnCurrentVirtualDesktop(fg, out BOOL onCurrent);
            Report("IVirtualDesktopManager.IsWindowOnCurrentVirtualDesktop(foreground)", onCurrent, onCurrent ? "TRUE" : "FALSE");

            vdm.GetWindowDesktopId(fg, out Guid desktopId);
            Report("IVirtualDesktopManager.GetWindowDesktopId(foreground)", desktopId != Guid.Empty, desktopId.ToString());
        }
    }
    catch (Exception ex)
    {
        Report("COM 호출", false, $"{ex.GetType().Name}: {ex.Message}");
    }
}

Console.WriteLine(failures == 0 ? "결과: 전부 통과" : $"결과: 실패 {failures}건");
return failures == 0 ? 0 : 1;
