# Tessella 기능 명세

AquaSnap과 PowerToys의 창 관리 기능을 조사해 정리한 기능 목록이다. 조사 기준일은 2026-12-10이다.

- 출처 표기: **[AS]** AquaSnap, **[PT]** PowerToys
- 각 항목 끝의 `P1`~`P6`은 개발 단계다 (`docs/roadmap.md`)
- 포터블 요구사항과 구현 원칙은 `docs/portable-design.md`를 따른다
- AquaSnap 기능 중 Professional 에디션 전용인 것은 "(AS Pro)"로 표시했다

---

## 1. 드래그로 창 배치

### 1.1 엣지·코너 도킹 [AS]

- **DOCK-01 도킹 모드** `P2`
  끔 / Windows 7 Aero Snap 방식(좌우 반분할, 상단 최대화) / 4변 반분할 / 4변 반분할 + 4코너 쿼터 / 사용자 정의(변·코너마다 동작 지정)
- **DOCK-02 스마트 도킹** `P2` (AS Pro)
  이미 도킹된 창들의 크기를 반영해 새 창 위치를 정하고 겹침을 줄인다
- **DOCK-03 창 유형별 설정** `P2`
  일반 창과 MDI 자식 창의 도킹 설정을 따로 둔다

### 1.2 존(Zone) 스냅 [PT FancyZones]

- **ZONE-01 존 표시 방식** `P3`
  Shift를 누른 채 드래그 / 보조 마우스 버튼으로 토글 / 둘 다 끄면 드래그 시작과 동시에 표시
- **ZONE-02 다중 존** `P3`
  두 존의 경계 근처에 놓으면 두 존을 합친 영역에 붙는다. 드래그 중 Ctrl로 존을 추가 선택한다. 가운데 마우스 버튼으로 다중 존 선택을 토글한다
- **ZONE-03 드래그 중 레이아웃 전환** `P3`
  드래그 중 마우스 휠로 커서가 있는 모니터의 레이아웃을 순환한다 (기본 꺼짐)
- **ZONE-04 모든 모니터에 존 표시** `P3`
  기본은 포커스된 모니터만 표시. 켜면 성능에 영향이 있을 수 있다
- **ZONE-05 드래그 중 창 반투명** `P3`
  존이 활성화된 동안 드래그 중인 창을 반투명하게 해서 레이아웃이 잘 보이게 한다

### 1.3 레이아웃 에디터 [PT FancyZones]

- **EDIT-01 Grid 레이아웃** `P3`
  화면 비율 기준. 존 분할, 병합, 구분선 이동
- **EDIT-02 Canvas 레이아웃** `P3`
  자유 배치, 존 겹침 허용. Grid를 먼저 구현한다
- **EDIT-03 키보드 편집** `P3`
  마우스 없이 키보드만으로도 편집 가능
- **EDIT-04 간격 설정** `P3`
  존 사이 간격, 인접 존이 합쳐져 강조되는 거리
- **EDIT-05 기본 레이아웃** `P3`
  가로 모니터용과 세로 모니터용 기본 레이아웃을 따로 지정. 모니터가 추가되거나 구성이 바뀌면 적용
- **EDIT-06 레이아웃 파일** `P3`
  사용자 레이아웃을 JSON 파일로 저장하고 다른 기기와 공유

### 1.4 시각 피드백

- **VIS-01 도킹 피드백** [AS] `P2`
  놓일 자리 미리보기 사각형(색, 불투명도), 화면 가장자리 스냅 인디케이터 아이콘, 인디케이터 스킨
- **VIS-02 존 피드백** [PT] `P3`
  존 색상(활성/비활성/테두리/번호), 불투명도, 존 번호 표시, 레이아웃 전환 시 레이아웃 이름 표시

---

## 2. 창끼리의 상호작용 [AS]

- **MAG-01 AquaMagnet (자석 흡착)** `P2`
  화면 가장자리, 다른 창의 바깥 모서리에 붙는다. 다른 창의 안쪽 모서리와 인접 창 꼭짓점 흡착은 AS Pro 기능. 흡착 거리 기본 10px. 빠르게 움직일 때는 흡착이 풀리는 속도 임계값을 둔다
- **GLUE-01 AquaGlue (타일링)** `P4` (AS Pro)
  나란한 창 하나를 Ctrl을 누른 채 리사이즈하면 이웃 창도 같이 크기가 바뀐다. Ctrl을 누른 채 옮기면 붙어 있는 창 그룹 전체가 함께 이동한다
