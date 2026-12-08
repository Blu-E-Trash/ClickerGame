# 출석체크 이슈 분해

`prd.md`를 수직 슬라이스로 나눈 이슈 목록이다. 정의서(`spec-fixed.md`)와 다르면 `prd.md`를 따른다. 범위 밖은 `prd.md` 4장을 따른다.

## 원칙

- 이슈마다 하나의 동작을 정하고, 그 동작이 지나가는 계층(Domain, Repository, Manager, UseCase, UI)을 모두 만든다. 계층 하나만 만드는 이슈는 없다.
- 이슈마다 「이 이슈만 끝내도 화면에서 보여 줄 수 있는 동작」이 있다.
- 앞 이슈의 결과를 쓰는 순서로 놓았다.
- 완료 조건은 Given-When-Then이고 두 묶음이다.
  - **EditMode 테스트**: `Assets/02.Scripts/Tests/Editor/Attendance/`에서 확인한다.
  - **Play로 확인**: 사람이 Play에서 본다. 날짜는 기기 시계를 바꿔 확인한다.

## 모든 이슈의 공통 완료 조건

- Console에 컴파일 오류가 없다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- Domain이나 테스트를 고친 이슈는 EditMode 테스트가 모두 통과한다. 실패하면 테스트를 고치지 않고 어떤 테스트가 왜 실패했는지 알린다.
- 화면을 건드린 이슈는 세로 화면(1080×2400)에서 배치를 확인한다.
- 코드 규칙(한국어 주석, 이름, 싱글톤은 `OnAwake`)은 `CLAUDE.md`를 따른다.

## 진행

이슈 1~5 모두 구현했다. EditMode 테스트: `AttendanceTests`, `AttendanceRewardTableTests`, `AttendanceClaimTests`(이슈 2·3), `AttendanceSaveFormatTests`(이슈 5), `PlayerPrefsAttendanceRepositoryTests`.

## 순서 한눈에 보기

| # | 제목 | 이 이슈만 끝내도 보여 줄 수 있는 동작 | 쓰는 앞 이슈 |
| --- | --- | --- | --- |
| 1 | 출석 창을 열고 7일 보상 보기 | 출석 버튼으로 창을 열면 7칸의 일차와 보상이 보이고 오늘 받을 칸이 강조된다 | 없음 |
| 2 | 오늘 출석 보상 받기 | 수령하면 재화가 늘고 칸이 체크되며 재시작해도 유지된다. 계정마다 따로다 | 1 |
| 3 | 연속 출석과 7일 한 바퀴 | 다음 날엔 다음 칸, 하루 빠지면 1일차, 7일차 다음 날엔 새 바퀴가 화면에 보인다 | 2 |
| 4 | HUD `RedDot`과 앱 복귀 갱신 | 받을 수 있을 때만 `RedDot`이 켜지고, 앱으로 돌아오면 `RedDot`과 열린 창이 함께 바뀐다 | 2 |
| 5 | 깨진 저장값을 처음 출석으로 복원 | 저장값이 깨진 계정도 오류 없이 1일차가 강조된 창이 열린다 | 2 |

## 점검에서 고친 것

- 보상 표 검사는 따로 두면 보여 줄 것이 Console 오류뿐이라 이슈 1에 합쳤다.
- 연속 출석 판정(끊김, 새 바퀴)은 읽기 규칙이라 이슈 1의 엔티티에 함께 들어간다. 이슈 3은 그 규칙이 수령과 여러 날에 걸쳐 화면에서 맞는지 확인하는 이슈다.

---

## 이슈 1. 출석 창을 열고 7일 보상 보기

### 설명

HUD 출석 버튼을 누르면 출석 창이 열리고, 7칸의 일차와 보상 글, 오늘 받을 칸이 보인다. 보상 값은 데이터 에셋에서 읽고, 에셋이 틀리면 시작할 때 이유가 적힌 예외로 알린다. 수령은 이슈 2다. 구조의 뼈대(ADR-6)를 처음 세우는 이슈다.

지나가는 계층:

- Domain: `Attendance`(읽기 규칙 `CanClaim`, `GetClaimableDay`, `GetCheckedCount`), `IReadOnlyAttendance`, `IAttendanceRepository`(`Load`), `IDateProvider`, `DeviceDateProvider`, `AttendanceReward`, `AttendanceRewardTableSO`(`GetReward`, `Validate`)
- Repository: `PlayerPrefsAttendanceRepository.Load`. 값이 없으면 0칸, 날짜 없음. 깨진 값은 이슈 5.
- Manager: `AttendanceManager`. 보상 표 검사, 저장소와 날짜 구현 생성, 파생 값, 변경 이벤트 선언. 로그인이 없으면 경고와 `LoginScene`.
- UseCase: `ClaimAttendanceUseCase.CanExecute`.
- UI: `UI_AttendancePopup`(칸 3상태, 칸 글, 메시지, 버튼 활성, `Confetti` 끄기, 닫기), `UI_AttendanceButton`(창 열기).

