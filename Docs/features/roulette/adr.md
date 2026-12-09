# 룰렛 ADR

`spec-fixed.md`의 규칙을 어떤 구조로 만들지 정한 기록이다. 상태가 「확정 전」인 것은 맨 아래 「확정 전에 정할 것」에 답한 뒤 확정한다.

## ADR-1: 전체 구조 — 출석과 같은 모양

상태: 확정 전 (폴더 자리는 질문 1)

- Context: 룰렛은 출석처럼 계정별 저장(두 값), 하루 판정, 보상 지급, 창과 HUD 버튼이 있다.
- Decision: 출석과 같은 엔티티형으로 만든다.

```
Assets/02.Scripts/OutGame/Roulette/
  Domain/     Roulette, IReadOnlyRoulette, RouletteSlot, RouletteTableSO,
              RouletteSaveFormat, IRouletteRepository
  Repository/ PlayerPrefsRouletteRepository
  Manager/    RouletteManager
  UseCase/    SpinRouletteUseCase
Assets/02.Scripts/UI/Roulette/        UI_RoulettePopup, UI_RouletteButton
Assets/02.Scripts/Tests/Editor/Roulette/
Assets/11.ScriptableObjects/RouletteTable.asset
```

- Alternatives: 서비스 하나(`IRouletteService`)가 판정·저장·지급을 모두 맡는다. 고르지 않은 이유: 출석과 모양이 달라져 검수가 어렵다.
- Consequences: 출석 코드를 본보기로 읽고 검수할 수 있다. 대신 파일 수가 많다(스크립트 10개).

## ADR-2: 하루 판정 — 출석의 `IDateProvider`를 함께 쓴다

상태: 확정 전 (질문 2)

- Context: `IDateProvider`와 `DeviceDateProvider`가 `OutGame/Attendance/Domain`에 있다. 룰렛도 같은 날짜가 필요하다.
- Decision(추천): 두 파일을 Editor에서 `Assets/02.Scripts/Core/Time/`으로 옮기고 출석과 룰렛이 함께 쓴다. 코드는 바꾸지 않는다(전역 이름이라 using도 그대로다).
- Alternatives: (a) 옮기지 않고 룰렛이 출석 폴더의 파일을 그대로 쓴다. 고치는 것은 없지만 룰렛이 출석 폴더에 기대게 된다. (b) 룰렛용으로 하나 더 만든다. 같은 것이 둘이 된다.
- Consequences: 서버 날짜로 바꿀 때 한 곳만 고친다. 파일을 옮기는 일은 Editor에서 사람이 한다(`.meta`와 함께 옮겨야 해서).

## ADR-3: 무작위 값과 칸 고르기

상태: 확정 전 (질문 3)

- Context: 칸을 고르는 규칙은 굴린 값(0 이상 1 미만)을 인자로 받는다(스펙 3장). 실제 값을 누가 어떻게 만드는지 정해야 한다.
- Decision(추천): 칸 고르기는 `RouletteTableSO.PickSlot(double roll)`이 누적 확률로 한다(표의 값과 규칙이 한곳). 굴린 값은 `RouletteManager`가 `System.Random.NextDouble()`로 만든다. 이 값은 1을 넘지 않는다.
- Alternatives: `UnityEngine.Random.value`. 1.0이 나올 수 있어 「1 미만」 약속을 지키려면 한 번 더 손봐야 한다.
- Consequences: 규칙은 EditMode로 경계값까지 테스트한다. 매니저의 무작위는 테스트하지 않는다(Play로 본다).

## ADR-4: 엔티티가 날짜를 받는 방식

상태: 확정

- Context, Decision: 출석 ADR-4와 같다. `GetRemainingCount(today)`, `CanSpin(today)`, `TrySpin(today)`처럼 날짜를 인자로 받는다. 엔티티는 횟수 규칙만 갖고, 어느 칸이 나왔는지는 모른다.
- Consequences: 테스트는 날짜 값만 넘긴다.

