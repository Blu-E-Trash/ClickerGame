# 출석체크 PRD

정의서(`spec-fixed.md`)와 다르면 이 문서를 따른다.

정의서와 다른 곳 (정의서는 고치지 않았다):

- 구조: 정의서 7장은 초안, 9장은 TODO였다. 이 문서의 ADR-1~10이 이를 대신한다.
- 테스트의 날짜: 엔티티는 날짜를 인자로 받으므로 테스트는 가짜 `IDateProvider` 없이 날짜 값을 직접 넘긴다(ADR-4).
- 수령 순서 확인: 「보상을 기록 전에 읽는다」는 `ClaimAttendanceUseCase`가 싱글톤 Manager를 부르는 구조라 EditMode로 확인할 수 없다. EditMode는 「수령 전 오늘 받을 칸의 보상」을 읽는 규칙만 확인하고, 순서는 Play로 확인한다(`issues.md` 이슈 3).
- 앱 복귀 이벤트: EditMode가 아니라 Play로 확인한다. 날짜를 옮기는 도구는 넣지 않고 기기 날짜를 바꿔 확인한다(ADR-5).
- 서버 전환: 「저장소 구현만 바꾼다」로는 부족하다. 서버가 판정하면 수령 유스케이스가 서버 응답을 기다리도록 바뀐다(ADR-8).
- 깨진 저장값: 기본값으로 돌린 곳에서 경고 로그 한 줄을 남긴다. 안내 화면은 넣지 않는다(4장).

## 1. 개요

- 목적: 하루에 한 번 출석하면 보상(골드·젬)을 받는 7칸 **연속 출석**을 넣는다. 하루라도 빠지면 1일차로 돌아가고, 7칸이 한 바퀴이며 바퀴는 반복된다.
- 진입: HUD `TopBar/AttendanceButton`을 누르면 `UI_AttendancePopup`이 열린다. 자동으로 열지 않는다.
- 핵심 규칙(자세한 것은 `spec-fixed.md` 2~6장):
  - 하루의 기준은 기기 시계의 날짜이고 자정에 바뀐다.
  - 마지막 수령 날짜가 어제일 때만 이어지고, 그 밖은 끊김(1일차)이다.
  - 저장하는 상태는 `ClaimedCount`, `LastClaimDate` 두 값뿐이다.
  - 보상은 `Assets/11.ScriptableObjects/AttendanceRewardTable.asset`에서 읽고 `CurrencyManager.Add`로 지급한다.
- 성공 기준:
  - Console에 컴파일 오류가 없다.
  - `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
  - EditMode 테스트가 모두 통과한다.
  - 세로 화면(1080×2400)에서 칸 3상태, 버튼, 메시지, `RedDot`이 맞게 보인다.

## 2. 사용자 스토리

- 플레이어로서, 출석 버튼을 눌러 오늘 받을 보상과 지금까지의 진행을 한눈에 보고 싶다.
- 플레이어로서, 오늘 아직 안 받았다면 버튼 하나로 보상을 받고, 재화가 바로 늘어나길 원한다.
- 플레이어로서, 오늘 이미 받았다면 버튼이 꺼지고 「오늘 보상을 받았어요. 내일 또 오세요!」를 보고 싶다.
- 플레이어로서, 매일 이어서 출석하면 7일차의 큰 보상(젬 50)을 받고 싶다. 하루를 놓치면 1일차부터 다시 시작한다는 것을 화면으로 알 수 있길 원한다.
- 플레이어로서, 오늘 받을 수 있을 때 HUD 버튼의 `RedDot`으로 알고 싶다.
- 플레이어로서, 앱을 껐다 켜거나 계정을 바꿔도 계정별 기록이 유지되길 원한다.
- 기획자로서, 7일치 보상을 데이터 에셋에서 바꾸고 싶다. 잘못된 값이면 시작할 때 알려 주길 원한다.
- 개발자로서, 날짜 판정을 한 곳에 모아 서버 판정으로 바꿀 때 고칠 곳을 줄이고 싶다.

## 3. 기술 결정 (ADR)

`spec-fixed.md` 9장 T1~T10을 옮겼다. 전체 구조(ADR-6)를 먼저 고르고, 그 결과로 ADR-3·4가 정해졌다.

### ADR-6 (T6): 전체 구조 — 업그레이드와 같은 모양

상태: 확정

- Context: 출석 상태(두 값)를 어떤 모양으로 들고, 누가 날짜를 읽고, 누가 이벤트를 낼지 정해야 한다. 세 안을 비교했다.
  - 안 A 엔티티형: `Attendance` 엔티티 + `IReadOnlyAttendance` + `AttendanceManager` + `ClaimAttendanceUseCase`. 업그레이드와 같은 모양.
  - 안 B 값 객체형: 불변 `AttendanceState`와 순수 함수 `AttendanceRules`, 화면용 스냅샷 값 객체.
  - 안 C 서비스형: `IAttendanceService` 하나가 판정·수령·저장을 맡는다(`IAuthService` 선례).
- Decision: 안 A. 엔티티는 받은 칸 수와 마지막 수령 날짜를 들고, 규칙 메서드는 오늘 날짜를 인자로 받는다. 오늘 날짜는 Manager가 `IDateProvider`에 물어 넘긴다.

```
Assets/02.Scripts/OutGame/Attendance/
  Domain/     Attendance, IReadOnlyAttendance, IAttendanceRepository,
              IDateProvider, DeviceDateProvider, AttendanceReward, AttendanceRewardTableSO
  Repository/ PlayerPrefsAttendanceRepository
  Manager/    AttendanceManager
  UseCase/    ClaimAttendanceUseCase