구현 때 확인할 것:

- 칸의 `Day` 글은 `Overflow: Linked`로 `Amount`와 이어져 있다. 두 줄을 `Day`에 쓰면 둘째 줄이 `Amount` 자리에 그려진다.
- `Slot1`의 `Coin`만 알파가 0.52로 저장돼 있다(받은 칸 견본).
- 프리팹 루트 `Canvas`는 World Space로 저장돼 있다. HUD 안에 두면 HUD Canvas를 따라 그려진다.

### 완료 조건 (EditMode 테스트)

- Given 0칸·날짜 없음, When 오늘로 묻는다, Then 받을 수 있고 오늘 받을 칸 1, 체크 0이다.
- Given 3칸·마지막 수령 오늘, When 오늘로 묻는다, Then 받을 수 없고 오늘 받을 칸 없음, 체크 3이다.
- Given 3칸·마지막 수령 어제, When 오늘로 묻는다, Then 받을 수 있고 오늘 받을 칸 4, 체크 3이다.
- Given 3칸·마지막 수령 이틀 전, When 오늘로 묻는다, Then 받을 수 있고 오늘 받을 칸 1, 체크 0이다(끊김).
- Given 3칸·마지막 수령 내일(시계를 되돌림), When 오늘로 묻는다, Then 받을 수 있고 오늘 받을 칸 1, 체크 0이다(끊김).
- Given 7칸·마지막 수령 오늘, When 오늘로 묻는다, Then 받을 수 없고 체크 7이다.
- Given 7칸·마지막 수령 어제, When 오늘로 묻는다, Then 오늘 받을 칸 1, 체크 0이다(새 바퀴).
- Given 보상 표 에셋, When 1·3·7일차를 읽는다, Then 골드 100, 젬 10, 젬 50이다.
- Given 정상 보상 표, When 검사한다, Then 틀린 점이 없다.
- Given 항목 6개·8개, 수량 0 이하, 종류가 Gold·Gem이 아닌 표, 연결되지 않은 표, When 검사한다, Then 각각 이유가 든 목록이 돌아온다.

### 완료 조건 (Play로 확인)

- Given 로그인한 새 계정, When 출석 버튼을 누른다, Then 창이 열리고 7칸에 `1일차 +100 골드` … `7일차 +50 젬`이 보인다.
- Given 창이 열린 새 계정, When 칸을 본다, Then 1일차만 강조되고 체크된 칸이 없으며 동전이 모두 또렷하다.
- Given 창이 열린 새 계정, When 아래를 본다, Then 「오늘 출석 보상을 받으세요.」와 켜진 수령 버튼이 보인다(누름은 이슈 2).
- Given 창이 열렸다, When 화면을 본다, Then `Confetti`가 보이지 않는다.
- Given 창이 열렸다, When 닫기 버튼을 누른다, Then 닫히고, 출석 버튼으로 다시 열린다.
- Given 로그인 없이 `GameScene`을 Play한다, Then 경고가 남고 `LoginScene`이 열린다.
- Given 로그인 후 `GameScene`, When 그냥 둔다, Then 창이 자동으로 열리지 않는다.
- Given 보상 표 항목을 6개로 줄였다, When Play한다, Then 어떤 규칙을 어겼는지 적힌 예외가 난다.

---

## 이슈 2. 오늘 출석 보상 받기

### 설명

수령 버튼을 누르면 오늘 칸의 보상이 지급되고 칸이 체크되며, 같은 날 두 번째 수령은 막힌다. 기록은 계정별 `PlayerPrefs`에 저장된다.

지나가는 계층:

- Domain: `Attendance.Claim(today)` — `ClaimedCount = 유효 진행 + 1`, `LastClaimDate = 오늘`. 같은 날 두 번째는 거부.
- Repository: `Save`(두 값, `PlayerPrefs.Save()`, `yyyy-MM-dd` InvariantCulture).
- Manager: 날짜를 한 번 읽어 엔티티를 바꾸고, 저장하고, 이벤트를 한 번 낸다.
- UseCase: `Execute` — `CanExecute` → 오늘 칸의 보상을 먼저 읽음 → 기록 → 읽어 둔 보상 지급.
- UI: 수령 버튼을 `Execute`로 넘긴다.

### 완료 조건 (EditMode 테스트)

- Given 0칸·날짜 없음, When 오늘 수령한다, Then 1칸·오늘이고 더 받을 수 없다.
- Given 오늘 이미 받음, When 다시 수령한다, Then 거부되고 상태는 그대로다.
- Given 3칸·어제, When 수령한다, Then 4칸이다.
- Given 3칸·이틀 전, When 수령한다, Then 1칸이다(끊김).
- Given 7칸·어제, When 수령한다, Then 1칸이다(새 바퀴).
- Given 3칸·어제, When 수령 전 오늘 받을 칸의 보상을 읽는다, Then 4일차 보상이다.

