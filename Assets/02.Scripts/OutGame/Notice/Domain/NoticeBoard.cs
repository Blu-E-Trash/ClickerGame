using System;
using System.Collections.Generic;
using System.Linq;

// 받아 둔 공지 목록과 「어디까지 봤는지」를 들고, 새 공지가 있는지 정하는 게시판. Unity 없이 테스트한다.
public class NoticeBoard
{
    private List<Notice> _notices = new List<Notice>();

    // 받아 둔 공지(최신순). 한 번도 받지 못했으면 비어 있다.
    public IReadOnlyList<Notice> Notices => _notices;

    // 한 번이라도 받았는지.
    public bool HasLoaded { get; private set; }

    // 플레이어가 마지막으로 본 공지 가운데 가장 큰 번호.
    public long LastSeenId { get; private set; }

    // 받아 둔 공지 가운데 가장 큰 번호. 없으면 0이다.
    public long LatestId => _notices.Count == 0 ? 0 : _notices.Max(notice => notice.Id);

    // 아직 보지 않은 공지가 있는지. 빨간 점을 켤지 정한다.
    public bool HasUnread => LatestId > LastSeenId;

    public NoticeBoard(long lastSeenId)
    {
        LastSeenId = Math.Max(0, lastSeenId);
    }

    // 새로 받은 공지로 바꾼다. 목록은 받은 순서(최신순)를 그대로 둔다.
    public void Replace(IEnumerable<Notice> notices)
    {
        if (notices == null)
        {
            throw new ArgumentNullException(nameof(notices));
        }

        _notices = notices.Where(notice => notice != null).ToList();
        HasLoaded = true;
    }

    // 지금 받아 둔 공지를 모두 본 것으로 한다. 본 번호가 바뀌었으면 true를 돌려준다.
    public bool MarkAllSeen()
    {
        if (LatestId <= LastSeenId)
        {
            return false;
        }

        LastSeenId = LatestId;
        return true;
    }
}