Assets/02.Scripts/UI/Attendance/      UI_AttendancePopup, UI_AttendanceButton
Assets/02.Scripts/Tests/Editor/Attendance/
Assets/11.ScriptableObjects/AttendanceRewardTable.asset
```

  - `AttendanceManager`는 `--- Manager ---` 아래에 두고 `DontDestroyOnLoad`를 쓰지 않는다. 초기화는 `OnAwake`에 둔다.
- Alternatives:
  - 안 B: 테스트가 가장 쉽다. 고르지 않은 이유: 이 프로젝트에서 읽어 본 적 없는 모양이라 받은 코드를 검수하기 어렵다.
  - 안 C: 서버로 옮기기 쉬워 보인다. 고르지 않은 이유: 서버로 옮길 때는 어느 안이든 수령 유스케이스가 서버 응답을 기다리게 바뀌므로 이번 선택의 기준이 아니다.
- Consequences:
  - 좋은 점: 업그레이드와 같은 모양이라 읽고 검수하기 쉽다. 규칙은 엔티티에 있어 EditMode로 테스트한다.
  - 단점: 앱 복귀 이벤트와 수령 순서는 Manager·UseCase 안이라 EditMode로 확인하지 못하고 Play로 확인한다.

### ADR-1 (T1): `DeviceDateProvider`의 계층과 생성 주체

상태: 확정

- Context: 날짜 판정은 `IDateProvider` 한 곳으로 모은다. 구현은 `DateTime.Today` 한 줄이다. 정의서 초안의 Repository는 저장소 자리라 맞지 않는다.
- Decision: `IDateProvider` 옆 Domain에 두고 `AttendanceManager.OnAwake`에서 만든다. Manager는 `IDateProvider` 타입으로만 든다.
- Alternatives: Repository에 둔다(저장소가 아니라 맞지 않음). 규칙에 예외를 더한다(한 줄 때문에 규칙을 바꿀 일이 아님).
- Consequences:
  - 좋은 점: 날짜 출처를 바꾸는 자리가 하나다. 엔티티는 날짜를 인자로 받아 이 구현 없이 테스트한다.
  - 단점: Domain 안에 실행 때마다 값이 바뀌는 코드가 한 줄 있다. 서버 판정으로 바꾸면 서버를 부르는 구현은 Domain에 둘 수 없어 자리를 다시 정해야 한다(ADR-8).

### ADR-2 (T2): 보상 표 검사의 위치

상태: 확정

- Context: 보상 표는 항목 7개, 수량 0 초과, 종류 Gold·Gem이어야 한다. `UpgradeManager`는 표 검사를 Manager 안에서 해 EditMode로 테스트하기 어렵다.
- Decision: `AttendanceRewardTableSO.Validate(table)`가 틀린 점 목록을 돌려주고, `AttendanceManager`가 시작할 때 불러 하나라도 있으면 모두 붙여 `InvalidOperationException`을 던진다.
- Alternatives: Manager가 직접 검사한다(EditMode 테스트 불가).
- Consequences:
  - 좋은 점: 검사 규칙을 EditMode로 테스트한다. 틀린 곳을 한 번에 모두 알린다.
  - 단점: 업그레이드와 검사 위치가 달라 검수할 때 알고 읽어야 한다. 테스트에서 SO 값을 채우려면 `JsonUtility.FromJsonOverwrite`를 쓴다.

### ADR-3 (T3): 파생 값의 계산 주체

상태: 확정 (ADR-6의 결과)

- Context: 칸 3상태, 버튼, 메시지, `RedDot`은 파생 값으로 그린다. 업그레이드는 `UpgradeManager.ClickPower`처럼 Manager가 읽을 때마다 계산한다.
- Decision: `AttendanceManager`가 `IDateProvider`의 오늘로 엔티티 규칙을 불러 `CanClaim`, `ClaimableDay`, `CheckedCount`를 읽기 전용으로 내어 준다.
- Alternatives: 화면이 날짜를 직접 묻는다(날짜 읽는 곳이 늘어난다).
- Consequences:
  - 좋은 점: 화면은 날짜를 모른다.
  - 단점: 읽을 때마다 날짜를 읽으므로 자정에 걸리면 두 값이 어긋날 수 있다. 화면은 한 번 그릴 때 값을 한꺼번에 읽는다.

### ADR-4 (T4): 엔티티가 오늘 날짜를 받는 방식

상태: 확정 (ADR-6의 결과)

- Context: 엔티티 규칙은 오늘 날짜가 있어야 판단한다.
- Decision: `CanClaim(DateTime today)`처럼 규칙 메서드의 인자로 받는다. 날짜는 `.Date`로 시각을 버리고 비교한다.
- Alternatives: 엔티티가 `IDateProvider`를 든다(엔티티가 시계에 묶이고 테스트에 가짜 구현이 필요하다).
- Consequences:
  - 좋은 점: 엔티티가 순수하고 테스트는 날짜 값만 넘긴다.
  - 단점: 부르는 쪽(Manager)이 날짜를 빠뜨리지 않고 넘겨야 한다.

### ADR-5 (T5): 앱 복귀 감지

상태: 확정

- Context: 앱을 켜 둔 채 자정을 넘기거나 백그라운드에서 돌아오면 `RedDot`과 열린 창이 맞아야 한다.
- Decision: `AttendanceManager.OnApplicationFocus(true)`에서 다시 판정하고, 화면에 보일 값(오늘 받을 칸, 체크 칸 수)이 마지막으로 알린 값과 달라졌을 때만 변경 이벤트를 한 번 낸다. 「받을 수 있는가」만 비교하면 받지 않은 채 날이 바뀌어 끊긴 경우(받을 수 있음 → 받을 수 있음)를 놓친다.
- Alternatives: 화면마다 감지한다(`RedDot`과 창이 다른 때 바뀐다).
- Consequences:
  - 좋은 점: 이벤트가 한 곳에서 한 번 나간다.
  - 단점: EditMode로 확인하지 못한다. 창을 연 채 앱이 앞에 있는 동안 자정이 지나면 화면이 낡을 수 있다(누르면 `CanExecute`가 다시 판정한다).

### ADR-7 (T7): 수령 연출 끄기

상태: 확정

- Context: 프리팹을 읽어 보니 루트의 `Confetti`가 켜진 채 저장돼 있다. `Sparkle`은 `Highlight`의 자식이고, `FxRays`·`FxGlow`·`FxSparkle`은 7일차 칸에 늘 켜진 장식이다.
- Decision: `UI_AttendancePopup`의 `[SerializeField] _confetti`에 `Confetti`를 연결하고 `Awake`에서 끈다. 나머지는 칸 모양이라 그대로 둔다. 프리팹 파일은 고치지 않는다.
- Alternatives: 프리팹을 고친다(받은 프리팹은 그대로 둔다는 원칙과 충돌). 다섯 개를 모두 끈다(오늘 칸 강조와 7일차 장식이 사라진다).
- Consequences:
  - 좋은 점: 프리팹을 고치지 않는다. 나중에 수령 연출을 넣을 때 `Confetti`를 켜기만 하면 된다.
  - 단점: Editor에서 칸을 하나 더 연결해야 한다. 비워 두면 창을 열 때 오류가 나서 바로 드러난다.

### ADR-8 (T10): 저장 범위와 서버 전환

상태: 확정 (정의서에서 정한 것을 옮김)

- Context: CLAUDE.md 범위에 「게임 서버 저장」이 있지만 이번 출석은 로컬 `PlayerPrefs`다.
- Decision: 이번에는 로컬 저장. 서버 전환은 별도 작업이다.
- Consequences:
  - 단점: 시계 조작을 막지 못한다. 서버가 판정하면 `ClaimAttendanceUseCase`가 서버 응답을 기다리게 바뀌고, 날짜 구현의 자리(ADR-1)도 다시 정한다.

### ADR-9 (T8): 칸 7개 참조

상태: 확정

- Context: `Slot1`~`Slot6`은 `Window/Days` 아래, `Slot7`은 `Window` 바로 아래에 있다.
- Decision: `UI_AttendancePopup`의 `[SerializeField] Transform[] _slots`에 Slot1~Slot7을 순서대로 넣는다. 칸 안의 `Highlight`, `Check`, `Day`, `Coin`은 이름으로 찾는다.
- Consequences: 좋은 점은 부모가 달라도 순서가 분명하다는 것. 단점은 Editor에서 7칸을 직접 넣어야 한다는 것.

### ADR-10 (T9): 테스트 위치

상태: 확정

- Context: 24장 테스트 환경을 아직 만들지 않았다. 게임 코드에 asmdef가 없다.
- Decision: `Assets/02.Scripts/Tests/Editor/Attendance/`. `Editor` 폴더라 `Assembly-CSharp-Editor`로 컴파일되어 게임 코드와 NUnit을 함께 쓰고 빌드에 들어가지 않는다. 기존 `.editorconfig`와 `dotnet format` 검사 대상에 그대로 포함된다.
- Consequences: 단점은 asmdef가 없어 테스트만 따로 컴파일할 수 없다는 것.

### ADR-11: 보상 표를 게임 서버의 CSV에서 받는다

상태: 확정 (ADR-2의 보상 표 자리를 바꿈)

- Context: 보상 값을 SO 에셋에 두면 값을 바꿀 때마다 게임을 새로 빌드해야 한다. 32장에서 만든 게임 서버가 `GET /tables/attendance`로 출석 보상 CSV(`day,type,amount`)를 돌려준다.
- Decision:
  - 보상 표는 엔진에 묶이지 않는 도메인 클래스 `AttendanceRewardTable`(`GetReward`, `Validate`)과 `AttendanceReward`(일차·종류·수량)로 바꾼다. `AttendanceRewardTableSO`와 에셋은 지운다.
  - CSV는 CsvHelper 33.1.0(netstandard2.1, `Assets/Plugins/CsvHelper`)으로 읽는다. 머리글 이름으로 열을 찾는 `AttendanceRewardRowMap`을 쓰고, 읽은 표는 `Validate`로 검사한다(`AttendanceRewardCsvParser`, Repository).
  - 받아 오는 곳은 `IAttendanceRewardTableSource`(Domain) 약속 뒤에 두고, 구현 `ServerAttendanceRewardTableSource`(Repository)가 `UnityWebRequest`로 받는다. 주소는 `AttendanceManager`의 Inspector 칸(`Reward Table Url`)이다.
  - 받기 전과 받지 못했을 때는 수령할 수 없다(`ClaimAttendanceUseCase.CanExecute`). 창은 칸 상태만 그리고 「불러오는 중」 또는 「불러오지 못했어요」를 보인다. 창을 다시 열면 다시 받는다.
- Alternatives: SO를 남겨 두고 서버 값으로 덮어쓰기(값이 두 곳에 있게 된다). 직접 `Split(',')`으로 읽기(따옴표·줄바꿈·BOM 처리를 직접 해야 한다).
- Consequences:
  - 좋은 점: 서버의 CSV만 바꾸면 모든 게임이 새 보상을 받는다. 보상 표 규칙과 CSV 읽기를 EditMode로 테스트한다.
  - 단점: 서버가 꺼져 있으면 출석 보상을 받을 수 없다. http 주소를 쓰려면 Player Settings에서 HTTP 다운로드를 허용해야 한다. IL2CPP 빌드에서 CsvHelper가 지워지지 않게 `Assets/link.xml`을 둔다.

## 4. Out of Scope

- 수령 연출(`Confetti`)과 효과음, 수령 후 창 자동 닫기
- 로그인 직후 자동 열기
- 끊김 안내 문구, 놓친 날 표시, 초기화 안내
- 시계 조작 방어, 서버 저장과 서버 날짜 판정
- 날짜를 옮기는 디버그 도구(날짜는 기기 시계를 바꿔 Play로 확인한다)
- 깨진 저장값의 안내 화면(경고 로그 한 줄만 허용)
- 여러 날 한꺼번에 받기, 지난 칸 보충 받기
- 보상 종류 확장(골드·젬 밖), 칸 수 바꾸기(7 고정)
- 출석 창 열기·닫기 애니메이션
- 프리팹 파일 수정

## 5. 용어 정의

| 말 | 이름 |
| --- | --- |
| 출석 | Attendance / AttendanceManager |
| 받은 칸 수 | ClaimedCount |
| 마지막 수령 날짜 | LastClaimDate |
| 오늘 받을 칸 | ClaimableDay (`GetClaimableDay`) |
| 체크로 보일 칸 수 | CheckedCount (`GetCheckedCount`) |
| 출석 보상 한 줄 | AttendanceReward |
| 출석 보상 표 | AttendanceRewardTableSO |
| 보상 수령 | Claim / ClaimAttendanceUseCase |
| 오늘 날짜 | IDateProvider.Today |
