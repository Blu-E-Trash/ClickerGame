using System;
using System.Collections;
using UnityEngine.Networking;

// 게임 서버의 GET /tables/attendance에서 출석 보상 CSV를 받아 보상 표로 바꾸는 클래스.
public class ServerAttendanceRewardTableSource : IAttendanceRewardTableSource
{
    // 응답을 기다리는 최대 시간(초).
    private const int TimeoutSeconds = 10;

    private readonly string _url;

    public ServerAttendanceRewardTableSource(string url)
    {
        // 주소가 없으면 요청을 보낼 수 없다.
        if (string.IsNullOrEmpty(url))
        {
            throw new ArgumentException("출석 보상 표 주소가 비어 있습니다.", nameof(url));
        }

        // 요청을 보낼 주소를 기억한다.
        _url = url;
    }

    public IEnumerator Load(Action<AttendanceRewardTable> onLoaded, Action<string> onFailed)
    {
        // 주소로 GET 요청을 보내고 응답을 기다린다.
        using UnityWebRequest request = UnityWebRequest.Get(_url);
        request.timeout = TimeoutSeconds;
        yield return request.SendWebRequest();

        // 서버에 닿지 못했거나 서버가 실패로 답했으면 이유를 넘긴다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            onFailed($"출석 보상 표를 받지 못했습니다({_url}): {request.result}, {request.error}");
            yield break;
        }

        // 받은 CSV를 보상 표로 바꾼다. 읽지 못하거나 규칙에 어긋나면 이유를 넘긴다.
        if (!AttendanceRewardCsvParser.TryParse(request.downloadHandler.text, out AttendanceRewardTable table, out string error))
        {
            onFailed(error);
            yield break;
        }

        // 받은 표를 넘긴다.
        onLoaded(table);
    }
}
