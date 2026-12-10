using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창에서 7칸의 상태와 보상 글, 메시지, 수령 버튼 활성 여부, 닫기를 그리는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string ClaimableMessage = "오늘 출석 보상을 받으세요.";
    private const string ClaimedMessage = "오늘 보상을 받았어요. 내일 또 오세요!";
    private const string LoadingMessage = "보상 정보를 불러오는 중이에요…";
    private const string LoadFailedMessage = "보상 정보를 불러오지 못했어요. 창을 다시 열어 주세요.";

    // Slot1부터 Slot7까지 순서대로 넣는다. Slot7은 Days가 아니라 Window 바로 아래에 있다.
    [SerializeField] private Transform[] _slots;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    // 이번에 넣지 않는 수령 연출. 프리팹에 켜진 채로 저장돼 있어 시작할 때 끈다.
    [SerializeField] private GameObject _confetti;

    private ClaimAttendanceUseCase _claimUseCase;

    private void Awake()
    {
        // 수령 유스케이스를 만든다.
        _claimUseCase = new ClaimAttendanceUseCase();

        // 수령 연출을 끈다.
        _confetti.SetActive(false);

        // 닫기와 수령 버튼 클릭을 받는다.
        _closeButton.onClick.AddListener(Close);
        _claimButton.onClick.AddListener(OnClaimClicked);
    }

    private void OnEnable()
    {
        // 매니저가 아직 깨어나지 않았으면(창이 켜진 채 씬이 시작됨) Start에서 그린다.
        if (AttendanceManager.Instance == null)
        {
            return;
        }

        // 보상 표를 아직 받지 못했으면(앞서 실패했으면) 다시 받는다. 받으면 변경 이벤트로 다시 그린다.
        AttendanceManager.Instance.LoadRewardTable();

        // 창이 켜질 때마다 현재 값을 직접 읽어 다시 그린다. 닫아 둔 사이 날짜가 바뀌었을 수 있다.
        Refresh();
    }

    private void Start()
    {
        // 출석 변경 이벤트를 구독한다. 수령하거나 앱으로 돌아와 날짜가 바뀌면 온다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;

        // 처음 켜질 때 한 번 더 맞춘다. 모든 매니저의 Awake가 끝난 뒤다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 닫기와 수령 버튼 클릭 구독을 해제한다.
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        if (_claimButton != null)
        {
            _claimButton.onClick.RemoveListener(OnClaimClicked);
        }

        // 매니저가 남아 있으면 출석 변경 구독을 해제한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
        }
    }

    public void Open()
    {
        // 창을 연다. 다시 그리기는 OnEnable이 맡는다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 닫는다.
        gameObject.SetActive(false);
    }

    private void OnClaimClicked()
    {
        // 수령은 유스케이스에 넘기기만 한다. 다시 그리기는 출석 변경 이벤트가 맡는다.
        _claimUseCase.Execute();
    }

    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 창이 켜져 있을 때만 다시 그린다. 꺼져 있으면 다음에 열 때 OnEnable이 맞춘다.
        if (isActiveAndEnabled)
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        // 한 번 그릴 때 필요한 값을 한꺼번에 읽는다.
        AttendanceManager manager = AttendanceManager.Instance;
        int checkedCount = manager.CheckedCount;
        int? claimableDay = manager.ClaimableDay;
        bool canClaim = _claimUseCase.CanExecute();

        // 7칸을 차례로 그린다. 보상 표를 아직 받지 못했으면 보상 글 없이 칸 상태만 그린다.
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            Currency? reward = manager.IsRewardTableReady ? manager.GetReward(day) : (Currency?)null;
            RefreshSlot(_slots[i], day, reward, day <= checkedCount, claimableDay == day);
        }

        // 보상 표 상태와 받을 수 있는지에 따라 메시지와 수령 버튼을 맞춘다.
        _messageText.text = GetMessage(manager, canClaim);
        _claimButton.interactable = canClaim;
    }

    private static string GetMessage(AttendanceManager manager, bool canClaim)
    {
        // 보상 표를 받는 중이거나 받지 못했으면 그것을 먼저 알린다.
        if (!manager.IsRewardTableReady)
        {
            return manager.IsLoadingRewardTable ? LoadingMessage : LoadFailedMessage;
        }

        // 받을 수 있는지에 따른 문구다.
        return canClaim ? ClaimableMessage : ClaimedMessage;
    }

    private void RefreshSlot(Transform slot, int day, Currency? reward, bool isChecked, bool isReady)
    {
        // 일차와 보상 글을 Day에 두 줄로 적는다. Day는 Amount와 이어진 글(Linked)이라 둘째 줄은 Amount 자리에 그려진다.
        string rewardText = reward.HasValue ? $"+{reward.Value.ToFormattedString()} {GetUnitName(reward.Value.Type)}" : "…";
        slot.Find("Day").GetComponent<TextMeshProUGUI>().text = $"{day}일차\n{rewardText}";

        // 견본에서 흐리게 저장된 동전을 또렷하게 맞추고, 보상을 알면 종류에 맞는 재화 그림으로 바꾼다.
        Image coin = slot.Find("Coin").GetComponent<Image>();
        if (reward.HasValue)
        {
            coin.sprite = reward.Value.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
        }

        Color coinColor = coin.color;
        coinColor.a = 1f;
        coin.color = coinColor;

        // 오늘 받을 칸이면 Highlight를, 받은 칸이면 Check를 켠다. 자식(ReadyBg, DoneCover 등)은 따라서 보인다.
        slot.Find("Highlight").gameObject.SetActive(isReady);
        slot.Find("Check").gameObject.SetActive(isChecked);
    }

    private static string GetUnitName(CurrencyType type)
    {
        // 재화 종류의 이름을 돌려준다.
        return type == CurrencyType.Gold ? "골드" : "젬";
    }
}