### 완료 조건 (Play로 확인)

- Given 골드 0인 새 계정, When 수령한다, Then 골드가 100이 되고 1일차가 체크되며 버튼이 꺼지고 「오늘 보상을 받았어요. 내일 또 오세요!」가 보인다.
- Given 수령 후, When Play를 다시 시작해 같은 계정으로 연다, Then 체크와 꺼진 버튼이 유지된다.
- Given 계정 A로 수령, When 계정 B로 연다, Then B는 처음 출석이다.

---

## 이슈 3. 연속 출석과 7일 한 바퀴

### 설명

이슈 1·2의 규칙이 여러 날에 걸쳐 화면에서 맞는지 확인한다. 다음 날은 다음 칸, 하루 빠지면 1일차, 7일차 다음 날은 새 바퀴다.

지나가는 계층: Domain 규칙(이슈 1·2), Manager의 열 때마다 다시 판정, UI의 체크 비움.

### 완료 조건 (EditMode 테스트)

- Given 1칸·어제, When 오늘로 묻고 수령한다, Then 오늘 받을 칸 2, 수령 후 2칸이다.
- Given 어느 날 00:00에 수령, When 그날 23:59:59로 묻는다, Then 받을 수 없다. 다음 날 00:00으로 물으면 받을 수 있다.
- Given 6칸·어제, When 수령한다, Then 7칸, 체크 7, 더 받을 수 없다.
- Given 6칸·이틀 전, When 묻는다, Then 오늘 받을 칸 1이다(7일차를 놓침).

### 완료 조건 (Play로 확인)

- Given 1일차 수령, When 기기 날짜를 하루 뒤로 바꾸고 창을 다시 연다, Then 1일차 체크, 2일차 강조, 버튼 켜짐.
- Given 2칸을 받은 상태, When 기기 날짜를 이틀 뒤로 바꾸고 연다, Then 체크가 모두 비고 1일차가 강조된다. 수령하면 골드 100.
- Given 2칸을 받은 다음 날 3일차를 수령한다, Then 젬이 10 늘고 4일차 골드는 나가지 않는다(수령 순서).
- Given 6칸, When 다음 날 7일차를 수령한다, Then 젬 50, 7칸 모두 체크, 버튼 꺼짐.
- Given 7일차를 받은 다음 날, When 연다, Then 체크가 모두 비고 1일차가 강조된다.

---

## 이슈 4. HUD `RedDot`과 앱 복귀 갱신

### 설명

`RedDot`이 오늘 받을 수 있을 때만 켜진다. `AttendanceManager.OnApplicationFocus`가 앱 복귀를 감지해 받을 수 있는 상태가 바뀌었을 때만 이벤트를 한 번 낸다(ADR-5).

### 완료 조건 (EditMode 테스트)

새로 확인할 규칙이 없다. 「받을 수 있는가」는 이슈 1·3이 다루고, 감지와 이벤트는 MonoBehaviour 안이라 Play로 확인한다.

### 완료 조건 (Play로 확인)

- Given 오늘 안 받은 계정, When `GameScene`이 시작된다, Then `RedDot`이 켜져 있다.
- Given `RedDot`이 켜짐, When 수령한다, Then 꺼진다.
- Given 수령 후, When 기기 날짜를 다음 날로 바꾸고 다른 창에 갔다 돌아온다, Then `RedDot`이 한 번 켜진다.
- Given 창이 열린 채 수령 후, When 날짜를 바꾸고 포커스를 잃었다 돌아온다, Then 창도 같은 때 갱신된다.
- Given 같은 날, When 포커스를 잃었다 돌아온다, Then 아무 변화가 없다.

---

## 이슈 5. 깨진 저장값을 처음 출석으로 복원

### 설명

저장값이 깨졌어도 예외 없이 처음 출석(0칸, 날짜 없음)으로 돌아간다. 기본값으로 돌린 곳에서 경고 로그 한 줄을 남긴다. 값이 아예 없는 첫 실행은 경고하지 않는다.

깨짐: `ClaimedCount`가 0~7 밖, 날짜를 읽지 못함, 「0칸 ⇔ 날짜 없음」을 어기는 조합. 하나라도 깨지면 둘 다 기본값.

### 완료 조건 (EditMode 테스트)

- 깨짐 판정 규칙(위 세 가지와 정상 7칸)을 저장소와 떨어진 순수 함수 `AttendanceSaveFormat.TryParse`(Domain)로 확인한다.

### 완료 조건 (Play로 확인)

- Given `ClaimedCount`를 9로 바꾼 계정, When 창을 연다, Then 1일차가 강조되고 경고가 한 줄 남는다.
- Given 위 계정, When 수령한다, Then 정상으로 저장되고 다시 시작해도 경고가 나지 않는다.
