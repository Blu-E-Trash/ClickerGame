// 공지 종류를 글자와 오가게 바꾸는 곳.
public static class NoticeTypeText
{
    // 서버의 type 글자(Notice, Event, Update)를 NoticeType으로 바꾼다. 모르는 이름이면 일반 공지로 본다.
    public static NoticeType Parse(string text)
    {
        switch (text)
        {
            case "Event":
                return NoticeType.Event;
            case "Update":
                return NoticeType.Update;
            default:
                return NoticeType.Notice;
        }
    }

    // 태그에 적을 한국어 글자.
    public static string ToLabel(NoticeType type)
    {
        switch (type)
        {
            case NoticeType.Event:
                return "이벤트";
            case NoticeType.Update:
                return "업데이트";
            default:
                return "공지";
        }
    }
}
