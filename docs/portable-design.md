# Tessella 포터블 설계와 구현 원칙

`CLAUDE.md`의 "포터블 절대 규칙"과 "구현 원칙"을 자세히 풀어 둔 문서다.

## 1. 파일 배치

```
Tessella.exe
config\
  settings.json          # 일반 설정, 단축키, 제외 앱
  layouts\*.json         # 사용자 존 레이아웃 (EDIT-06)
  workspaces\*.json      # 워크스페이스 정의 (WS-*)
state\
  journal.json           # 다른 창에 가한 변경 기록 (원복용, 5절)
  zone-history.json      # 앱별 마지막 존 (MEM-01)
logs\
  tessella-YYYYMMDD.log
```

- 모든 경로는 exe가 있는 폴더를 기준으로 계산한다
- exe 폴더에 쓰기 권한이 없으면(예: Program Files 아래) 시작할 때 경고하고 읽기 전용으로 동작한다. AppData로 조용히 대체하지 않는다
- 설정 파일은 사람이 직접 편집할 수 있는 JSON으로 두고, 실행 중 변경을 감지해 다시 읽는다

## 2. 시스템 흔적 정책

기본값은 "시스템에 아무것도 쓰지 않음"이다. 아래 항목은 사용자가 명시적으로 켰을 때만 허용한다.

| 항목 | 방식 | 해제 |
|---|---|---|
| 로그인 시 자동 시작 | 시작 프로그램 폴더에 바로가기 | 옵션 끄기, 또는 흔적 제거 메뉴 |
| 관리자 권한 자동 시작 | 작업 스케줄러에 작업 등록 | 별도 opt-in, 흔적 제거 메뉴로 삭제 |
| Windows 기본 스냅 끄기 | 시스템 설정 변경 | 변경 전 값을 저장해 두고, 옵션을 끄거나 앱을 종료할 때 원복 |

- "흔적 제거" 메뉴: Tessella가 시스템에 만든 것(바로가기, 예약 작업, 바뀐 시스템 설정)을 한 번에 원래대로 돌린다
- HKCU의 Run 키도 레지스트리이므로 자동 시작에 쓰지 않는다

### Windows가 자동으로 남기는 기록 (예외)

Tessella가 쓰지 않아도 Windows가 모든 프로그램에 대해 남기는 기록이 있다. 어떤 구현으로도 막을 수 없으므로 포터블 검증에서는 아래 목록만 예외로 둔다(2026-12-11 결정). 이 목록에 없는 흔적은 Tessella의 결함이다.

| 기록 | 위치 | 남는 조건 |
|---|---|---|
| 트레이 아이콘 기록 | `HKCU\Control Panel\NotifyIconSettings\<번호>` (exe 경로 포함) | Windows 11 탐색기가 트레이 아이콘을 띄운 프로그램마다 기록한다. 포터블 KoEnVue(`D:\_portable\KoEnVue\KoEnVue.exe`)의 기록을 2026-12-11에 확인했다 |
| 실행 기록 | `C:\Windows\Prefetch`, BAM(`HKLM\SYSTEM\CurrentControlSet\Services\bam`), Amcache | Windows가 실행한 프로그램마다 기록한다. 이 노트북에서 Prefetch가 켜져 있고(`EnablePrefetcher=3`) BAM 키가 있음을 확인했다. 내용은 관리자 권한이 있어야 볼 수 있다 |
| 탐색기 실행 기록 | `HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\UserAssist`, 최근 항목, 점프 목록 | 탐색기에서 더블클릭해 실행했을 때 |

- 그래픽 드라이버의 셰이더 캐시(`%LOCALAPPDATA%\D3DSCache`, `%LOCALAPPDATA%\AMD\DxCache` 등)는 **예외가 아니다**. Tessella가 그래픽 카드로 그려서 생기는 흔적이므로 Tessella 책임이다. 이 노트북에는 GPU를 쓴 앱마다 `D3DSCache` 아래 폴더가 생겨 있다(2026-12-11 기준 9개). 2026-12-11 실험에서 Direct2D로 사각형·타원을 그렸을 때는 이런 캐시가 생기지 않았다(11절, `spikes/README.md`)
- "흔적 제거" 메뉴는 이 예외 목록을 지우지 않는다. Windows가 관리하는 기록이고, Tessella가 떠 있는 동안에는 다시 만들어지기 때문이다