- **STR-01 AquaStretch** `P4`
  창 변을 더블클릭하면 그 방향으로 빈 공간까지 늘어난다. Shift를 더하면 세로 또는 가로 전체로 늘어난다
- **SHK-01 AquaShake** `P4`
  창을 흔들면 반투명 + 항상 위 (다시 흔들면 해제). 또는 Aero Shake처럼 나머지 창 최소화. 불투명도(기본 50%)와 흔들기 감지의 진폭·속도·지속시간을 조절한다
- **GLS-01 AquaGlass** `P4`
  이동 중인 창을 반투명하게 한다 (기본 불투명도 75%)

---

## 3. 키보드 단축키

### 3.1 방향 단축키 체계 [AS]

"수정자 조합 × 넘패드식 8방향" 체계다. 방향 키는 방향키 4개와 Home/End/PgUp/PgDn이며, 넘패드 대체 키도 지원한다.

- **KEY-01** Win + 방향 → 8방향 도킹 `P2`
- **KEY-02** Win+Alt + 방향 → 9방향 늘리기(Stretch) `P2`
- **KEY-03** Shift+Win + 방향 → 그 방향의 모니터로 이동 `P2`
- **KEY-04** Shift+Ctrl+Win(+Alt) + 방향 → 몇 px씩 이동·크기 조절 `P2`
- **KEY-05 창 명령** `P2`
  최대화, 모든 모니터에 걸쳐 최대화, 최소화(전부/나머지/트레이로), 닫기, 프로세스 강제 종료, 뒤로 보내기, 항상 위, 가운데 정렬
- **KEY-06 전원 명령** `P2`
  종료, 재시작, 로그아웃, 절전, 최대 절전 (기본 단축키 미지정)

### 3.2 존 관련 단축키 [PT FancyZones]

- **KEY-11 Win+방향키 오버라이드** `P3`
  "존 인덱스" 모드(좌우로 존 순환)와 "상대 위치" 모드(4방향으로 인접 존 이동) 중 선택. 순환 범위를 현재 모니터로 한정할지 전체 모니터로 할지 선택
- **KEY-12 레이아웃 단축키** `P3`
  Win+Ctrl+Alt+숫자로 번호를 지정한 레이아웃을 즉시 적용 (드래그 중에도 가능)
- **KEY-13 존 안 창 순환** `P3`
  Win+PgUp/PgDn으로 같은 존에 겹친 창을 순환
- **KEY-14 모니터 회전** `P3`
  Alt+X를 누른 채 ←/→로 창들을 옆 모니터로 회전 (누르는 동안 미리보기)

### 3.3 공통

- **KEY-21 단축키 충돌 감지** `P1`
  등록된 단축키끼리, 그리고 시스템 단축키와 겹치는지 검사해 알려준다 (PowerToys 0.94에서 추가된 기능). 두 제품을 합치면 단축키가 많아서 사실상 필수다

---

## 4. 마우스 조작

### 4.1 창 프레임 클릭 단축키 [AS]

- **MOU-01 영역별 동작 지정** `P4`
  창 프레임의 15개 클릭 영역(최소화·최대화·닫기 버튼, 제목 표시줄, 4변, 4코너 등) × 최대 5개 마우스 버튼 × 수정자 키 조합마다 동작을 지정한다
- **MOU-02 기본 매핑** `P4`
  - 최대화 버튼 우클릭 → 모든 모니터에 걸쳐 최대화
  - 최소화 버튼 우클릭 → 트레이로 최소화
  - 닫기 버튼 우클릭 → 프로세스 강제 종료
  - 제목 표시줄 가운데 클릭 → 뒤로 보내기
  - 마우스 뒤로 가기 버튼 → 항상 위
  - 변·코너 우클릭 → 그 방향으로 도킹

### 4.2 Grab And Move [PT]

- **MOU-11** `P4`
  Alt(또는 Win) + 좌클릭 드래그로 창 아무 곳이나 잡아 이동, Alt(또는 Win) + 우클릭 드래그로 커서 위치 기준 리사이즈

---

## 5. 창 상태 유틸리티

### 5.1 Always On Top [PT]

AquaShake(SHK-01)의 항상 위와 같은 내부 상태로 통합한다.

- **TOP-01 토글** `P4`
  Win+Ctrl+T
