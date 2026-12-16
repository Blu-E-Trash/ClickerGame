// 게임 서버가 돌려준 상태 코드와 본문을 담는 클래스.
public class ServerResponse
{
    // HTTP 상태 코드. 서버에 닿지 못했으면 0이다.
    public long StatusCode { get; }

    // 응답 본문(JSON 글자).
    public string Body { get; }

    // 200번대면 성공이다.
    public bool IsSuccess => StatusCode >= 200 && StatusCode < 300;

    // 서버에 닿지 못했는지. 서버가 꺼져 있거나 시간이 지나면 true다.
    public bool IsUnreachable => StatusCode == 0;

    // 잠시 뒤 다시 보내면 될 수도 있는 실패인지. 닿지 못함(0), 시간 초과(408), 너무 잦은 요청(429), 서버 오류(500번대)다.
    public bool IsRetryable => IsUnreachable || StatusCode == 408 || StatusCode == 429 || StatusCode >= 500;

    public ServerResponse(long statusCode, string body)
    {
        StatusCode = statusCode;
        Body = body;
    }
}
