using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 로그인한 계정의 출석 상태를 들고, 오늘 날짜로 계산한 값을 화면에 내어 주며 수령을 기록하는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;

    private IAttendanceRepository _repository;

    // 오늘 날짜를 알려 주는 곳. 날짜는 여기서만 읽는다.
    private IDateProvider _dateProvider;

    // 마지막으로 알린 화면 값. 앱 복귀 때 달라졌는지 비교한다.
    private int? _lastClaimableDay;
    private int _lastCheckedCount;

    // 출석 상태나 화면에 보일 값이 바뀔 때마다 한 번 호출되는 이벤트.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    public IReadOnlyAttendance Current => _attendance;

    // 아래 값은 읽을 때마다 오늘 날짜로 계산한다.
    public bool CanClaim => _attendance.CanClaim(_dateProvider.Today);

    public int? ClaimableDay => _attendance.GetClaimableDay(_dateProvider.Today);

    public int CheckedCount => _attendance.GetCheckedCount(_dateProvider.Today);

    protected override void OnAwake()
    {
        // 보상 표가 틀렸으면 틀린 점을 모두 적어 시작할 때 알린다.
        IReadOnlyList<string> errors = AttendanceRewardTableSO.Validate(_rewardTable);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException("출석 보상 표가 잘못되었습니다.\n" + string.Join("\n", errors));
        }

        // 오늘 날짜를 알려 줄 기기 시계 구현을 만든다.
        _dateProvider = new DeviceDateProvider();

        // 로그인한 계정이 없으면(GameScene을 바로 플레이) 경고를 남기고 LoginScene을 연다.
        AccountManager account = AccountManager.Instance;
        if (account == null || !account.IsLoggedIn)
        {
            Debug.LogWarning("로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);

            // 씬이 바뀌기 전까지 다른 컴포넌트가 읽을 수 있게 처음 출석으로 둔다. 저장소가 없어 저장하지 않는다.
            _attendance = new Attendance();
            RememberShownValues();
            return;
        }

        // 로그인한 계정의 이메일로 저장소를 만들고 출석 상태를 불러온다.
        _repository = new PlayerPrefsAttendanceRepository(account.Email);
        _attendance = _repository.Load();
        RememberShownValues();
    }

    public Currency GetReward(int day)
    {
        // 보상 표에서 그 일차의 보상을 읽는다.
        return _rewardTable.GetReward(day);
    }

    public bool TryClaim()
    {
        // 오늘 날짜로 수령을 기록한다. 오늘 이미 받았으면 아무것도 하지 않는다.
        if (!_attendance.TryClaim(_dateProvider.Today))
        {
            return false;
        }

        // 저장하고, 바뀐 상태를 한 번 알린다.
        _repository?.Save(_attendance);
        NotifyChanged();
        return true;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱이 앞으로 돌아왔을 때만 본다. 아직 불러오기 전이면 볼 것이 없다.
        if (!hasFocus || _attendance == null)
        {
            return;
        }

        // 날짜가 바뀌어 화면에 보일 값이 달라졌으면 한 번 알린다.
        if (ClaimableDay != _lastClaimableDay || CheckedCount != _lastCheckedCount)
        {
            NotifyChanged();
        }
    }

    private void NotifyChanged()
    {
        // 지금 화면 값을 기억하고 구독자에게 알린다.
        RememberShownValues();
        OnAttendanceChanged?.Invoke(_attendance);
    }

    private void RememberShownValues()
    {
        // 오늘 받을 칸과 체크 칸 수를 기억한다. 받을 수 있는가는 오늘 받을 칸이 있는지와 같다.
        _lastClaimableDay = ClaimableDay;
        _lastCheckedCount = CheckedCount;
    }
}
