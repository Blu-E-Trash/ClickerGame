using System;

// 게임에 보여 줄 공지 하나. 서버 라이브러리와 상관없는 일반 클래스다.
public class Notice
{
    public long Id { get; }

    public NoticeType Type { get; }

    public string Title { get; }

    public string Description { get; }

    // 공지를 올린 시각. 모르면 null이다.
    public DateTime? CreatedAt { get; }

    public Notice(long id, NoticeType type, string title, string description, DateTime? createdAt)
    {
        Id = id;
        Type = type;
        Title = title ?? string.Empty;
        Description = description ?? string.Empty;
        CreatedAt = createdAt;
    }
}
