# 이슈 1. 출석 창을 열고 7일 보상 보기 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 1, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

| 파일 | 내용 |
| --- | --- |
| `Assets/02.Scripts/OutGame/Attendance/Domain/Attendance.cs` | 엔티티 |
| `Assets/02.Scripts/OutGame/Attendance/Domain/IReadOnlyAttendance.cs` | 읽기 전용 약속 |
| `Assets/02.Scripts/OutGame/Attendance/Domain/IAttendanceRepository.cs` | 저장소 약속 |
| `Assets/02.Scripts/OutGame/Attendance/Domain/IDateProvider.cs` | 날짜 공급 약속 |
| `Assets/02.Scripts/OutGame/Attendance/Domain/DeviceDateProvider.cs` | 기기 날짜 구현(ADR-1) |
| `Assets/02.Scripts/OutGame/Attendance/Domain/AttendanceReward.cs` | 보상 한 줄 |
| `Assets/02.Scripts/OutGame/Attendance/Domain/AttendanceRewardTableSO.cs` | 보상 표와 검사(ADR-2) |
| `Assets/02.Scripts/OutGame/Attendance/Repository/PlayerPrefsAttendanceRepository.cs` | 저장소 구현 |
| `Assets/02.Scripts/OutGame/Attendance/Manager/AttendanceManager.cs` | 매니저 |
| `Assets/02.Scripts/OutGame/Attendance/UseCase/ClaimAttendanceUseCase.cs` | 유스케이스 |
| `Assets/02.Scripts/UI/Attendance/UI_AttendancePopup.cs`, `UI_AttendanceButton.cs` | 화면 |
| `Assets/02.Scripts/Tests/Editor/Attendance/` | 테스트 |
| `Assets/11.ScriptableObjects/AttendanceRewardTable.asset` | 7칸 보상 값 |

### 선언 (본문 없음)

