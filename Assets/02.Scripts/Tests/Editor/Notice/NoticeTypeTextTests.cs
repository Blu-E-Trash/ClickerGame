using NUnit.Framework;

// 서버의 공지 종류 글자를 NoticeType과 태그 글자로 바꾸는 규칙을 확인하는 테스트.
public class NoticeTypeTextTests
{
    [TestCase("Notice", NoticeType.Notice)]
    [TestCase("Event", NoticeType.Event)]
    [TestCase("Update", NoticeType.Update)]
    public void 서버의_종류_글자를_NoticeType으로_바꾼다(string text, NoticeType expected)
    {
        Assert.AreEqual(expected, NoticeTypeText.Parse(text));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("event")]
    [TestCase("Maintenance")]
    public void 모르는_종류는_일반_공지로_본다(string text)
    {
        Assert.AreEqual(NoticeType.Notice, NoticeTypeText.Parse(text));
    }

    [TestCase(NoticeType.Notice, "공지")]
    [TestCase(NoticeType.Event, "이벤트")]
    [TestCase(NoticeType.Update, "업데이트")]
    public void 태그에_한국어_글자를_적는다(NoticeType type, string expected)
    {
        Assert.AreEqual(expected, NoticeTypeText.ToLabel(type));
    }
}