## 3. 전역 감시 구조 (DLL 인젝션 없음)

훅 DLL을 다른 프로세스에 주입하는 in-context 훅(`WH_CALLWNDPROC`, `WH_GETMESSAGE` 등)은 쓰지 않는다. 32/64비트 훅 DLL을 따로 둘 필요가 없어서 단일 exe를 유지할 수 있다.

**WinEvent 훅** (`SetWinEventHook`, `WINEVENT_OUTOFCONTEXT`)

- `EVENT_SYSTEM_MOVESIZESTART` / `EVENT_SYSTEM_MOVESIZEEND`: 드래그 시작·끝 → 도킹, 존 표시
- `EVENT_OBJECT_LOCATIONCHANGE`: 이동 중 위치 추적 (Magnet, Glue)
- `EVENT_SYSTEM_FOREGROUND`: 활성 창 변경
- `EVENT_OBJECT_CREATE` / `EVENT_OBJECT_SHOW` / `EVENT_OBJECT_DESTROY`: 새 창 배치(MEM-01), 창 목록 관리

**저수준 입력 훅**

- `WH_KEYBOARD_LL`: 전역 단축키. Win+방향키처럼 셸이 먼저 잡는 조합은 `RegisterHotKey`로 잡히지 않는 경우가 많으므로 여기서 가로챈다
- `WH_MOUSE_LL`: 드래그 중 수정자·버튼 상태, 프레임 클릭 단축키(MOU-01), Grab And Move(MOU-11)

**프레임 클릭 영역 판정**

- LL 마우스 훅에서 커서 아래 창에 `SendMessageTimeout(WM_NCHITTEST)`를 보내 영역(제목 표시줄, 버튼, 변, 코너)을 알아낸다
- 응답 없는 창 때문에 멈추지 않도록 반드시 타임아웃을 둔다

**콜백 시간 제한**

- LL 훅 콜백이 오래 걸리면 Windows가 훅을 건너뛰거나 해제할 수 있다
- 콜백에서는 이벤트를 큐에 넣고 바로 반환하고, 처리는 별도 스레드에서 한다

## 4. 권한 (UIPI)

- 일반 권한으로 실행하면 관리자 권한 창(작업 관리자, 관리자 터미널 등)은 이동·크기 조절·입력 가로채기 대상이 되지 않는다
- `uiAccess=true` 매니페스트는 Authenticode 코드 서명과 보호 폴더(Program Files, Windows\System32 등) 설치가 필요하므로 포터블과 양립할 수 없다. 쓰지 않는다
- 대응
  - 제어할 수 없는 창을 감지해 건너뛰고, 트레이 메뉴나 오버레이로 알린다
  - "관리자로 다시 시작" 메뉴를 둔다
  - 관리자 권한 자동 시작은 2절의 opt-in 규칙을 따른다

## 5. 비정상 종료 대비 (저널)

다른 프로세스의 창 상태를 바꾸는 기능은 모두 저널을 거친다.

- 대상: 투명도(`WS_EX_LAYERED` + alpha), topmost, 부모 변경(CROP-02), 창 스타일·DWM 속성 변경(CFG-03 등), 트레이로 숨긴 창
- 순서: (1) 원래 상태를 `state\journal.json`에 기록 → (2) 변경 적용 → (3) 해제하면 원복하고 기록 삭제
- 정상 종료할 때 저널의 모든 항목을 원복한다
- 시작할 때 저널에 남은 항목이 있으면 비정상 종료로 보고, 아직 살아 있는 창부터 원복한다
- 가장 위험한 기능은 Reparent(CROP-02)다. 앱이 죽으면 원본 창이 남의 창 안에 갇힌다. 저널 원복이 검증되기 전에는 구현하지 않는다
- 참고: AquaSnap도 "창이 투명한 채로 남는" 문제를 FAQ로 따로 다룬다

## 6. 좌표와 DPI

