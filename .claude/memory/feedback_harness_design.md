---
name: feedback-harness-design
description: Tessella 의 Claude Code 하네스 설계 결정. KoEnVue 하네스(사용자가 인터뷰·재구성으로 확정한 것)를 가져와 맞춤. 변경 시 docs/harness.md 와 함께 갱신.
metadata:
  node_type: memory
  type: feedback
---

Tessella 하네스는 2026-12-11 사용자 요청("koenvue 프로젝트 참고해서 이 프로젝트 하네스 구성해줘")으로 KoEnVue 하네스를 가져와 Tessella 에 맞춘 것이다. KoEnVue 에서 사용자가 확정한 결정을 그대로 이어받는다.

## 핵심 결정 (KoEnVue 에서 이어받음)

- **모델**: `opus` alias + `fastMode: false`(품질 우선 — 키를 지우지 말고 false 로 명시). **`effortLevel: "xhigh"`**(사용자 결정 "항상 xhigh" — high 이하로 낮추자는 제안 금지)
- **Thinking**: `alwaysThinkingEnabled: true`, 세션 effort 에 맞춘 적응형. 매 턴 주입 hook 없음
- **단일 세션 + 서브에이전트**: Agent Team 안 씀(토큰 3–5배, resume 미지원). 큰 작업(리뷰·감사·릴리즈·설계비교·버그헌트)만 워크플로우 `/<name>` 수동 호출
- **서브에이전트 6명**: explorer(haiku)·verifier(sonnet)·planner·reviewer·docs-keeper·historian(inherit=opus)
- **hook**: SessionStart·PreCompact·Stop(턴당 1회)·SessionEnd·InstructionsLoaded + statusLine
- **권한**: `permissions.deny` 로 비가역 git 명령(push --force/-f, reset --hard, filter-branch)만 차단. `--force-with-lease` 는 허용
- **PR 없음**: main 직커밋 (1인 프로젝트)
- **세션 기록**: `docs/sessions/YYYY-MM-DD.md`, 메모리는 `.claude/memory/`(git 추적) — C: 드라이브가 보안 정책으로 수시로 복원되기 때문(`Sync-Memory` 가 C:↔E: 동기화)
- **attribution**: `includeCoAuthoredBy: false` — 커밋·PR 에 Co-Authored-By 줄을 넣지 않는다

## Tessella 에 맞춘 차이

- **권한 모드(`defaultMode`)는 settings.json 에 넣지 않았다.** KoEnVue 는 `bypassPermissions` 를 settings 에 두지만, Claude 는 자기 권한 모드를 낮추는 설정을 직접 쓰지 않는다. 사용자가 원하면 직접 추가한다(docs/harness.md §1)
- **규칙 이름**: KoEnVue 의 P1–P6 은 규칙이지만 Tessella 의 **P1~P4 는 개발 단계**(docs/roadmap.md). Tessella 규칙은 **포터블 절대 규칙 1~6**(CLAUDE.md). hook·에이전트 문구 모두 이 구분을 따른다
- **CLAUDE.md 줄 제한 60**(KoEnVue 30) — 포터블 규칙·구현 원칙을 CLAUDE.md 에 직접 두기 때문. 값은 `_common.ps1` 의 `$ClaudeMdLineLimit`
- **reviewer 점검표**는 아직 코드가 없어 reviewer.md 안에 grep 점검표로 둔다. invariant 가 늘면 `docs/conventions.md` 로 옮긴다
- **doc-sync 매핑**은 코드 폴더 구조가 정해지면 `Get-DocSyncReminders` 에 폴더별 규칙을 추가한다

**Why**: 사용자가 KoEnVue 에서 인터뷰·재구성을 거쳐 확정한 운영 방식을 Tessella 에서도 그대로 쓰길 원함.

**How to apply**: 위 결정을 다시 묻지 말 것. 일상적 하네스 수정(설정 정합·버그 수정·문서 정합)은 바로 진행. 이 결정과 충돌하는 변경(Agent Team, 자동 PR, effort 낮추기, fastMode 켜기)이나 비가역·권한 약화(permissions.deny 완화 등)는 먼저 확인.

## 관련 메모리

- [[user-role]]
- [[feedback-workflow-rules]]
- [[os-dependent-accept]]