- **TOP-02 테두리** `P4`
  Windows 강조색 또는 사용자 색, 불투명도, 두께, 둥근 모서리
- **TOP-03 부가 옵션** `P4`
  고정할 때 소리, 게임 모드일 때 비활성, 제목 표시줄 우클릭 메뉴에 항목 추가, 제외 앱
- 한계: Citrix, RDP, VMware처럼 원래 topmost인 창보다 위에 있는 것은 보장하지 못한다
- 구현 메모: 다른 프로세스 창의 시스템 메뉴에 항목을 넣고 선택을 감지하는 부분은 난도가 높다. TOP-03 중 마지막에 한다

### 5.2 Crop And Lock [PT]

- **CROP-01 Thumbnail 모드** `P6`
  선택 영역을 실시간으로 비추기만 하고 조작은 안 된다. 구현 후보: DWM 썸네일 API(`DwmRegisterThumbnail`, 원본 영역 지정)
- **CROP-02 Reparent 모드** `P6`
  원본 창을 잘라낸 창 안에 넣어 직접 조작한다. 호환성 문제가 많다
- **CROP-03 단축키와 복원** `P6`
  기본 단축키 Win+Ctrl+Shift+T(Thumbnail) / Win+Ctrl+Shift+R(Reparent). 잘라낸 창을 닫으면 원본이 복원된다
- 주의: Reparent는 앱이 비정상 종료되면 원본 창이 남의 창 안에 갇힌다. 저널 기반 원복(`docs/portable-design.md` 5절)이 검증된 뒤에 구현한다. Thumbnail을 먼저 한다

---

## 6. 창 전환