- 매니페스트에 Per-Monitor V2 DPI 인식을 선언한다
- 창의 실제 보이는 영역은 `DwmGetWindowAttribute(DWMWA_EXTENDED_FRAME_BOUNDS)`로 구한다. `GetWindowRect`와의 차이(Windows 10/11의 보이지 않는 리사이즈 테두리)를 보정하지 않으면 존 사이에 틈이 생긴다
- `SetWindowPos`에 넘기는 좌표는 위 차이만큼 바깥으로 넓혀 계산한다
- 모니터 작업 영역은 `GetMonitorInfo`의 `rcWork`(작업 표시줄 제외)를 기준으로 한다
- DPI가 섞인 환경에서 DPI를 인식하지 않는 앱은 몇 px 어긋날 수 있다. 알려진 한계로 두고, 필요하면 앱별 보정값 설정을 검토한다

## 7. 모니터 구성 변경

- `WM_DISPLAYCHANGE`, `WM_DPICHANGED`, 작업 영역 변경(`WM_SETTINGCHANGE` + `SPI_SETWORKAREA`)을 받으면 레이아웃을 다시 계산한다
- 모니터는 연결 순서가 아니라 고유 식별자(장치 경로 등)로 구분해서 레이아웃과 매칭한다

## 8. 이동식 드라이브

- 드라이브 문자가 바뀌어도 동작해야 한다
- 워크스페이스의 앱 경로에는 환경 변수와 exe 기준 상대 경로를 허용한다
- 바탕화면 바로가기는 절대 경로라 깨지기 쉽다. `--workspace "이름"` CLI를 기본 수단으로 안내한다 (WS-05)

## 9. 가상 데스크톱

- 공개 API인 `IVirtualDesktopManager`로는 창이 현재 데스크톱에 있는지 확인하고, 창의 데스크톱 ID를 얻고, 창을 다른 데스크톱으로 옮기는 정도만 할 수 있다
- 데스크톱별 레이아웃처럼 더 깊은 기능은 Windows 빌드마다 바뀌는 비공개 인터페이스가 필요하다. 후순위(P6)로 두고, 실패해도 앱 전체가 죽지 않게 격리한다

## 10. 기타

- 단일 인스턴스: named mutex. 두 번째 실행은 첫 번째 인스턴스에 인자(예: `--workspace`)를 넘기고 종료한다
- 로그: `logs\`에 날짜별 파일, 보존 개수를 제한한다

## 11. 기술 스택

2026-12-11 사용자 인터뷰로 확정했다. 참고로 AquaSnap은 C++ 네이티브 앱이다.

| 항목 | 결정 | 이유 |
|---|---|---|
| 언어·런타임 | C# / .NET 10, NativeAOT 단일 exe | .NET 런타임 설치 없이 exe 하나로 돈다 |
| 대상 | Windows 11, `win-x64`만 | 개발 노트북(Windows 11, x64)에서 확인할 수 있는 범위와 지원 범위를 맞춘다. Windows 10은 2025년 10월에 지원이 끝났다. ARM에서는 x64 에뮬레이션으로 돌고, 코드는 CPU에 기대지 않게 써서 나중에 ARM64 빌드만 추가할 수 있게 한다 |
| Win32 API 선언 | CsWin32 (Microsoft 공식 소스 생성기) | Tessella는 창·훅·DWM·가상 데스크톱·Direct2D까지 다뤄 선언할 API가 많고 COM 방식 API가 섞인다. 손으로 쓰면 COM 함수 표 순서 실수가 실행 중 충돌로 이어진다. 빌드할 때만 쓰고 exe에는 아무것도 더하지 않는다 |
| 외부 NuGet | exe에 들어가는 패키지 0개. 빌드 전용 도구(CsWin32)와 테스트 도구(xUnit)만 허용. 패키지 원본은 저장소의 `NuGet.config`로 nuget.org 하나만 쓴다 | 남의 코드가 exe에 섞이지 않아 흔적·보안·크기를 통제하기 쉽다. 설정 JSON(System.Text.Json 소스 생성)과 로그는 .NET 기본 기능으로 한다 |
| 설정 창 | Win32 표준 컨트롤 | 버튼·체크박스·목록을 직접 그리지 않아도 되고 키보드·접근성이 기본으로 따라온다 |
| 존 오버레이·레이아웃 에디터 | Direct2D, 그래픽 카드 사용 (기본 렌더 타깃) | 화면 품질(반투명·가장자리·애니메이션)이 가장 좋다. 2026-12-11 흔적 실험에서 그래픽 카드·소프트웨어 모드 모두 그래픽 캐시·레지스트리·AppData 흔적이 0건이었다(아래) |
| 화면 언어 | 한국어·영어 (자동/한국어/영어 선택) | 화면 문구는 처음부터 한 곳(문구 표)에 모은다. 로그와 설정 파일 키는 영어 |
| 폴더 | `src/Tessella/`(앱 — `Core/` Windows 기반, `App/` Tessella 기능, App→Core 한 방향), `tests/Tessella.Tests/`(xUnit v2), `spikes/`(결정용 실험, 솔루션 밖), 솔루션 `Tessella.slnx` | 앱 빌드에 테스트·실험 코드가 섞이지 않는다. 저널·훅 같은 기반이 기능 코드에 섞이지 않는다 |
| 버전 | 네 자리(`0.1.0.0`) — csproj·git 태그·변경 기록·릴리즈 제목 모두 같은 형식 | KoEnVue와 같은 규칙. Windows 파일 버전 표시와 그대로 맞는다 |
| 라이선스 | GPL-3.0-or-later (`LICENSE`) | 고쳐서 배포하는 사람도 소스를 같은 조건으로 공개해야 한다. 소스 파일 첫 줄에 `// SPDX-License-Identifier: GPL-3.0-or-later`를 둔다 |

