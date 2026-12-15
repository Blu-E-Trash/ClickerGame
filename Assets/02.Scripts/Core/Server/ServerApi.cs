using System.Collections.Generic;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버에 요청을 보내고 응답을 돌려주는 정적 클래스. 서버를 부르는 코드는 모두 이곳을 거친다.
public static class ServerApi
{
    // 내 컴퓨터에서 켠 게임 서버의 주소.
    private const string BaseUrl = "http://127.0.0.1:8000";

    // 응답을 기다리는 최대 시간(초). 지나면 서버에 닿지 못한 것으로 본다.
    private const int TimeoutSeconds = 10;

    // 본문이 JSON이라는 표시.
    private const string JsonContentType = "application/json";

    // GetAsync("/tables/attendance_reward")처럼 경로만 보내는 GET 요청.
    // cancellationToken이 취소되면(예: 부른 오브젝트가 사라지면) 기다리기를 멈추고 OperationCanceledException을 던진다.
    public static UniTask<ServerResponse> GetAsync(string path, CancellationToken cancellationToken = default)
    {
        // 주소로 GET 요청을 만들어 보낸다.
        return SendAsync(UnityWebRequest.Get(BaseUrl + path), path, cancellationToken);
    }

    // GetAsync("/calc/add", parameters) → /calc/add?a=1&b=2처럼 쿼리 매개변수를 붙여 보내는 GET 요청.
    public static UniTask<ServerResponse> GetAsync(string path, Dictionary<string, string> parameters, CancellationToken cancellationToken = default)
    {
        // 경로 뒤에 이름=값을 붙인다. 첫 값 앞에는 ?, 그다음부터는 &로 잇는다.
        StringBuilder builder = new StringBuilder(path);
        foreach (KeyValuePair<string, string> pair in parameters)
        {
            builder.Append(builder.ToString().Contains("?") ? '&' : '?');

            // 공백이나 & 같은 글자도 주소에 넣을 수 있게 바꾼다.
            builder.Append(UnityWebRequest.EscapeURL(pair.Key));
            builder.Append('=');
            builder.Append(UnityWebRequest.EscapeURL(pair.Value));
        }

        // 완성한 경로로 위의 GetAsync를 부른다. 요청은 한 번만 나간다.
        return GetAsync(builder.ToString(), cancellationToken);
    }

    // JSON 본문을 실어 POST 요청을 보낸다. PostAsync("/auth/register", json)처럼 부른다.
    public static UniTask<ServerResponse> PostAsync(string path, string json, CancellationToken cancellationToken = default)
    {
        // 셋째 값으로 본문이 JSON이라고 알린다.
        return SendAsync(UnityWebRequest.Post(BaseUrl + path, json, JsonContentType), path, cancellationToken);
    }

    // 만든 요청을 보내고, 답이 오면 상태 코드와 본문을 돌려준다. 실패해도 상태 코드와 본문을 돌려준다.
    private static async UniTask<ServerResponse> SendAsync(UnityWebRequest request, string path, CancellationToken cancellationToken)
    {
        // using이 끝나면 요청이 잡고 있던 메모리를 돌려준다.
        using (request)
        {
            request.timeout = TimeoutSeconds;

            try
            {
                // 요청을 보내고 답이 올 때까지 기다린다. 그동안 게임은 멈추지 않는다.
                await request.SendWebRequest().WithCancellation(cancellationToken);
            }
            catch (UnityWebRequestException exception)
            {
                // 실패 상태 코드(404 등)를 받거나 서버에 닿지 못하면 예외가 난다.
                // 어느 쪽인지는 돌려주는 상태 코드로 가른다. 서버에 닿지 못했으면 0이다.
                Debug.LogWarning($"서버 요청에 실패했습니다: {request.method} {path}, {exception.ResponseCode}, {exception.Error}");
            }

            // 상태 코드와 본문을 돌려준다.
            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}
