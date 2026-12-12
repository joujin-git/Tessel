---
name: claude-rename-traces
description: 프로젝트 폴더 이름을 바꿀 때 Claude 쪽 옛 경로가 남는 곳 — ~/.claude.json(신뢰, 밖에서 고치면 됨)과 데스크톱 앱 「환경」(ccd-session-presets.json 은 앱이 Local Storage 사본으로 되돌리므로 앱 화면에서만 고침)
metadata:
  node_type: memory
  type: reference
  originSessionId: 562fc3dc-3341-4c2a-9a03-022b460710cc
  modified: 2026-12-12T04:04:40.859Z
---

프로젝트 폴더 이름(예: `E:\dev\Tessel` → `Tessella`)을 바꾸면 Claude 쪽에서 옛 경로를 가진 곳이 서로 다른 파일 두 개다.

- `~/.claude.json` — Claude Code(CLI) 쪽. 프로젝트 키와 `grantLeadsTo`(폴더 신뢰).
- `%APPDATA%\Claude\ccd-session-presets.json` — 데스크톱 앱 Code 탭의 「환경」(preset: 이름·cwd·모델·effort·worktree). 구조는 `byAccount.<계정 id>.presets[]`, 앱이 `JSON.stringify(x, null, '\t')` 로 쓴다(LF, BOM·끝 줄바꿈 없음). 2판 `1.bat` 은 이 파일을 건드리지 않아서, 2026-12-11 실행 뒤에도 「Tessel」 환경이 남았다. 사용자는 21:58 에 「Tessella」 환경을 직접 만들었다(opus·xhigh·fast 끔·worktree 끔).
- 2026-12-11 22:13 `D:\1.bat` 3판은 [3/3] 에서 이 파일의 `E:\dev\Tessel` 환경을 지우고 Tessella 환경을 맨 앞에 만든다(가짜 폴더 시험 81개 통과).
- **2026-12-12 실제 VHD 에서 실행한 결과, 환경은 바뀌지 않았다.** 부팅 12:31:48 → 1.bat([1/3] 전역 git 은 12:32:50 에 써짐, [2/3] `~/.claude.json` 은 Tessella 로만 남음) → 12:33:34 쯤 앱 시작 → 파일에 Tessel 이 그대로 있고 1.bat 이 만들었어야 할 Tessella 는 없었다. 사용자가 12:35:48 에 앱에서 직접 만들었다. 1.bat 출력 화면은 못 봤다.
  - 같은 입력(지금 파일에서 사용자가 만든 Tessella 만 뺀 것)으로 [3/3] 을 가짜 APPDATA 에서 다시 돌리면 종료 0 — 정상으로 고친다.
  - 앱의 Local Storage(leveldb)에 `ccd-session-presets.<계정 id>` 키로 `{"state":{"presets":[…]}}` 형태의 환경 목록 전체 사본이 있다.
  - 그래서 앱이 시작할 때 이 사본으로 json 파일을 다시 써서 1.bat 의 변경을 되돌린 것으로 본다. 1.bat 직후·앱 시작 전 파일을 찍어 두지 않아 직접 관찰은 못 했다(추론).
- **2026-12-12 두 번째 VHD 교체에서 확정.** 부팅 12:52:42 → 1.bat 출력 화면에 [3/3] 「[완료] E:\dev\Tessel 환경을 지우고 Tessella 환경을 만들었습니다」·「모두 끝났습니다」(`~/.gitconfig` 12:59:24) → 17초 뒤 12:59:41 앱 시작 → 파일에 Tessel(id 024bab15) 이 다시 있고, 1.bat 이 만든 Tessella 는 없었다. 남은 Tessella(id ed0660b3)는 앱이 켜진 뒤 13:00:28 에 사용자가 앱 화면에서 직접 만든 것(사용자 확인).
  - Local Storage 키 이름은 정확히 `persisted.ccd-session-presets.<계정 id>` 이고 바로 옆에 `fileMirrored` 표시가 있다. 정본은 Local Storage, json 파일은 그 사본(mirror)이다.
- 이 MSIX 앱은 `%APPDATA%\Claude` 를 가상화하지 않는다(`LocalCache\Roaming\Claude` 없음). 로그인 자동 실행(StartupTask)은 꺼져 있다.
- IndexedDB 에도 옛 환경 id 가 남아 있다(세션 기록 쪽으로 보임). 앱 전용 데이터베이스라 고치지 않는다.

**Why:** 앞 세션은 「P_a 에서 바꿀 곳은 정확히 2곳」이라고 결론 냈지만 `~/.claude.json` 만 살폈다. 데스크톱 앱 파일은 범위에 없었다.

**How to apply:** 폴더 이름 변경·VHD 교체 뒤 흔적을 점검할 때는 두 파일 모두 `Tessel` 처럼 옛 이름으로 grep 한다. `~/.claude.json` 은 앱을 끈 상태에서 밖에서 고치면 남는다. 데스크톱 앱 「환경」은 json 파일을 밖에서 고쳐도 앱이 켜질 때 Local Storage 사본으로 되돌리므로(두 번 확인), **앱 화면(새 세션 화면의 환경 목록)에서만** 지우고 만든다. `D:\1.bat` 3판의 [3/3] 은 「[완료]」를 찍어도 효과가 없다. 앱 데이터 파일을 밖에서 고치는 도구를 다시 만들 일이 있으면 먼저 그 파일이 정본인지 사본인지(`fileMirrored` 같은 표시)부터 본다. [[c-drive-resets]] [[safety-net-verify-in-failure-state]]
