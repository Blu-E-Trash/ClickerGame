using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지사항 목록 창. NoticeManager가 받아 둔 공지를 바로 보이고, 새로 받으면 그 자리에서 다시 그린다.
// 한 번도 받지 못했으면 「불러오는 중」이나 「공지를 불러오지 못했습니다.」를 보인다.
public class UI_NoticePopup : MonoBehaviour
{
    private const string LoadingMessage = "공지를 불러오는 중…";
    private const string LoadFailedMessage = "공지를 불러오지 못했습니다.";
    private const string EmptyMessage = "공지가 없습니다.";

    // 공지 한 줄씩 넣을 곳(NoticeList/Viewport/Content).
    [SerializeField] private RectTransform _content;
    [SerializeField] private UI_NoticeItem _itemPrefab;
    [SerializeField] private TMP_Text _errorText;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_NoticeDetailPopup _detailPopup;

    private readonly List<UI_NoticeItem> _items = new List<UI_NoticeItem>();

    // 지금 그려 둔 목록. 같은 목록이면 다시 만들지 않는다.
    private IReadOnlyList<Notice> _renderedNotices;

    private NoticeManager _noticeManager;

    private void Awake()
    {
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        _closeButton.onClick.RemoveListener(Close);
    }

    private void OnEnable()
    {
        // 창이 열려 있는 동안만 새 공지 알림을 받는다.
        _noticeManager = NoticeManager.EnsureExists();
        _noticeManager.OnNoticesChanged += OnNoticesChanged;
        Render();
    }

    private void OnDisable()
    {
        if (_noticeManager != null)
        {
            _noticeManager.OnNoticesChanged -= OnNoticesChanged;
        }
    }

    // 창을 연다. 받아 둔 목록이 없고 받는 중도 아니면 지금 받는다.
    public void Open()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        if (!_noticeManager.Board.HasLoaded && !_noticeManager.IsLoading)
        {
            _noticeManager.RequestRefresh();
        }

        Render();
        _noticeManager.MarkAllSeen();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        if (_detailPopup != null)
        {
            _detailPopup.Close();
        }
    }

    private void OnNoticesChanged()
    {
        // 열려 있는 동안 새로 받으면 다시 그리고, 본 것으로 한다.
        Render();
        _noticeManager.MarkAllSeen();
    }

    private void Render()
    {
        NoticeBoard board = _noticeManager.Board;

        // 한 번도 받지 못했으면 받는 중인지, 실패했는지 알린다.
        if (!board.HasLoaded)
        {
            ClearItems();
            ShowMessage(_noticeManager.LastLoadFailed && !_noticeManager.IsLoading ? LoadFailedMessage : LoadingMessage);
            return;
        }

        // 같은 목록이면 다시 만들지 않는다.
        if (ReferenceEquals(_renderedNotices, board.Notices))
        {
            return;
        }

        ClearItems();
        _renderedNotices = board.Notices;

        if (board.Notices.Count == 0)
        {
            ShowMessage(EmptyMessage);
            return;
        }

        // 공지를 한 줄씩 만들고 맨 위부터 보이게 한다.
        _errorText.gameObject.SetActive(false);
        foreach (Notice notice in board.Notices)
        {
            UI_NoticeItem item = Instantiate(_itemPrefab, _content);
            item.Bind(notice, OnItemClicked);
            _items.Add(item);
        }

        _content.anchoredPosition = Vector2.zero;
    }

    private void OnItemClicked(Notice notice)
    {
        // 목록을 숨기고 상세를 연다. 「목록으로」를 누르면 목록을 다시 보인다.
        gameObject.SetActive(false);
        _detailPopup.Open(notice, () => gameObject.SetActive(true));
    }

    private void ShowMessage(string message)
    {
        _errorText.gameObject.SetActive(true);
        _errorText.text = message;
    }

    private void ClearItems()
    {
        foreach (UI_NoticeItem item in _items)
        {
            if (item != null)
            {
                Destroy(item.gameObject);
            }
        }

        _items.Clear();
        _renderedNotices = null;
    }
}
