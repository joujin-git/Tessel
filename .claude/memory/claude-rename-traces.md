---
name: claude-rename-traces
description: 프로젝트 폴더 이름을 바꿀 때 Claude 쪽 옛 경로가 남는 곳은 두 군데 — ~/.claude.json(신뢰) 과 데스크톱 앱의 ccd-session-presets.json(「환경」)
metadata:
  node_type: memory
  type: reference
  originSessionId: 562fc3dc-3341-4c2a-9a03-022b460710cc
  modified: 2026-12-11T13:18:38.196Z
---

프로젝트 폴더 이름(예: `E:\dev\Tessel` → `Tessella`)을 바꾸면 Claude 쪽에서 옛 경로를 가진 곳이 서로 다른 파일 두 개다.

- `~/.claude.json` — Claude Code(CLI) 쪽. 프로젝트 키와 `grantLeadsTo`(폴더 신뢰).
- `%APPDATA%\Claude\ccd-session-presets.json` — 데스크톱 앱 Code 탭의 「환경」(preset: 이름·cwd·모델·effort·worktree). 구조는 `byAccount.<계정 id>.presets[]`, 앱이 `JSON.stringify(x, null, '\t')` 로 쓴다(LF, BOM·끝 줄바꿈 없음). 2판 `1.bat` 은 이 파일을 건드리지 않아서, 2026-12-11 실행 뒤에도 「Tessel」 환경이 남았다. 사용자는 21:58 에 「Tessella」 환경을 직접 만들었다(opus·xhigh·fast 끔·worktree 끔).
- 2026-12-11 22:13 `D:\1.bat` 3판이 두 파일 모두 고친다: [3/3] 에서 cwd 가 `E:\dev\Tessel` 인 환경을 지우고 위 설정의 Tessella 환경을 맨 앞에 만든다. 이미 있으면 옛 것만 지운다. 가짜 폴더 시험 81개를 통과했다. 실제 VHD 에서 끝까지 실행한 적은 아직 없다.
- 이 MSIX 앱은 `%APPDATA%\Claude` 를 가상화하지 않는다(`LocalCache\Roaming\Claude` 없음). 그래서 밖에서 실행한 bat 이 고친 파일을 앱이 그대로 읽는다. 로그인 자동 실행(StartupTask)은 꺼져 있다.
- Local Storage·IndexedDB(leveldb)에도 옛 경로와 옛 환경 id 가 남아 있다. 앱 전용 데이터베이스라 고치지 않았다.

**Why:** 앞 세션은 「P_a 에서 바꿀 곳은 정확히 2곳」이라고 결론 냈지만 `~/.claude.json` 만 살폈다. 데스크톱 앱 파일은 범위에 없었다.

**How to apply:** 폴더 이름 변경·VHD 교체 뒤 흔적을 점검할 때는 두 파일 모두 `Tessel` 처럼 옛 이름으로 grep 한다. 데스크톱 앱 파일은 앱이 실행 중이면 앱이 메모리의 사본으로 다시 덮어쓸 수 있으므로, 앱 화면에서 고치거나 앱을 완전히 끈 상태에서만 고친다. [[c-drive-resets]]
