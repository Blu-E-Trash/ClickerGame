using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록의 한 줄. 종류 태그, 제목, 내용 첫 부분을 보이고, 누르면 상세를 연다.
public class UI_NoticeItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _tagImage;
    [SerializeField] private TMP_Text _typeText;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _descriptionText;

    // 읽음 표시는 아직 쓰지 않아 꺼 둔다.
    [SerializeField] private GameObject _unreadDot;

    [SerializeField] private UI_NoticeTagStyle _tagStyle;

    private Notice _notice;
    private Action<Notice> _onClicked;

    private void Awake()
    {
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(OnButtonClicked);
    }

    // 공지 하나를 그리고, 눌렀을 때 부를 곳을 정한다.
    public void Bind(Notice notice, Action<Notice> onClicked)
    {
        _notice = notice;
        _onClicked = onClicked;

        // 종류에 따라 태그 그림과 글자를 바꾼다.
        _tagImage.sprite = _tagStyle.GetSprite(notice.Type);
        _typeText.text = NoticeTypeText.ToLabel(notice.Type);
        _titleText.text = notice.Title;
        _descriptionText.text = notice.Description;

        if (_unreadDot != null)
        {
            _unreadDot.SetActive(false);
        }
    }

    private void OnButtonClicked()
    {
        _onClicked?.Invoke(_notice);
    }
}
