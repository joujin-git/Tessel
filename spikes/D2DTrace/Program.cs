// SPDX-License-Identifier: GPL-3.0-or-later
//
// 실험: Direct2D 로 그릴 때 그래픽 드라이버·Direct3D 가 %LOCALAPPDATA% 나 레지스트리에 흔적(셰이더 캐시 등)을
// 남기는가. 작은 창을 띄워 약 1.5초 그리고 닫는다. 흔적 측정은 Measure-Trace.ps1 이 실행 전후를 비교한다.
// 실행법·결과는 spikes/README.md.
//
//   D2DTrace hw    — 기본 렌더 타깃 (그래픽 카드가 있으면 하드웨어로 그림)
//   D2DTrace sw    — 소프트웨어 렌더 타깃 (D2D1_RENDER_TARGET_TYPE_SOFTWARE, 그래픽 카드 안 씀)
//   D2DTrace none  — 대조군: 같은 창만 띄우고 Direct2D 는 쓰지 않음

using System.Diagnostics;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Graphics.Direct2D;
using Windows.Win32.Graphics.Direct2D.Common;
using Windows.Win32.Graphics.Dxgi;
using Windows.Win32.UI.WindowsAndMessaging;

const int Width = 360;
const int Height = 240;
const int Frames = 90;
const int FrameMilliseconds = 16;

string mode = args.Length > 0 ? args[0] : "hw";
if (mode is not ("hw" or "sw" or "none"))
{
    Console.WriteLine("usage: D2DTrace hw|sw|none");
    return 2;
}

unsafe
{
    // 클래스 등록 없이 쓸 수 있는 기본 STATIC 클래스로 최상위 창을 만든다 — 그리기 대상만 있으면 된다.
    HWND hwnd = PInvoke.CreateWindowEx(0, "STATIC", $"D2DTrace ({mode})",
        WINDOW_STYLE.WS_OVERLAPPEDWINDOW | WINDOW_STYLE.WS_VISIBLE, 100, 100, Width, Height, HWND.Null, null, null, null);
    if (hwnd.IsNull)
    {
        Console.WriteLine("FAIL CreateWindowEx");
        return 1;
    }

    var clock = Stopwatch.StartNew();
    string detail = "";

    if (mode == "none")
    {
        for (int i = 0; i < Frames; i++) { Pump(); Thread.Sleep(FrameMilliseconds); }
        detail = "Direct2D 안 씀";
    }
    else
    {
        // IID_ID2D1Factory — CsWin32 가 생성한 인터페이스의 [Guid] 와 같은 값.
        var iidFactory = new Guid("06152247-6F50-465A-9245-118BFD3B6007");
        PInvoke.D2D1CreateFactory(D2D1_FACTORY_TYPE.D2D1_FACTORY_TYPE_SINGLE_THREADED, iidFactory, null, out object factoryObject)
            .ThrowOnFailure();
        var factory = (ID2D1Factory)factoryObject;

        var targetProperties = new D2D1_RENDER_TARGET_PROPERTIES
        {
            type = mode == "sw"
                ? D2D1_RENDER_TARGET_TYPE.D2D1_RENDER_TARGET_TYPE_SOFTWARE
                : D2D1_RENDER_TARGET_TYPE.D2D1_RENDER_TARGET_TYPE_DEFAULT,
        };
        var hwndProperties = new D2D1_HWND_RENDER_TARGET_PROPERTIES
        {
            hwnd = hwnd,
            pixelSize = new D2D_SIZE_U { width = Width, height = Height },
        };
        factory.CreateHwndRenderTarget(in targetProperties, in hwndProperties, out ID2D1HwndRenderTarget target);

        var hardwareProbe = new D2D1_RENDER_TARGET_PROPERTIES { type = D2D1_RENDER_TARGET_TYPE.D2D1_RENDER_TARGET_TYPE_HARDWARE };
        bool hardwareSupported = target.IsSupported(in hardwareProbe);

        target.CreateSolidColorBrush(new D2D1_COLOR_F { r = 0.25f, g = 0.55f, b = 1f, a = 0.8f }, null, out ID2D1SolidColorBrush brush);

        int failedFrames = 0;
        for (int i = 0; i < Frames; i++)
        {
            Pump();
            float x = 20 + (i * 2 % (Width - 140));
            target.BeginDraw();
            target.Clear(new D2D1_COLOR_F { r = 0.1f, g = 0.1f, b = 0.12f, a = 1f });
            target.FillRectangle(new D2D_RECT_F { left = x, top = 40, right = x + 100, bottom = 140 }, brush);
            target.FillEllipse(new D2D1_ELLIPSE { point = new() { x = x + 50, y = 170 }, radiusX = 40, radiusY = 20 }, brush);
            if (target.EndDraw().Failed) failedFrames++;
            Thread.Sleep(FrameMilliseconds);
        }
        detail = $"이 렌더 타깃이 하드웨어 모드를 지원: {(hardwareSupported ? "예" : "아니오")}, 실패 프레임 {failedFrames}/{Frames}";
    }

    PInvoke.DestroyWindow(hwnd);
    Console.WriteLine($"OK   mode={mode} {detail} ({clock.ElapsedMilliseconds} ms)");
    Console.WriteLine($"     기본 그래픽 어댑터(DXGI 0번 — HWND 렌더 타깃이 쓰는 어댑터): {DefaultAdapter()}");
}

return 0;

static unsafe string DefaultAdapter()
{
    // IID_IDXGIFactory1 — CsWin32 가 생성한 인터페이스의 [Guid] 와 같은 값.
    var iid = new Guid("770AAE78-F26F-4DBA-A829-253C83D1B387");
    if (PInvoke.CreateDXGIFactory1(&iid, out object factoryObject).Failed) return "(조회 실패)";
    var factory = (IDXGIFactory1)factoryObject;
    if (factory.EnumAdapters1(0, out IDXGIAdapter1 adapter).Failed) return "(어댑터 없음)";
    DXGI_ADAPTER_DESC1 desc = adapter.GetDesc1();
    return $"{desc.Description.ToString()} (VendorId 0x{desc.VendorId:X4})";
}

static void Pump()
{
    while (PInvoke.PeekMessage(out MSG msg, HWND.Null, 0, 0, PEEK_MESSAGE_REMOVE_TYPE.PM_REMOVE))
    {
        PInvoke.TranslateMessage(in msg);
        PInvoke.DispatchMessage(in msg);
    }
}
