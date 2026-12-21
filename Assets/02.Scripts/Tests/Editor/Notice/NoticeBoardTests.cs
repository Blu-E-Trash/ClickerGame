using System;
using System.Collections.Generic;
using NUnit.Framework;

// 받아 둔 공지와 「새 공지 있음(빨간 점)」 규칙을 확인하는 테스트.
public class NoticeBoardTests
{
    [Test]
    public void 처음에는_받은_공지가_없고_새_공지도_없다()
    {
        NoticeBoard board = new NoticeBoard(0);

        Assert.IsFalse(board.HasLoaded);
        Assert.AreEqual(0, board.Notices.Count);
        Assert.IsFalse(board.HasUnread);
    }

    [Test]
    public void 처음_보는_플레이어는_받은_공지가_모두_새_공지다()
    {
        NoticeBoard board = new NoticeBoard(0);
        board.Replace(Notices(3, 2, 1));

        Assert.IsTrue(board.HasLoaded);
        Assert.AreEqual(3, board.LatestId);
        Assert.IsTrue(board.HasUnread);
    }

    [Test]
    public void 모두_보면_새_공지가_없어진다()
    {
        NoticeBoard board = new NoticeBoard(0);
        board.Replace(Notices(3, 2, 1));

        Assert.IsTrue(board.MarkAllSeen());
        Assert.AreEqual(3, board.LastSeenId);
        Assert.IsFalse(board.HasUnread);
    }

    [Test]
    public void 이미_다_봤으면_다시_보아도_바뀌지_않는다()
    {
        NoticeBoard board = new NoticeBoard(3);
        board.Replace(Notices(3, 2, 1));

        Assert.IsFalse(board.HasUnread);
        Assert.IsFalse(board.MarkAllSeen());
    }

    [Test]
    public void 다음_주기에_더_큰_번호가_오면_새_공지가_생긴다()
    {
        NoticeBoard board = new NoticeBoard(3);
        board.Replace(Notices(3, 2, 1));
        Assert.IsFalse(board.HasUnread);

        board.Replace(Notices(4, 3, 2, 1));

        Assert.IsTrue(board.HasUnread);
    }

    [Test]
    public void 공지가_지워져도_본_번호는_줄지_않는다()
    {
        NoticeBoard board = new NoticeBoard(3);
        board.Replace(Notices(2, 1));

        Assert.IsFalse(board.HasUnread);
        Assert.IsFalse(board.MarkAllSeen());
        Assert.AreEqual(3, board.LastSeenId);
    }

    [Test]
    public void 받은_순서를_그대로_둔다()
    {
        NoticeBoard board = new NoticeBoard(0);
        board.Replace(Notices(3, 1, 2));

        Assert.AreEqual(new long[] { 3, 1, 2 }, new[] { board.Notices[0].Id, board.Notices[1].Id, board.Notices[2].Id });
    }

    [Test]
    public void 빈_줄은_빼고_목록이_없으면_받지_않는다()
    {
        NoticeBoard board = new NoticeBoard(0);
        board.Replace(new List<Notice> { Notice(1), null });

        Assert.AreEqual(1, board.Notices.Count);
        Assert.Throws<ArgumentNullException>(() => board.Replace(null));
    }

    [Test]
    public void 음수로_기억된_번호는_0으로_본다()
    {
        Assert.AreEqual(0, new NoticeBoard(-5).LastSeenId);
    }

    private static List<Notice> Notices(params long[] ids)
    {
        List<Notice> notices = new List<Notice>();
        foreach (long id in ids)
        {
            notices.Add(Notice(id));
        }

        return notices;
    }

    private static Notice Notice(long id)
    {
        return new Notice(id, NoticeType.Notice, $"공지 {id}", string.Empty, null);
    }
}