- **SW-01 Window Hopper** [PT] `P5`
  지금 쓰는 앱의 창들끼리만 Alt+`로 순환한다 (Alt+Tab의 앱 한정판)
- **SW-02 존 안 창 순환** `P3`
  KEY-13과 같다
- **SW-03 창 제목 검색 전환** (선택) `P5`
  열린 창을 제목으로 검색해 전환한다 (PowerToys Run의 Window Walker 계열)

---

## 7. 레이아웃 기억·복원

### 7.1 앱별 위치 기억 [PT FancyZones]

- **MEM-01** `P5` 새 창을 그 앱이 마지막으로 쓴 존에 배치
- **MEM-02** `P5` 해상도가 바뀐 뒤 원래 존으로 복귀
- **MEM-03** `P5` 레이아웃이 바뀌어도 같은 존 번호 유지
- **MEM-04** `P3` 스냅을 풀면 원래 크기로 복원

### 7.2 Workspaces [PT]

- **WS-01 캡처** `P5`
  현재 데스크톱의 앱과 창 배치를 캡처
- **WS-02 편집** `P5`
  이름, 창 크기 조정, 앱별 CLI 인자, 앱 제거, 앱별 관리자 권한 실행
- **WS-03 실행** `P5`
  상태 창(성공/진행/실패, 취소 가능), "이미 실행 중인 창은 옮기기만" 옵션, 단일 인스턴스 앱은 재배치만
- **WS-04 CLI** `P5`
  목록 조회·실행, JSON 출력, 타임아웃, 종료 코드
- **WS-05 실행 수단** `P5`
  PowerToys는 바탕화면 바로가기를 만든다. Tessella는 드라이브 문자가 바뀌어도 동작하도록 `--workspace "이름"` CLI를 기본 수단으로 하고, 바로가기는 경고와 함께 선택 사항으로 둔다. 앱 경로에는 환경 변수와 exe 기준 상대 경로를 허용한다
- **차별화 목표** (PowerToys Workspaces의 한계 보완)
  - 스냅·존 할당 상태까지 복원한다 (PowerToys는 복원하지 않음)
  - 관리자 권한으로 실행된 앱도 재배치한다 (PowerToys는 재배치하지 않음. Tessella가 관리자로 실행 중일 때 가능)
  - 실행 후 창이 눈에 보이게 이동하는 현상을 줄인다

---

## 8. 멀티모니터

- **MON-01 모니터별 레이아웃** `P3`
- **MON-02 Span** `P3`
  모든 모니터를 하나의 큰 화면으로 취급한다. 모든 모니터의 DPI 배율이 같아야 한다
- **MON-03 구성 변경 대응** `P3`
  모니터 추가·방향 변경 시 기본 레이아웃 적용과 레이아웃 재계산
- **MON-04 모니터 간 이동** `P2`
  KEY-03(모니터 이동), KEY-05(모든 모니터에 걸쳐 최대화). 회전은 KEY-14
- 알려진 이슈: DPI가 섞인 환경에서 DPI를 인식하지 않는 앱은 화면 가장자리에서 몇 px 어긋날 수 있다

---

## 9. 공통 설정

- **CFG-01 제외 앱 목록** `P1`
  이름 부분 일치, `.exe`까지 쓰면 정확히 일치
- **CFG-02 창 종류 필터** `P1`
  팝업 창·자식 창 스냅 허용 여부, MDI 자식 창 처리
- **CFG-03 둥근 모서리 끄기** `P3`
  Windows 11에서 스냅된 창의 둥근 모서리를 끈다 (창 스타일 변경이므로 저널 대상)
- **CFG-04 CLI** `P3`
  모니터·레이아웃 조회, 모니터를 지정해 레이아웃 적용, 레이아웃 단축키 지정
- **CFG-05 앱 기본 기능** `P1`
  트레이 아이콘, 화면 언어(자동/한국어/영어), 시작 시 실행(opt-in, `docs/portable-design.md` 2절 규칙), 업데이트 확인, 기본값 복원
- **CFG-06 게임 모드 중 일시 정지** (제안) `P4`
  전체 화면 앱이나 게임 실행 중에는 훅 동작을 멈춘다

---

## 10. 입력 충돌 정리

두 제품을 합치면 같은 입력이 서로 다른 동작을 가리킨다. P2를 시작하기 전에 아래 방침을 확정한다.

| 입력 | AquaSnap | PowerToys | Tessella 방침 |
|---|---|---|---|
| Win+방향키 | 8방향 도킹 | 존 이동(오버라이드 시) | 모니터별로 "자유 도킹 / 존" 모드를 고르고, 모드에 따라 동작 분기 |
| Win+PgUp/PgDn | 우상단·우하단 도킹 | 존 안 창 순환 | 존 순환을 다른 키로 옮기거나 모드에 따라 분기 |
| 드래그 중 Ctrl | 붙은 창 그룹 함께 이동 | 다중 존 선택 | 존이 표시된 동안은 다중 존, 아니면 Glue |
| 항상 위 | Ctrl+Win+Enter, 흔들기 | Win+Ctrl+T | 내부 상태는 하나로, 단축키는 둘 다 허용 |
| Alt+드래그 | — | Grab And Move | Alt+드래그를 직접 쓰는 앱(그래픽 툴 등)을 위한 제외 목록 |

---

## 11. 참고 자료

AquaSnap

- 제품 페이지: https://www.nurgo-software.com/products/aquasnap
- 도움말 — 도킹: https://help.nurgo-software.com/article/94-aquasnap-configuration-aquasnap
- 도움말 — AquaMagnet: https://help.nurgo-software.com/article/96-aquasnap-configuration-aquamagnet
- 도움말 — AquaGlue: https://help.nurgo-software.com/article/97-aquasnap-configuration-aquaglue
- 도움말 — AquaShake: https://help.nurgo-software.com/article/98-aquasnap-configuration-aquashake
- 도움말 — AquaGlass: https://help.nurgo-software.com/article/99-aquasnap-configuration-aquaglass
- 도움말 — Appearance: https://help.nurgo-software.com/article/100-aquasnap-configuration-appearance
- 도움말 — Hotkeys: https://help.nurgo-software.com/article/101-aquasnap-configuration-hotkeys
- 도움말 — Mouse: https://help.nurgo-software.com/article/102-aquasnap-configuration-mouse

PowerToys

- FancyZones: https://learn.microsoft.com/en-us/windows/powertoys/fancyzones
- Always On Top: https://learn.microsoft.com/en-us/windows/powertoys/always-on-top
- Workspaces: https://learn.microsoft.com/en-us/windows/powertoys/workspaces
- Crop And Lock: https://learn.microsoft.com/en-us/windows/powertoys/crop-and-lock
- 0.99 릴리스 (Grab And Move): https://devblogs.microsoft.com/commandline/powertoys-0-99-is-here-new-monitor-controls-easier-window-management-and-dock-upgrades/
- 릴리스 노트 전체 (0.94 단축키 충돌 감지, 0.101 Window Hopper 등): https://github.com/microsoft/PowerToys/releases