- 빌드와 테스트는 Windows에서만 한다. NativeAOT는 다른 OS용 크로스 컴파일을 지원하지 않는다
- **CsWin32 AOT 설정**: 공식 문서가 권장하는 `<CsWin32RunAsBuildTask>true</CsWin32RunAsBuildTask>`와 `<DisableRuntimeMarshalling>true</DisableRuntimeMarshalling>`를 쓴다. 이때 `LibraryImport`와 `GeneratedComInterface` 기반 코드가 생성된다. 2026-12-11 `spikes/InteropCheck`로 publish한 exe에서 일반 함수와 COM(`IVirtualDesktopManager`)이 모두 동작함을 확인했다. Direct2D·DXGI COM도 `spikes/D2DTrace`에서 동작했다
- **Windows 버전 경고(CA1416)는 끈다**: CsWin32는 API마다 최소 Windows 버전을 표시하는데 `net10.0-windows`의 기본 최소 OS가 Windows 7이라 경고가 쏟아진다. 최소 OS만 올리면 `NETSDK1135` 빌드 오류이고, 대상 프레임워크에 Windows 버전을 적으면 Windows 런타임 연동 코드가 exe에 들어가 커진다(`spikes/InteropCheck` 실험에서 1.8MB→3.5MB). Windows 11(10.0.22000)보다 새 API를 쓰는지는 reviewer가 생성 코드로 확인한다(2026-12-11 결정)
- **Direct2D 흔적 실험** (2026-12-11): `spikes/D2DTrace`로 대조군(Direct2D 안 씀)·그래픽 카드 2회·소프트웨어 1회를 돌려 실행 전후의 그래픽 캐시 폴더·HKCU 그래픽 키·AppData 전체를 비교했다. Tessella 쪽 흔적은 모두 0건이었다(같은 시간 다른 프로그램의 쓰기는 매번 수십~수백 건 잡혀 측정이 동작함을 확인). 기본 어댑터는 NVIDIA RTX 4060이었다. **글자(DirectWrite)·효과·비트맵과 AMD·Intel이 기본인 장비는 아직 확인하지 않았다** — 그런 그리기를 넣을 때 같은 스크립트로 다시 재고, 흔적이 나오면 사용자에게 다시 확인한다. 자세한 결과는 `spikes/README.md`

## 12. 검증 체크리스트

### 흔적 검사 방법 (2026-12-12 결정)

개발 PC의 실제 데스크톱에서 한다. Windows Sandbox는 쓰지 않는다 — 이 PC는 C:를 .vhd 파일에서 바로 부팅하는데, Sandbox 기능을 켜자 무한 재부팅이 났다(2026-12-11). 아래 두 가지를 함께 쓴다.

