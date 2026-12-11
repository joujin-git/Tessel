# Tessella 개발 단계

기능 ID는 `docs/features.md`, 설계 원칙은 `docs/portable-design.md`를 따른다.

## 단계별 범위

| 단계 | 범위 | 기능 ID |
|---|---|---|
| P1 엔진 | ~~프로젝트 뼈대(CsWin32 AOT 확인), 그리기 방식 흔적 실험~~(2026-12-11 완료), 창 열거·필터, 훅 기반 구조, DPI·프레임 보정, JSON 설정과 핫 리로드, 트레이, 상태 저널, 단축키 충돌 감지 | CFG-01, CFG-02, CFG-05, KEY-21 |
| P2 AquaSnap 핵심 | 엣지·코너 도킹과 미리보기, 자석 흡착, 8방향 키보드 체계, 모니터 간 이동 | DOCK-01~03, VIS-01, MAG-01, KEY-01~06, MON-04 |
| P3 존 | 레이아웃 에디터(Grid 먼저, Canvas 다음), 모니터별 레이아웃, 존 단축키, 다중 존 | ZONE-01~05, EDIT-01~06, VIS-02, KEY-11~14, SW-02, MEM-04, MON-01~03, CFG-03, CFG-04 |
| P4 상호작용 | Glue/타일링, Stretch, Shake/Glass, Always On Top 테두리, Grab And Move, 프레임 마우스 단축키 | GLUE-01, STR-01, SHK-01, GLS-01, TOP-01~03, MOU-01, MOU-02, MOU-11, CFG-06 |
| P5 기억·복원 | 앱별 존 기억, 워크스페이스, 창 전환, CLI | MEM-01~03, WS-01~05, SW-01, SW-03 |
| P6 고난도 | Crop And Lock(Thumbnail 먼저, Reparent는 저널 검증 후), 가상 데스크톱 | CROP-01~03, 가상 데스크톱(portable-design 9절) |

## 시작 전에 정할 것

- ~~기술 스택 확정~~ — 2026-12-11 확정 (`docs/portable-design.md` 11절). 존 오버레이는 흔적 실험 뒤 Direct2D(그래픽 카드)로 정했다 (`spikes/README.md`)
- 입력 충돌 방침 확정 (`docs/features.md` 10절) — 늦어도 P2 시작 전

## 단계별 완료 기준

- **P1**: publish한 exe에서 CsWin32로 만든 선언(COM 포함)이 동작하고, 흔적 실험 결과로 그리기 방식을 확정했다. 트레이에 상주한다. 설정 JSON을 읽고 쓰며, 파일을 직접 고치면 즉시 반영된다. WinEvent·LL 훅으로 창 이동·크기 이벤트를 받는 것을 로그로 확인한다. 저널 기록과 강제 종료 후 원복 테스트를 통과한다. Windows Sandbox에서 흔적이 없다
- **P2**: 드래그와 키보드로 8방향 도킹이 된다. 혼합 DPI 멀티 모니터에서 도킹·흡착 결과에 틈이나 겹침이 없다
- **P3**: Grid·Canvas 레이아웃을 편집·저장하고 모니터별로 적용한다. Win+방향키가 모니터 모드(자유 도킹 / 존)에 따라 다르게 동작한다
- **P4**: 각 기능을 개별로 켜고 끌 수 있다. 강제 종료 후 투명도·topmost가 원복된다
- **P5**: 워크스페이스를 캡처했다가 다시 실행하면 존 할당까지 복원된다. CLI가 문서대로 동작한다
- **P6**: Thumbnail 모드가 안정된 뒤 Reparent를 넣는다. Reparent 상태에서 강제 종료해도 원본 창이 원래대로 돌아온다
