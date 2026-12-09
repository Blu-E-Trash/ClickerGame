# 룰렛 태스크

`spec-fixed.md`와 `adr.md`를 화면에서 확인할 수 있는 작업 단위로 나눴다. 앞 태스크의 결과를 쓰는 순서다.

## 공통 완료 조건

- Console에 컴파일 오류가 없다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- EditMode 테스트가 모두 통과한다. 실패하면 테스트를 고치지 않고 이유를 알린다.
- 세로 화면(1080×2400)에서 배치를 확인한다.
- 프리팹 파일은 고치지 않는다(ADR-7).

## 시작 전에 사람이 할 것

- Editor에서 `OutGame/Attendance/Domain`의 `IDateProvider.cs`, `DeviceDateProvider.cs`를 `Assets/02.Scripts/Core/Time/`으로 옮긴다(ADR-2).

## 진행

태스크 1~4를 모두 구현했다. EditMode 테스트: `RouletteTests`, `RouletteTableTests`, `RouletteSaveFormatTests`(`Assets/02.Scripts/Tests/Editor/Roulette/`). 씬 연결은 일회용 도구 `RouletteSetupTool`(메뉴 CapybaraClicker › 룰렛 한 번에 연결)로 한다.

## 한눈에 보기

| # | 태스크 | 이 태스크만 끝내도 화면에서 보이는 것 |
| --- | --- | --- |
| 1 | 룰렛 창을 열면 여섯 칸 보상과 남은 횟수가 보인다 | 룰렛 버튼으로 창이 열리고, 칸 숫자 1·2·3·5·10·30과 「남은 횟수: 3/3」, RedDot이 보인다 |
| 2 | 돌리면 판이 결과 칸에 멈추고 젬을 받는다 | 판이 3초 돌아 한 칸에 멈추고, 젬이 늘고, 「젬 N개를 받았어요!」, 남은 횟수가 준다 |
| 3 | 3번을 다 쓰면 막히고 다음 날 다시 3번이 된다 | 3번째 뒤 버튼이 꺼지고 「오늘은 모두 돌렸어요…」, RedDot이 꺼진다. 날짜가 바뀌면 다시 3/3 |
| 4 | 깨진 저장값을 처음으로 되돌린다 | 저장값이 깨진 계정도 오류 없이 3/3으로 열리고 경고가 한 줄 남는다 |

---

## 태스크 1. 룰렛 창을 열면 여섯 칸 보상과 남은 횟수가 보인다

만드는 것:

- Domain: `Roulette`(`UsedCount`, `LastSpinDate`, `GetRemainingCount(today)`, `CanSpin(today)`), `IReadOnlyRoulette`, `RouletteSlot`, `RouletteTableSO`(`GetReward`, `Validate`), `IRouletteRepository`(`Load`)
- Repository: `PlayerPrefsRouletteRepository.Load`(값이 없으면 처음)
- Manager: `RouletteManager`(표 검사, 날짜, 남은 횟수, 로그인 없으면 LoginScene)
- UseCase: `SpinRouletteUseCase.CanExecute`
- UI: `UI_RoulettePopup`(칸 숫자, 남은 횟수, 버튼 활성, 닫기), `UI_RouletteButton`(창 열기, RedDot)
- 에셋: `RouletteTable.asset`(젬 1·2·3·5·10·30, 35·25·18·12·8·2)
- 씬: 일회용 도구로 창과 버튼을 HUD에 놓고 연결

완료 조건 (EditMode):

- 처음이면 남은 3, 돌릴 수 있다.
- 오늘 1번 썼으면 남은 2, 오늘 3번 썼으면 남은 0이고 돌릴 수 없다.
- 어제 3번 썼으면 오늘 남은 3이다.
- 에셋의 칸 0은 젬 1, 칸 5는 젬 30이고, 에셋은 검사를 통과한다.
- 칸이 6개가 아님, 확률 음수, 확률 합이 100이 아님, 수량 0 이하, 종류가 Gold·Gem이 아님, 표 없음은 각각 이유가 든다.

완료 조건 (Play):

- 룰렛 버튼을 누르면 창이 열리고, 칸 숫자와 「남은 횟수: 3/3」이 보이며 결과 글은 비어 있다.
- 새 계정이면 RedDot이 켜져 있다. 닫기 버튼으로 닫힌다. 자동으로 열리지 않는다.

## 태스크 2. 돌리면 판이 결과 칸에 멈추고 젬을 받는다

만드는 것:

- Domain: `Roulette.TrySpin(today)`, `RouletteTableSO.PickSlot(roll)`
- Repository: `Save`
- Manager: `TrySpin(out int slot)`(`System.Random`, 저장, 변경 이벤트)
- UseCase: `Execute(out int slot)`(기록 뒤 지급)
- UI: 돌리기 버튼, DOTween 회전, 도는 동안 버튼 끄기, 결과 글

완료 조건 (EditMode):

- 처음에 돌리면 1번 쓴 것이 되고 날짜는 오늘이다.
- 어제 3번 쓴 상태에서 오늘 돌리면 1번이 된다.
- 굴린 값 0 → 칸 0, 0.3499 → 0, 0.35 → 1, 0.6 → 2, 0.78 → 3, 0.9 → 4, 0.98 → 5, 0.9999 → 5.
- 확률 0%인 칸은 나오지 않는다.
- 굴린 값이 0 미만, 1 이상, NaN이면 예외다.

완료 조건 (Play):

- 돌리기를 누르면 판이 약 3초 돌다 멈추고, 바늘이 가리킨 칸의 젬만큼 HUD 젬이 늘어 있다.
- 결과 글이 「젬 N개를 받았어요!」이고 남은 횟수가 2/3이다.
- 도는 동안 돌리기·닫기 버튼이 꺼져 있다.

## 태스크 3. 3번을 다 쓰면 막히고 다음 날 다시 3번이 된다

만드는 것: 매니저의 `OnApplicationFocus`(남은 횟수가 달라지면 이벤트), 화면의 남은 0 처리, RedDot 갱신.

완료 조건 (EditMode):

- 오늘 3번 쓴 뒤 돌리면 거부되고 상태는 그대로다.
- 자정 직전(23:59:59)과 직후(다음 날 00:00)의 남은 횟수가 0과 3이다.

완료 조건 (Play):

- 3번째가 멈춘 뒤 버튼이 꺼지고 「오늘은 모두 돌렸어요. 내일 또 오세요!」, RedDot이 꺼진다.
- Play를 다시 시작해도 0/3이다.
- 기기 날짜를 다음 날로 바꾸고 앱으로 돌아오면 RedDot이 켜지고, 창을 열면 3/3이다.

## 태스크 4. 깨진 저장값을 처음으로 되돌린다

만드는 것: `RouletteSaveFormat`(`FormatDate`, `TryParse`), 저장소의 경고.

완료 조건 (EditMode):

- 정상 2번·날짜, 0번·날짜 없음은 그대로 되돌린다.
- 횟수 −1·4, 날짜를 읽지 못함, 0번인데 날짜 있음, 1번 이상인데 날짜 없음은 깨진 값이다.

완료 조건 (Play):

- `UsedCount`를 9로 바꾼 계정으로 열면 3/3이고 경고가 한 줄 남는다.
