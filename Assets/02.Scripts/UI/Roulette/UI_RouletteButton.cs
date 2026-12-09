using UnityEngine;
using UnityEngine.UI;

// HUD의 룰렛 버튼. 누르면 룰렛 창을 열고, 오늘 남은 횟수가 있을 때만 RedDot을 켠다.
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_RoulettePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 버튼 클릭과 룰렛 변경 이벤트를 받는다.
        _button.onClick.AddListener(OnButtonClicked);
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;

        // 현재 값으로 RedDot을 한 번 맞춘다.
        RefreshRedDot();
    }

    private void OnDestroy()
    {
        // 버튼 클릭 구독을 해제한다.
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        // 매니저가 남아 있으면 룰렛 변경 구독을 해제한다.
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        }
    }

    private void OnButtonClicked()
    {
        // 룰렛 창을 연다.
        _popup.Open();
    }

    private void OnRouletteChanged(IReadOnlyRoulette roulette)
    {
        // 횟수가 바뀌면 RedDot을 다시 맞춘다.
        RefreshRedDot();
    }

    private void RefreshRedDot()
    {
        // 오늘 돌릴 수 있을 때만 켠다.
        _redDot.SetActive(RouletteManager.Instance.CanSpin);
    }
}
