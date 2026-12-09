using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 창. 칸 숫자와 남은 횟수를 그리고, 돌리기를 누르면 판을 결과 칸까지 돌린 뒤 결과 글을 보인다.
public class UI_RoulettePopup : MonoBehaviour
{
    private const string AllUsedMessage = "오늘은 모두 돌렸어요. 내일 또 오세요!";

    // 칸 0의 가운데가 위쪽에서 반시계로 몇 도에 있는지, 칸 사이 각도.
    private const float FirstSlotAngle = 30f;
    private const float SlotAngleStep = 60f;

    [SerializeField] private RectTransform _wheel;

    // Amount0부터 Amount5까지 순서대로 넣는다.
    [SerializeField] private TMP_Text[] _amountTexts;
    [SerializeField] private TMP_Text _remainingText;
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _closeButton;

    [Header("돌리기 연출")]
    [SerializeField] private float _spinDuration = 3f;
    [SerializeField] private int _extraTurns = 5;

    private SpinRouletteUseCase _spinUseCase;

    // 판이 도는 중인지.
    private bool _isSpinning;

    private void Awake()
    {
        // 돌리기 유스케이스를 만들고 두 버튼 클릭을 받는다.
        _spinUseCase = new SpinRouletteUseCase();
        _spinButton.onClick.AddListener(OnSpinClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        // 매니저가 아직 깨어나지 않았으면(창이 켜진 채 씬이 시작됨) Start에서 그린다.
        if (RouletteManager.Instance == null)
        {
            return;
        }

        // 창이 켜질 때마다 현재 값으로 다시 그린다. 결과 글은 비우고, 다 썼으면 안내 글을 보인다.
        Refresh();
        _messageText.text = RouletteManager.Instance.CanSpin ? string.Empty : AllUsedMessage;
    }

    private void Start()
    {
        // 룰렛 변경 이벤트를 구독한다. 돌리거나 앱으로 돌아와 날짜가 바뀌면 온다.
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;

        // 처음 켜질 때 한 번 더 맞춘다. 모든 매니저의 Awake가 끝난 뒤다.
        Refresh();
    }

    private void OnDisable()
    {
        // 도는 중에 꺼지면 연출을 끝까지 넘겨 마무리한다(결과는 이미 저장되어 있다).
        if (_isSpinning)
        {
            _wheel.DOKill(true);
        }
    }

    private void OnDestroy()
    {
        // 두 버튼 클릭 구독을 해제한다.
        if (_spinButton != null)
        {
            _spinButton.onClick.RemoveListener(OnSpinClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        // 매니저가 남아 있으면 룰렛 변경 구독을 해제한다.
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        }
    }

    public void Open()
    {
        // 창을 연다. 다시 그리기는 OnEnable이 맡는다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 도는 중에는 닫지 않는다.
        if (_isSpinning)
        {
            return;
        }

        // 창을 닫는다.
        gameObject.SetActive(false);
    }

    private void OnRouletteChanged(IReadOnlyRoulette roulette)
    {
        // 창이 켜져 있을 때만 다시 그린다. 꺼져 있으면 다음에 열 때 OnEnable이 맞춘다.
        if (isActiveAndEnabled)
        {
            Refresh();
        }
    }

    private void OnSpinClicked()
    {
        // 도는 중이면 무시하고, 돌리기는 유스케이스에 넘긴다. 결과와 보상은 이 순간 저장된다.
        if (_isSpinning || !_spinUseCase.Execute(out int slot))
        {
            return;
        }

        // 도는 동안 두 버튼을 끄고 결과 글을 비운다.
        _isSpinning = true;
        _messageText.text = string.Empty;
        RefreshButtons();

        // 결과 칸이 바늘 아래에 오도록 시계 방향으로 몇 바퀴 더 돌려 감속하며 멈춘다.
        float current = _wheel.localEulerAngles.z;
        float target = -(FirstSlotAngle + (SlotAngleStep * slot));
        float end = current - Mathf.Repeat(current - target, 360f) - (360f * _extraTurns);
        _wheel.DOKill();
        _wheel.DORotate(new Vector3(0f, 0f, end), _spinDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.OutCubic)
            .OnComplete(() => OnSpinFinished(slot));
    }

    private void OnSpinFinished(int slot)
    {
        // 도는 것을 끝내고 버튼을 되돌린다.
        _isSpinning = false;
        RefreshButtons();

        // 받은 보상을 알린다. 오늘 횟수를 다 썼으면 안내를 한 줄 더한다.
        Currency reward = RouletteManager.Instance.GetReward(slot);
        string message = $"{GetUnitName(reward.Type)} {reward.ToFormattedString()}개를 받았어요!";
        _messageText.text = RouletteManager.Instance.CanSpin ? message : message + "\n" + AllUsedMessage;
    }

    private void Refresh()
    {
        // 칸마다 표의 보상 숫자를 적는다.
        RouletteManager manager = RouletteManager.Instance;
        for (int i = 0; i < _amountTexts.Length; i++)
        {
            _amountTexts[i].text = manager.GetReward(i).ToFormattedString();
        }

        // 남은 횟수와 버튼을 맞춘다.
        _remainingText.text = $"남은 횟수: {manager.RemainingCount}/{Roulette.DailySpinCount}";
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        // 도는 중이 아니고 돌릴 수 있을 때만 돌리기를, 도는 중이 아닐 때만 닫기를 켠다.
        _spinButton.interactable = !_isSpinning && _spinUseCase.CanExecute();
        _closeButton.interactable = !_isSpinning;
    }

    private static string GetUnitName(CurrencyType type)
    {
        // 재화 종류의 이름을 돌려준다.
        return type == CurrencyType.Gold ? "골드" : "젬";
    }
}