```csharp
// ── Domain ──
public class Attendance : IReadOnlyAttendance
{
    public const int DayCount = 7;
    public int ClaimedCount { get; private set; }          // 0~7
    public DateTime? LastClaimDate { get; private set; }   // 시각 없는 날짜, 없으면 null

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null);

    public bool CanClaim(DateTime today);
    public int? GetClaimableDay(DateTime today);   // 1~7, 오늘 받았으면 null
    public int GetCheckedCount(DateTime today);
}

public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }
    DateTime? LastClaimDate { get; }
    bool CanClaim(DateTime today);
    int? GetClaimableDay(DateTime today);
    int GetCheckedCount(DateTime today);
}

public interface IAttendanceRepository { Attendance Load(); }
public interface IDateProvider { DateTime Today { get; } }
public class DeviceDateProvider : IDateProvider { public DateTime Today { get; } }

[Serializable]
public class AttendanceReward
{
    public CurrencyType Type { get; }
    public double Amount { get; }
}

public class AttendanceRewardTableSO : ScriptableObject
{
    public IReadOnlyList<AttendanceReward> Rewards { get; }
    public Currency GetReward(int day);                                     // day 1~7
    public static IReadOnlyList<string> Validate(AttendanceRewardTableSO table); // 비면 통과
}

// ── Repository ──
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    public PlayerPrefsAttendanceRepository(string email);
    public Attendance Load();
}

// ── Manager (EditMode 대상 아님) ──
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    public IReadOnlyAttendance Current { get; }
    public bool CanClaim { get; }
    public int? ClaimableDay { get; }
    public int CheckedCount { get; }
    public Currency GetReward(int day);
    protected override void OnAwake();
}

// ── UseCase (EditMode 대상 아님) ──
public class ClaimAttendanceUseCase { public bool CanExecute(); }
```

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Attendance` 생성자 | `claimedCount`가 0 미만 또는 7 초과 | `ArgumentOutOfRangeException` |
| `Attendance.CanClaim` | `LastClaimDate`가 오늘 | `false` |
| `Attendance.CanClaim` | 날짜 없음, 과거, 미래 | `true` |
| `GetClaimableDay` | 오늘 받음 | `null` |
| `GetClaimableDay` | 어제 받았고 7칸 미만 | `ClaimedCount + 1` |
| `GetClaimableDay` | 날짜 없음, 끊김(어제가 아님), 7칸을 어제 받음 | `1` |
| `GetCheckedCount` | 오늘 받음 | `ClaimedCount` |
| `GetCheckedCount` | 어제 받았고 7칸 미만 | `ClaimedCount` |
| `GetCheckedCount` | 날짜 없음, 끊김, 7칸을 어제 받음 | `0` |
| `AttendanceRewardTableSO.GetReward` | `day`가 1~7 밖 또는 표에 그 칸이 없음 | `ArgumentOutOfRangeException` |
| `Validate` | `table`이 `null` | 「연결되지 않았습니다」 한 줄 |
| `Validate` | 항목 수가 7이 아님 | 「항목 수가 7이어야 합니다(현재 N개)」 |
| `Validate` | 수량이 0 이하·NaN·무한대 | 칸 번호와 이유 |
| `Validate` | 종류가 Gold·Gem이 아님 | 칸 번호와 이유 |
| `PlayerPrefsAttendanceRepository` 생성자 | 이메일이 `null`이나 빈 문자열 | `ArgumentException` |
| `PlayerPrefsAttendanceRepository.Load` | 저장된 값이 없음 | `new Attendance()` |
| `PlayerPrefsAttendanceRepository.Load` | 값이 깨짐 | 이슈 5에서 정한다. 이슈 1은 예외 없이 기본값만 돌려준다 |
| `AttendanceManager.OnAwake` | 보상 표 검사에 틀린 점 | `InvalidOperationException`(틀린 점을 모두 붙임) |
| `AttendanceManager.OnAwake` | 로그인한 계정 없음 | 경고, `LoginScene`, 기본 상태 |
| `ClaimAttendanceUseCase.CanExecute` | — | `AttendanceManager.CanClaim` |

### 이슈·PRD가 정한 것 / 추천해 정한 것

- 이슈·PRD: 날짜는 인자로 받는다(ADR-4). `DeviceDateProvider`는 Domain, Manager가 만든다(ADR-1). 검사는 SO의 `Validate`(ADR-2). 파생 값은 Manager(ADR-3).
- 추천: `Validate`는 던지지 않고 목록을 돌려준다. 날짜는 `.Date`로만 비교한다. 7은 `Attendance.DayCount` 하나다. 변경 이벤트는 처음 발행하는 이슈 2에서 더한다(쓰지 않는 이벤트를 미리 두지 않는다). 테스트에서 표는 `ScriptableObject.CreateInstance`와 `JsonUtility.FromJsonOverwrite`로 만든다.

## 테스트 시나리오

테스트 자리: `Assets/02.Scripts/Tests/Editor/Attendance/` — `AttendanceTests.cs`, `AttendanceRewardTableTests.cs`, `PlayerPrefsAttendanceRepositoryTests.cs`

날짜는 테스트 안에서 고정한 날짜(2026-03-10)를 넘긴다. `DateTime.Today`를 쓰지 않는다.

### 정상

- [x] [정상] `Attendance` 생성자 — 3칸과 어제로 만들면 `ClaimedCount` 3, `LastClaimDate` 어제다
- [x] [정상] `Attendance.CanClaim` — 0칸·날짜 없음이면 `true`다
- [x] [정상] `Attendance.GetClaimableDay` — 0칸·날짜 없음이면 1이다
- [x] [정상] `Attendance.GetCheckedCount` — 0칸·날짜 없음이면 0이다
- [x] [정상] `Attendance.CanClaim` — 3칸·오늘이면 `false`다
- [x] [정상] `Attendance.GetClaimableDay` — 3칸·오늘이면 `null`이다
- [x] [정상] `Attendance.GetCheckedCount` — 3칸·오늘이면 3이다
- [x] [정상] `Attendance.CanClaim` — 3칸·어제면 `true`다
- [x] [정상] `Attendance.GetClaimableDay` — 3칸·어제면 4다
- [x] [정상] `Attendance.GetCheckedCount` — 3칸·어제면 3이다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — 에셋의 1일차는 골드 100이다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — 에셋의 3일차는 젬 10이다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — 에셋의 7일차는 젬 50이다
- [x] [정상] `AttendanceRewardTableSO.Validate` — 7개·수량 양수·Gold/Gem인 표는 빈 목록이다
- [x] [정상] `AttendanceRewardTableSO.Validate` — 에셋은 빈 목록이다

### 경계

- [x] [경계] `Attendance` 생성자 — 0칸과 7칸은 예외 없이 만들어진다
- [x] [경계] `Attendance` 생성자 — 14시 30분이 든 날짜는 0시로 저장된다
- [x] [경계] `Attendance.CanClaim` — 마지막 수령이 오늘 0시이고 `today`가 14시 30분이면 `false`다
- [x] [경계] `Attendance.GetClaimableDay` — 3칸·이틀 전이면 1이다(끊김)
- [x] [경계] `Attendance.GetCheckedCount` — 3칸·이틀 전이면 0이다(끊김)
- [x] [경계] `Attendance.GetClaimableDay` — 3칸·내일(미래)이면 1이다(끊김)
- [x] [경계] `Attendance.GetCheckedCount` — 3칸·내일(미래)이면 0이다(끊김)
- [x] [경계] `Attendance.CanClaim` — 3칸·내일(미래)이면 `true`다
- [x] [경계] `Attendance.GetClaimableDay` — 6칸·어제면 7이다
- [x] [경계] `Attendance.GetClaimableDay` — 7칸·어제면 1이다(새 바퀴)
- [x] [경계] `Attendance.GetCheckedCount` — 7칸·어제면 0이다(새 바퀴)
- [x] [경계] `Attendance.GetCheckedCount` — 7칸·오늘이면 7이다
- [x] [경계] `Attendance.GetClaimableDay` — 7칸·오늘이면 `null`이다
- [x] [경계] `Attendance.GetClaimableDay` — 어제 23:59에 받았고 `today`가 오늘 00:00이면 이어서 다음 칸이다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 항목이 6개면 항목 수 이유가 든다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 항목이 8개면 항목 수 이유가 든다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 수량 0인 칸이 있으면 그 칸 번호가 든다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 수량 0.5만 있는 표는 빈 목록이다

### 예외

- [x] [예외] `Attendance` 생성자 — -1칸이면 `ArgumentOutOfRangeException`이다
- [x] [예외] `Attendance` 생성자 — 8칸이면 `ArgumentOutOfRangeException`이다
- [x] [예외] `AttendanceRewardTableSO.GetReward` — 0일차면 `ArgumentOutOfRangeException`이다
- [x] [예외] `AttendanceRewardTableSO.GetReward` — 8일차면 `ArgumentOutOfRangeException`이다
- [x] [예외] `AttendanceRewardTableSO.GetReward` — 항목이 6개인 표에서 7일차면 `ArgumentOutOfRangeException`이다
- [x] [예외] `AttendanceRewardTableSO.Validate` — `null`이면 연결되지 않았다는 한 줄이다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 수량이 음수인 칸 번호가 든다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 수량이 NaN인 칸 번호가 든다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 종류가 `Count`인 칸 번호가 든다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 6개이고 수량 0도 있으면 두 이유가 모두 든다
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — `null` 이메일이면 `ArgumentException`이다
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 빈 이메일이면 `ArgumentException`이다

### EditMode 시나리오를 만들지 않는 것

- `AttendanceManager`, `ClaimAttendanceUseCase`, `UI_*`: 싱글톤 MonoBehaviour와 화면이라 Play로 확인한다.
- `PlayerPrefsAttendanceRepository.Load`: `PlayerPrefs`를 건드려 EditMode로 두지 않는다(기존 저장소들도 테스트가 없다).
- `DeviceDateProvider.Today`: 실행 때마다 값이 달라 고정할 수 없다.

## Play로 확인 (시나리오 아님)

- Given 로그인한 새 계정, When 출석 버튼을 누른다, Then 창이 열리고 7칸에 `1일차 +100 골드` … `7일차 +50 젬`이 보인다.
- Given 창이 열린 새 계정, When 칸을 본다, Then 1일차만 강조되고 체크된 칸이 없으며 동전이 모두 또렷하다.
- Given 창이 열린 새 계정, When 아래를 본다, Then 「오늘 출석 보상을 받으세요.」와 켜진 수령 버튼이 보인다.
- Given 창이 열렸다, When 화면을 본다, Then `Confetti`가 보이지 않는다.
- Given 창이 열렸다, When 닫기 버튼을 누른다, Then 닫히고, 출석 버튼으로 다시 열린다.
- Given 로그인 없이 `GameScene`을 Play한다, Then 경고가 남고 `LoginScene`이 열린다.
- Given 로그인 후 `GameScene`, When 그냥 둔다, Then 창이 자동으로 열리지 않는다.
- Given 보상 표 항목을 6개로 줄였다, When Play한다, Then 어떤 규칙을 어겼는지 적힌 예외가 난다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 0칸·날짜 없음 | 정상 2~4 |
| 3칸·오늘 | 정상 5~7 |
| 3칸·어제 | 정상 8~10 |
| 3칸·이틀 전(끊김) | 경계 4~5 |
| 3칸·내일(끊김) | 경계 6~8 |
| 7칸·오늘 | 경계 12~13 |
| 7칸·어제(새 바퀴) | 경계 10~11 |
| 보상 1·3·7일차 | 정상 11~13 |
| 정상 표 검사 | 정상 14~15 |
| 틀린 표 검사 | 경계 15~17, 예외 6~10 |

완료 조건 밖에서 더한 것: 생성자 범위와 시각 버림(경계 1~2, 예외 1~2), 0시·14시 경계(경계 3), 자정 직전·직후 이음(경계 14), `GetReward` 범위(예외 3~5), 저장소 생성자(예외 11~12) — 모두 시그니처의 「실패하는 경우」에서 나왔다.
