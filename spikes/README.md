# spikes — 결정용 실험 프로그램

기술 결정을 내리기 전에 사실을 확인하려고 만든 작은 프로그램들이다. **앱 빌드에 들어가지 않는다**(솔루션 `Tessella.slnx` 에 없음). 다른 장비나 드라이버 업데이트 뒤에 같은 실험을 다시 돌릴 수 있도록 남겨 둔다. AOT·CsWin32 설정은 `src/Tessella/Tessella.csproj` 와 같게 맞춘다 — 그래야 결과가 앱에 그대로 적용된다.

## InteropCheck — CsWin32 선언이 NativeAOT exe 에서 동작하는가

```powershell
dotnet publish spikes/InteropCheck/InteropCheck.csproj -c Release -r win-x64
spikes/InteropCheck/bin/Release/net10.0-windows/win-x64/publish/InteropCheck.exe
```

CsWin32 AOT 모드(`CsWin32RunAsBuildTask` + `DisableRuntimeMarshalling`)로 만든 선언을 실제로 부른다. 일반 함수(`LibraryImport`)와 COM 인터페이스(`GeneratedComInterface`) 둘 다.

**결과 (2026-12-11, Windows 11 노트북)** — 전부 통과, exe 1.8MB
- 일반 함수: `FindWindow`, `GetForegroundWindow`, `GetWindowRect`, `DwmGetWindowAttribute(DWMWA_EXTENDED_FRAME_BOUNDS)`, `GetDpiForWindow` 정상
- 같은 창의 `GetWindowRect` 는 `(-7,0)-(1727,1399)`, DWM 실제 경계는 `(0,0)-(1720,1392)` — Windows 10/11 의 보이지 않는 리사이즈 테두리(7px)가 실제로 있음을 확인. CLAUDE.md 구현 원칙(좌표는 `DWMWA_EXTENDED_FRAME_BOUNDS` 기준)의 근거
- COM: `IVirtualDesktopManager` 생성, `IsWindowOnCurrentVirtualDesktop`, `GetWindowDesktopId` 정상
- 콘솔 프로그램의 주 스레드는 .NET 런타임이 이미 MTA 로 초기화해 두어 `CoInitializeEx(STA)` 가 `RPC_E_CHANGED_MODE` 를 돌려준다(정상). Tessella 앱은 `Main` 에 `[STAThread]` 가 있다

**함께 확인한 것 — Windows 버전 경고(CA1416)**: CsWin32 는 API 마다 최소 Windows 버전을 표시해 경고를 낸다. `net10.0-windows` 의 기본 최소 OS 가 Windows 7 이라서다.
- 소스에 `[assembly: SupportedOSPlatform("windows10.0.22000")]` 를 적어도 경고가 그대로였다
- `<SupportedOSPlatformVersion>10.0.22000.0</SupportedOSPlatformVersion>` 만 올리면 `NETSDK1135` 빌드 오류
- 대상 프레임워크를 `net10.0-windows10.0.22000.0` 로 바꾸면 경고는 사라지지만 Windows 런타임 연동 코드가 들어가 exe 가 1.8MB → 3.5MB
- → 경고만 끄기로 결정(`NoWarn CA1416`). 22000 보다 새 API 는 reviewer 가 생성 코드로 확인한다

## D2DTrace — Direct2D 가 흔적을 남기는가

```powershell
dotnet publish spikes/D2DTrace/D2DTrace.csproj -c Release -r win-x64
pwsh -NoProfile -File spikes/D2DTrace/Measure-Trace.ps1 -Exe spikes/D2DTrace/bin/Release/net10.0-windows/win-x64/publish/D2DTrace.exe
```

`D2DTrace.exe` 는 작은 창을 띄워 약 1.5초 동안 그리고 닫는다 — `hw`(기본 렌더 타깃, 그래픽 카드), `sw`(소프트웨어 렌더 타깃), `none`(대조군 — Direct2D 안 씀). `Measure-Trace.ps1` 은 모드마다 실행 전후를 비교한다(스크립트 자체는 아무것도 쓰지 않음).
1. 그래픽 캐시 폴더 — `%LOCALAPPDATA%\D3DSCache`, `AMD`, `NVIDIA`, `NVIDIA Corporation`, `Intel`, `%ProgramData%\NVIDIA Corporation\NV_Cache`, `%ProgramData%\AMD`
2. HKCU 레지스트리 — `Software\Microsoft\Direct3D`·`DirectX`·`Direct2D`, `Software\AMD`·`ATI`·`NVIDIA Corporation`·`Intel`
3. `%LOCALAPPDATA%`·`%APPDATA%`·`LocalLow` 전체에서 실행 중에 쓰인 파일 — 다른 프로그램이 늘 쓰는 곳은 접어서 개수만 보인다. 이 잡음이 매번 수십~수백 건 잡히는 것이 **측정이 실제로 쓰기를 잡는다는 양성 대조군**이다

**결과 (2026-12-11, Windows 11 노트북, GPU: NVIDIA GeForce RTX 4060 Laptop + AMD Radeon 610M)** — 두 번 측정, 둘 다 같은 결과

| 실행 | 그래픽 캐시 폴더 | HKCU 그래픽 키 | AppData 전체 (잡음 제외) |
|---|---|---|---|
| `none` (대조군) | 변화 없음 | 변화 없음 | 0건 (잡음 49건) |
| `hw` 1회차 — 하드웨어 지원 "예", 실패 프레임 0/90 | 변화 없음 | 변화 없음 | 0건 (잡음 214건) |
| `hw` 2회차 | 변화 없음 | 변화 없음 | 0건 (잡음 357건) |
| `sw` — 하드웨어 지원 "아니오" | 변화 없음 | 변화 없음 | 0건 (잡음 507건) |

- HWND 렌더 타깃이 쓴 기본 어댑터(DXGI 0번)는 **NVIDIA RTX 4060** 이었다
- → **Direct2D(그래픽 카드 사용)로 결정** (portable-design.md 11절)

**아직 확인하지 않은 것 — 해당 기능을 만들 때 이 스크립트로 다시 잰다**
- 글자 그리기(DirectWrite), Direct2D 효과(흐림 등), 비트맵 — 이번에는 사각형·타원만 그렸다
- AMD·Intel 그래픽이 기본 어댑터인 장비 — 이 노트북은 NVIDIA 가 0번이었다
- 앱 전체의 흔적 — portable-design.md 12절 방식(실행 전후 비교 + 프로세스별 기록)으로 P1 에서 잰다. 이 스크립트의 전후 비교를 앱 전체 범위로 넓혀 쓴다. 목표는 이 PC 의 Windows Sandbox 다. 지금은 이 PC(.vhd 네이티브 부팅)에서 기능을 켜면 무한 재부팅이 나서, 쓸 수 있게 될 때까지는 위 방식으로 한다(2026-12-12 결정)
