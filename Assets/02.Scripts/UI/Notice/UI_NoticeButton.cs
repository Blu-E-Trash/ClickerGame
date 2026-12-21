using UnityEngine;
using UnityEngine.UI;

// HUD의 공지 버튼. 누르면 공지사항 목록 창을 열고, 아직 보지 않은 공지가 있으면 빨간 점을 켠다.
public class UI_NoticeButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticePopup _popup;

    // 비어 있으면 자식의 RedDot을 찾아 쓴다(룰렛 버튼을 복사해 만든 버튼).
    [SerializeField] private GameObject _redDot;

    private NoticeManager _noticeManager;

    private void Awake()
    {
        _button.onClick.AddListener(OnButtonClicked);

        if (_redDot == null)
        {
            Transform redDot = transform.Find("RedDot");
            _redDot = redDot != null ? redDot.gameObject : null;
        }

        // 공지를 주기적으로 받을 매니저를 준비한다.
        _noticeManager = NoticeManager.EnsureExists();
    }

    private void Start()
    {
        _noticeManager.OnNoticesChanged += RefreshRedDot;
        RefreshRedDot();
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(OnButtonClicked);
        if (_noticeManager != null)
        {
            _noticeManager.OnNoticesChanged -= RefreshRedDot;
        }
    }

    private void OnButtonClicked()
    {
        _popup.Open();
    }

    private void RefreshRedDot()
    {
        // 보지 않은 공지가 있을 때만 켠다.
        if (_redDot != null)
        {
            _redDot.SetActive(_noticeManager.Board.HasUnread);
        }
    }
}
