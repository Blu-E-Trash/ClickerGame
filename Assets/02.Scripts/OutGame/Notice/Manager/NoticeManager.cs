using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 중에 정한 주기마다 Supabase에서 공지를 받아 두고, 본 공지 번호를 계정별로 기억하는 싱글톤 클래스.
// 받기에 실패하면 이전 목록을 그대로 두고 다음 주기에 다시 받는다.
public class NoticeManager : SingletonBehaviour<NoticeManager>
{
    private const string LastSeenKeyPrefix = "Notice.LastSeenId.";

    [Tooltip("공지를 다시 받는 주기(분).")]
    [Min(1f)]
    [SerializeField] private float _refreshIntervalMinutes = 5f;

    // 받아 둔 공지와 본 번호.
    public NoticeBoard Board { get; private set; }

    // 지금 받는 중인지.
    public bool IsLoading { get; private set; }

    // 마지막으로 받기에 실패했는지. 한 번도 받지 못한 채 실패하면 창에 실패 안내를 보인다.
    public bool LastLoadFailed { get; private set; }

    // 목록이나 본 번호가 바뀌면 불린다. 받기에 실패해도 불린다.
    public event Action OnNoticesChanged;

    // 공지 매니저가 없으면 만들어 돌려준다. 공지 버튼이 부르므로 씬에 따로 놓지 않아도 된다.
    public static NoticeManager EnsureExists()
    {
        if (Instance != null)
        {
            return Instance;
        }

        return new GameObject(nameof(NoticeManager)).AddComponent<NoticeManager>();
    }

    protected override void OnAwake()
    {
        // 이 계정이 지난번까지 본 번호를 읽고, 주기적으로 받기 시작한다.
        Board = new NoticeBoard(LoadLastSeenId());
        RefreshLoopAsync(destroyCancellationToken).Forget();
    }

    // 지금 바로 한 번 받는다. 이미 받는 중이면 아무것도 하지 않는다.
    public void RequestRefresh()
    {
        RefreshAsync().Forget();
    }

    // 받아 둔 공지를 모두 본 것으로 하고 기억한다.
    public void MarkAllSeen()
    {
        if (!Board.MarkAllSeen())
        {
            return;
        }

        PlayerPrefs.SetString(LastSeenKey(), Board.LastSeenId.ToString());
        PlayerPrefs.Save();
        OnNoticesChanged?.Invoke();
    }

    private async UniTaskVoid RefreshLoopAsync(CancellationToken cancellationToken)
    {
        // 처음 한 번 받고, 정한 주기마다 다시 받는다. 게임 시간이 멈춰도 실제 시간으로 센다.
        while (!cancellationToken.IsCancellationRequested)
        {
            await RefreshAsync();
            await UniTask.Delay(TimeSpan.FromMinutes(_refreshIntervalMinutes), ignoreTimeScale: true, cancellationToken: cancellationToken);
        }
    }

    private async UniTask RefreshAsync()
    {
        if (IsLoading)
        {
            return;
        }

        IsLoading = true;
        try
        {
            List<Notice> notices = await SupabaseNoticeSource.LoadAsync();
            Board.Replace(notices);
            LastLoadFailed = false;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            // .env가 없거나, 인터넷이 끊겼거나, Supabase가 거절하면 여기로 온다. 이전 목록은 그대로 둔다.
            LastLoadFailed = true;
            Debug.LogWarning($"공지를 불러오지 못했습니다: {exception.Message}");
        }
        finally
        {
            IsLoading = false;
        }

        // 기다리는 사이 매니저가 사라졌으면 알리지 않는다.
        if (this != null)
        {
            OnNoticesChanged?.Invoke();
        }
    }

    private long LoadLastSeenId()
    {
        return long.TryParse(PlayerPrefs.GetString(LastSeenKey(), "0"), out long id) ? id : 0;
    }

    private static string LastSeenKey()
    {
        // 계정마다 따로 기억한다. 로그인 전이면 guest로 둔다.
        AccountManager account = AccountManager.Instance;
        string email = account != null && !string.IsNullOrEmpty(account.Email) ? account.Email : "guest";
        return LastSeenKeyPrefix + email;
    }
}
