---
name: vhd-native-boot-sandbox
description: "이 PC 는 3단계 .vhd 네이티브 부팅이고, Windows Sandbox 를 켜면 무한 재부팅이 났다(2026-12-11) — 켜기를 권할 때는 로그 백업 계획부터. 사용자는 장기적으로 이 PC 에서 Sandbox 를 쓰려 함(2026-12-12, .vhdx 변환 검토 중). 2026-12-12 14:01 P_a 병합으로 D:\\1.bat 은 더 필요 없음"
metadata:
  node_type: memory
  type: project
  originSessionId: 63c7767f-18cc-4699-92cc-5b1ec83dbd2e
  modified: 2026-12-12T05:29:52.909Z
---

C: 는 `D:\@VHD\C_a.vhd` 에서 네이티브 부팅한다. 차등 디스크 3단계: `G.vhd`(기준) → `P_a.vhd` → `C_a.vhd`. 형식은 .vhd 이고, Microsoft 의 현재 native boot 문서는 Windows 10 이후 .vhdx 를 요구한다(문서상 지원 범위 밖이지만 평소에는 잘 동작). 사용자의 관리 도구는 `D:\@SCR\VHDmgr`(별도 프로젝트, 작업 노트 있음)이고, "교체" 는 `C_c.vhd`(빈 자식)를 `C_a.vhd` 로 덮어 C: 를 깨끗하게 되돌린다.

2026-12-11: `D:\1.bat` 의 `Enable-WindowsOptionalFeature -Online -FeatureName Containers-DisposableClientVM -All -NoRestart` 뒤 재부팅했더니 "기능을 사용자 지정 중입니다" 가 100% 까지 간 뒤 재시작하기를 무한 반복했다. 사용자가 USB PE 의 `Change_VHD.bat` 로 C_a 를 초기화해 복구했고, 그때 로그도 사라져 원인은 확정하지 못했다. 하이퍼바이저 자체는 이 환경에서 동작한다(VirtualMachinePlatform 켜짐, HypervisorPresent=True, WSL2 의 ext4.vhdx 는 E:). 공식 문서와 공개 사례 어디에도 "VHD 네이티브 부팅 + Sandbox" 를 다룬 자료가 없다.

**Why:** 앞서 "가상화 OK·WSL2 공존 OK" 만 보고 Sandbox 를 켜도 된다고 판단했는데, VHD 네이티브 부팅이라는 조건을 빠뜨렸다. 그 대가로 사용자가 무한 재부팅과 PE 복구를 겪었다.

**How to apply:**
- Windows 기능 켜기, 하이퍼바이저나 부팅 설정 변경, 드라이버 설치처럼 부팅 경로에 닿는 일을 권하기 전에 이 환경(3단계 .vhd 네이티브 부팅)부터 고려한다. 판단 근거는 사용자에게 먼저 밝힌다.
- Sandbox 를 다시 시도하려면 사용자 확인을 받고, 실패하면 PE 에서 C_a 를 초기화하기 전에 로그(`Windows\Logs\CBS`, `Windows\System32\winevt\Logs`)를 D: 로 복사하는 계획을 먼저 세운다.
- `D:\1.bat` 은 2026-12-11 21시에 다시 썼다. Sandbox 켜기를 빼고 전역 git 설정과 Claude 신뢰 항목 옮기기만 한다(관리자 권한 불필요). `.claude.json` 원본 백업은 사용자 요청으로 만들지 않는다. 대신 정확한 경로 글자만 바꾸고, 고치기 전과 후가 모두 Windows PowerShell 5.1 에서 JSON 으로 읽힐 때만 쓴다(읽히지 않으면 고치지 않음). E:\Sandbox 폴더는 사용자가 지우기로 했다. 옛 판(Sandbox 켜기 포함)은 `D:\1.bat.bak` 이고, 실행하면 같은 무한 재부팅이 날 수 있다.
- **2026-12-12 14:01 에 C_a 를 P_a 로 병합했다.** 근거: `C_a.vhd` 생성 시각 14:01:21(새 빈 자식), `P_a.vhd` 수정 14:01:25. 병합 전 C_a 는 13:11 부팅(세 번째 교체) → 13:40:26 `D:\1.bat`(`~/.gitconfig`) → 13:47:15 사용자가 앱에서 Tessella 환경 생성(id 0c89e8a2, opus·xhigh·fast 끔·worktree 끔). 이 셋은 14:01:21 보다 앞서 생겼는데 14:27 세션에서 그대로 보였으므로 P_a 에 들어 있다. 그래서 이후 「교체」 를 해도 전역 git·Tessella 신뢰 항목·Tessella 환경은 남고, **`D:\1.bat` 은 더 필요 없다.** C: 의 Claude 대화 기록·메모리 사본은 P_a 에 없다(병합 전 C_a 에서 Tessella 세션을 열지 않음) — 세션 시작 hook 이 E: 에서 복구한다.
- **2026-12-12 사용자 방침**: 「다른 작업을 위해서라도 장기적으로 이 노트북에서 Sandbox 를 돌릴 수 있어야 한다. 이 노트북 Sandbox 가 가장 좋은 검증이면 그 방법으로 가되, 돌릴 수 있을 때까지는 다른 방법」. .vhd → .vhdx 변환도 검토 중이다. Tessella 흔적 검사는 `docs/portable-design.md` 12절(목표 = 이 PC Sandbox, 그 전까지 = 실제 데스크톱 전후 비교 + ETW). Sandbox 가 설치된 다른 노트북도 있다(원격 접속 가능). 변환·재시도는 Tessella 밖 VHDmgr 쪽 일이고, 무한 재부팅 원인이 미확정이라 .vhdx 로 바꿔도 해결된다는 보장은 없다고 알렸다
- [[c-drive-resets]], [[os-dependent-accept]]
