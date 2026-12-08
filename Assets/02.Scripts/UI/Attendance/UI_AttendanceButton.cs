using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼. 누르면 출석 창을 열고, 오늘 받을 수 있을 때만 RedDot을 켠다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 버튼 클릭과 출석 변경 이벤트를 받는다.
        _button.onClick.AddListener(OnButtonClicked);
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;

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

        // 매니저가 남아 있으면 출석 변경 구독을 해제한다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
        }
    }

    private void OnButtonClicked()
    {
        // 출석 창을 연다.
        _popup.Open();
    }

    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 출석이 바뀌면 RedDot을 다시 맞춘다.
        RefreshRedDot();
    }

    private void RefreshRedDot()
    {
        // 오늘 받을 수 있을 때만 켠다.
        _redDot.SetActive(AttendanceManager.Instance.CanClaim);
    }
}