## ADR-5: 돌리기 순서와 결과 전달

상태: 확정

- Context: 누르는 순간 결과를 정하고 저장한 뒤, 화면은 그 칸까지 판을 돌려야 한다(스펙 6장).
- Decision:
  - `RouletteManager.TrySpin(out int slot)`: 굴린 값으로 칸을 정함 → 엔티티 `TrySpin(today)`로 횟수 기록 → 저장 → 변경 이벤트. 실패하면 `false`.
  - `SpinRouletteUseCase.Execute(out int slot)`: `CanExecute` → 매니저 `TrySpin` → 그 칸의 보상을 `CurrencyManager.Add`. 칸 번호를 돌려줘 화면이 그 칸까지 돌린다.
- Alternatives: 화면이 굴린 값을 만든다. 화면이 규칙을 알게 되어 서버로 옮길 때 바꿀 곳이 늘어난다.
- Consequences: 서버로 옮기면 매니저의 칸 정하기만 서버 응답으로 바꾼다. 화면은 칸 번호만 받는다.

## ADR-6: 판 돌리기 연출

상태: 확정

- Context: 판은 결과 칸이 바늘 아래에 오도록 약 3초 감속하며 돈다.
- Decision: `UI_RoulettePopup`이 DOTween으로 `Wheel`의 z 회전을 돌린다. 목표 각도는 −(30 + 60×칸)°에서 시계 방향 5바퀴를 더 돈 값, 이징은 OutCubic, 3초. 도는 동안 돌리기·닫기 버튼을 끄고, 멈추면 결과 글을 쓰고 버튼을 되돌린다. 다시 돌리기 전에 앞 Tween을 끊는다(`DOKill`).
- Consequences: 각도 계산은 화면 코드 안이라 EditMode로 보지 않고 Play로 본다.

## ADR-7: 화면 연결

상태: 확정 전 (질문 4)

- Context: 받은 프리팹에는 스크립트가 없다. 출석 창은 씬에 놓인 인스턴스에 스크립트를 붙였다.
- Decision(추천): 프리팹 파일은 고치지 않고, GameScene에 놓인 인스턴스에 스크립트를 붙여 연결한다. 놓기와 연결은 일회용 Editor 도구로 한다(피버 때처럼).
- Consequences: 프리팹은 받은 그대로 남는다. 씬 파일만 바뀐다.

## ADR-8: 표 검사와 테스트

상태: 확정 전 (질문 5)

- Decision: `RouletteTableSO.Validate`가 틀린 점 목록을 돌려주고, 매니저가 시작할 때 있으면 예외를 던진다(출석 ADR-2와 같다). 테스트는 `Assets/02.Scripts/Tests/Editor/Roulette/`.
- 질문: 실제 에셋 값(젬 1~30, 35~2%)을 읽는 테스트를 넣을지.

## 확정 전에 정할 것

| # | 물을 것 | 추천 |
| --- | --- | --- |
| 1 | 폴더를 `OutGame/Roulette`와 `Ingame/Roulette` 중 어디에 둘지 | `OutGame/Roulette`. 계정별 저장과 재화 지급이 있는 아웃게임 기능이다 |
| 2 | `IDateProvider`·`DeviceDateProvider`를 `Core/Time`으로 옮길지 | 옮긴다. Editor에서 두 파일을 끌어 옮기기만 하면 된다 |
| 3 | 무작위 값을 `System.Random`으로 만들지 | 그렇게 한다. `UnityEngine.Random.value`는 1.0이 나올 수 있다 |
| 4 | 프리팹은 그대로 두고 씬 인스턴스에 붙이며, 연결은 일회용 도구로 할지 | 그렇게 한다 |
| 5 | 실제 에셋 값을 읽는 테스트를 넣을지 | 넣는다. 출석도 넣었고, 기획 값이 바뀌면 바로 드러난다 |
