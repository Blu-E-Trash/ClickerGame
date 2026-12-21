using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지사항 목록 창. 열 때마다 Supabase에서 공지를 받아 한 줄씩 보이고, 받지 못하면 안내 글을 보인다.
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

    // 여러 번 열어도 마지막 불러오기 결과만 그리도록 센다.
    private int _loadVersion;

    private void Awake()
    {
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        _closeButton.onClick.RemoveListener(Close);
    }

    // 창을 열고 공지를 새로 받는다.
    public void Open()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        LoadAsync().Forget();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        if (_detailPopup != null)
        {
            _detailPopup.Close();
        }
    }

    private async UniTaskVoid LoadAsync()
    {
        int version = ++_loadVersion;

        // 앞 목록을 지우고 불러오는 중이라고 알린다.
        ClearItems();
        ShowMessage(LoadingMessage);

        List<Notice> notices;
        try
        {
            notices = await SupabaseNoticeSource.LoadAsync();
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception exception)
        {
            // .env가 없거나, 인터넷이 끊겼거나, Supabase가 거절하면 여기로 온다.
            Debug.LogWarning($"공지를 불러오지 못했습니다: {exception.Message}");
            if (this != null && version == _loadVersion)
            {
                ShowMessage(LoadFailedMessage);
            }

            return;
        }

        // 기다리는 사이 창이 사라졌거나 다시 열렸으면 그리지 않는다.
        if (this == null || version != _loadVersion)
        {
            return;
        }

        if (notices.Count == 0)
        {
            ShowMessage(EmptyMessage);
            return;
        }

        // 공지를 한 줄씩 만든다.
        _errorText.gameObject.SetActive(false);
        foreach (Notice notice in notices)
        {
            UI_NoticeItem item = Instantiate(_itemPrefab, _content);
            item.Bind(notice, OnItemClicked);
            _items.Add(item);
        }

        // 맨 위부터 보이게 한다.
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
    }
}