| 방법 | 잡는 것 | 측정이 동작한다는 증거 |
|---|---|---|
| 실행 전후 비교 | HKCU 전체, `HKLM\SOFTWARE`, AppData(Roaming·Local·LocalLow), ProgramData, 예약 작업, 시작 프로그램 폴더, 그래픽 캐시 폴더에서 새로 생기거나 바뀐 것. 다른 프로세스가 Tessella 때문에 쓴 것(탐색기의 트레이 아이콘 기록, 작업 스케줄러 서비스가 쓴 예약 작업 등)까지 잡는다 | 같은 시간에 다른 프로그램이 쓴 기록(잡음)이 함께 잡힌다. Tessella를 띄우지 않고 같은 길이로 잰 대조군과 비교한다 |
| 프로세스별 기록 | Windows 내장 이벤트 기록(ETW, `wpr`·`logman`)으로 Tessella.exe가 직접 쓴 레지스트리·파일을 모두 남긴다. 다운로드는 필요 없고 관리자 권한 터미널이 필요하다 | exe 옆 `config\`·`logs\`·`state\` 쓰기가 기록에 보여야 한다. 그 밖에 쓴 것은 2절 예외 목록에 없으면 결함이다 |

- 두 방법이 서로의 빈틈을 메운다. 전후 비교만 쓰면 다른 프로그램이 늘 쓰는 곳(AppData 아래 탐색기·브라우저 폴더 등)에 Tessella가 쓴 것이 잡음에 섞인다. 프로세스별 기록만 쓰면 다른 프로세스가 대신 쓴 것을 놓친다
- 잡음 크기(2026-12-12 측정): HKCU 16,461키를 45초 간격으로 두 번 비교했을 때 바뀐 키는 3개였다(Windows 검색·콘텐츠 배달·앱 모델). AppData는 2026-12-11 D2DTrace 실험에서 회마다 49~507건이었다
- 프로세스별 기록은 아직 이 PC에서 실제로 돌려 보지 않았다. 처음 쓸 때(P1) 위 증거로 동작부터 확인하고, 동작하지 않으면 사용자에게 다시 묻는다
- 검사 스크립트는 P1에서 만든다. `spikes/D2DTrace/Measure-Trace.ps1`의 전후 비교를 앱 전체 범위로 넓힌다
- **시점**: 각 단계(P1~P6) 완료 때, 그리고 흔적 위험 기능을 넣을 때 한다. 흔적 위험 기능은 시스템을 바꾸는 opt-in(2절 표 — 자동 시작, 관리자 자동 시작, Windows 기본 스냅 끄기), 새 그리기 방식(11절 — DirectWrite·효과·비트맵), 파일 열기·저장 대화 상자(Windows가 최근 경로를 레지스트리에 적을 수 있다)처럼 Windows가 Tessella 대신 무언가를 쓸 수 있는 기능이다
- 사람이 Tessella를 실제로 띄워 써 봐야 하므로 자동 검증(verifier)에는 넣지 않는다. 이 PC에서는 검사 뒤 남은 흔적을 VHD 교체로 지울 수 있다

### 체크리스트

- [ ] 위 방법으로 실행했다가 종료한 뒤, 레지스트리·AppData·예약 작업·드라이버 캐시에 Tessella 때문에 생긴 흔적이 없다 (2절의 Windows 자동 기록 예외만 허용)
- [ ] 투명도·항상 위·트레이 숨김·Reparent를 적용한 상태에서 작업 관리자로 강제 종료 → 다시 실행하면 모두 원복된다
- [ ] 혼합 DPI 멀티 모니터에서 존 사이에 틈이나 겹침이 없다
- [ ] 관리자 권한 창: 일반 권한일 때는 건너뛰고 알리며, 관리자로 다시 시작하면 제어된다
- [ ] 모니터를 분리했다가 다시 연결하거나 해상도를 바꾼 뒤, 창이 원래 존으로 돌아온다
- [ ] exe 폴더가 읽기 전용일 때 경고 후 읽기 전용으로 동작한다
- [ ] "흔적 제거" 실행 후 opt-in 항목이 모두 원래대로 돌아간다
