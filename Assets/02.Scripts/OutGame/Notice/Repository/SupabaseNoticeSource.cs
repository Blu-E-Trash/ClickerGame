using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;

// Supabase notices 테이블에서 공지를 바로 받아 최신순으로 돌려주는 곳(2-Tier).
public static class SupabaseNoticeSource
{
    // 받지 못하면 예외를 던진다. 부르는 쪽이 「공지를 불러오지 못했습니다.」를 보인다.
    public static async UniTask<List<Notice>> LoadAsync()
    {
        List<NoticeDto> rows = await SupabaseApi.GetAllAsync<NoticeDto>();

        // 최신 공지가 위에 오게 올린 시각, 같으면 번호가 큰 순서로 놓는다.
        return rows
            .Select(row => row.ToNotice())
            .OrderByDescending(notice => notice.CreatedAt ?? System.DateTime.MinValue)
            .ThenByDescending(notice => notice.Id)
            .ToList();
    }
}
