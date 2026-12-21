using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 하나의 상세 창. 태그, 날짜, 제목, 내용을 보이고 「목록으로」를 누르면 목록으로 돌아간다.
public class UI_NoticeDetailPopup : MonoBehaviour
{
    [SerializeField] private Image _tagImage;
    [SerializeField] private TMP_Text _tagText;
    [SerializeField] private TMP_Text _dateText;
    [SerializeField] private TMP_Text _subjectText;
    [SerializeField] private TMP_Text _bodyText;
    [SerializeField] private ScrollRect _bodyScroll;
    [SerializeField] private Button _listButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_NoticeTagStyle _tagStyle;

    // 「목록으로」를 누르면 부를 곳. 목록 창이 정한다.
    private Action _onBackToList;

    private void Awake()
    {
        _listButton.onClick.AddListener(OnListClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        _listButton.onClick.RemoveListener(OnListClicked);
        _closeButton.onClick.RemoveListener(Close);
    }

    // 공지 하나를 그려 창을 연다.
    public void Open(Notice notice, Action onBackToList)
    {
        _onBackToList = onBackToList;

        _tagImage.sprite = _tagStyle.GetSprite(notice.Type);
        _tagText.text = NoticeTypeText.ToLabel(notice.Type);
        _dateText.text = notice.CreatedAt.HasValue ? notice.CreatedAt.Value.ToLocalTime().ToString("yyyy.MM.dd") : string.Empty;
        _subjectText.text = notice.Title;
        _bodyText.text = notice.Description;

        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        // 긴 내용은 맨 위부터 보이게 한다.
        if (_bodyScroll != null)
        {
            _bodyScroll.verticalNormalizedPosition = 1f;
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    private void OnListClicked()
    {
        // 상세 창을 닫고 목록을 다시 보인다.
        Close();
        _onBackToList?.Invoke();
    }
}
