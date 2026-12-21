using System;
using UnityEngine;

// 공지 종류마다 쓸 태그 그림 세 장. 목록 한 줄과 상세 창이 함께 쓴다.
[Serializable]
public class UI_NoticeTagStyle
{
    [SerializeField] private Sprite _noticeSprite;
    [SerializeField] private Sprite _eventSprite;
    [SerializeField] private Sprite _updateSprite;

    public Sprite GetSprite(NoticeType type)
    {
        switch (type)
        {
            case NoticeType.Event:
                return _eventSprite;
            case NoticeType.Update:
                return _updateSprite;
            default:
                return _noticeSprite;
        }
    }
}
