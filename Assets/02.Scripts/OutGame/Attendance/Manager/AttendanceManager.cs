using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 로그인한 계정의 출석 상태와 서버에서 받은 보상 표를 들고, 오늘 날짜로 계산한 값을 화면에 내어 주며 수령을 기록하는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    // 출석 보상 CSV를 돌려주는 게임 서버의 주소.
    [SerializeField] private string _rewardTableUrl = "http://127.0.0.1:8000/tables/attendance";

    private Attendance _attendance;

    private IAttendanceRepository _repository;

    // 출석 보상 표를 받아 오는 곳과 받은 표. 받기 전에는 null이다.
    private IAttendanceRewardTableSource _rewardTableSource;
    private AttendanceRewardTable _rewardTable;
    private bool _isLoadingRewardTable;

    // 오늘 날짜를 알려 주는 곳. 날짜는 여기서만 읽는다.
    private IDateProvider _dateProvider;

    // 마지막으로 알린 화면 값. 앱 복귀 때 달라졌는지 비교한다.
    private int? _lastClaimableDay;
    private int _lastCheckedCount;

    // 출석 상태, 화면에 보일 값, 보상 표를 받은 결과가 바뀔 때마다 한 번 호출되는 이벤트.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    public IReadOnlyAttendance Current => _attendance;

    // 보상 표를 받았는지, 받는 중인지, 받지 못했다면 그 이유.
    public bool IsRewardTableReady => _rewardTable != null;

    public bool IsLoadingRewardTable => _isLoadingRewardTable;

    public string RewardTableError { get; private set; }

    // 아래 값은 읽을 때마다 오늘 날짜로 계산한다.
    public bool CanClaim => _attendance.CanClaim(_dateProvider.Today);

    public int? ClaimableDay => _attendance.GetClaimableDay(_dateProvider.Today);

    public int CheckedCount => _attendance.GetCheckedCount(_dateProvider.Today);

    protected override void OnAwake()
    {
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

        // 서버에서 출석 보상 표를 받기 시작한다.
        _rewardTableSource = new ServerAttendanceRewardTableSource(_rewardTableUrl);
        LoadRewardTable();
    }

    public void LoadRewardTable()
    {
        // 이미 받았거나 받는 중이거나 받을 곳이 없으면 다시 보내지 않는다.
        if (IsRewardTableReady || _isLoadingRewardTable || _rewardTableSource == null)
        {
            return;
        }

        // 받는 중으로 표시하고 화면에 알린 뒤 요청을 보낸다.
        _isLoadingRewardTable = true;
        RewardTableError = null;
        NotifyChanged();
        StartCoroutine(_rewardTableSource.Load(OnRewardTableLoaded, OnRewardTableFailed));
    }

    public Currency GetReward(int day)
    {
        // 보상 표를 아직 받지 못했으면 보상을 알 수 없다.
        if (!IsRewardTableReady)
        {
            throw new InvalidOperationException("출석 보상 표를 아직 받지 못했습니다.");
        }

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

    private void OnRewardTableLoaded(AttendanceRewardTable table)
    {
        // 받은 표를 들고 화면에 알린다.
        _rewardTable = table;
        _isLoadingRewardTable = false;
        NotifyChanged();
    }

    private void OnRewardTableFailed(string error)
    {
        // 실패 이유를 남기고 화면에 알린다. 창을 다시 열면 다시 받는다.
        RewardTableError = error;
        _isLoadingRewardTable = false;
        Debug.LogWarning(error);
        NotifyChanged();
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
