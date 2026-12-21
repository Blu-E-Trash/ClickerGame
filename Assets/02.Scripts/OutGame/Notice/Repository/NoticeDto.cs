using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase notices 테이블의 한 행. 괄호 안에 열 이름을 적고, 속성 이름은 C# 방식으로 짓는다.
[Table("notices")]
public class NoticeDto : BaseModel
{
    [PrimaryKey("id")]
    public long Id { get; set; }

    [Column("title")]
    public string Title { get; set; }

    // Notice, Event, Update 가운데 하나.
    [Column("type")]
    public string Type { get; set; }

    [Column("description")]
    public string Description { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    // 게임에서 쓰는 Notice로 바꾼다.
    public Notice ToNotice()
    {
        return new Notice(Id, NoticeTypeText.Parse(Type), Title, Description, CreatedAt);
    }
}
