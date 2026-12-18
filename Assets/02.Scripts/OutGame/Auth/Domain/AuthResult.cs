// 가입이나 로그인이 성공했는지와, 실패했다면 그 이유를 담는 결과.
// 서버 로그인에 성공하면 서버가 돌려준 이메일과 액세스 토큰도 담는다.
public class AuthResult
{
    public bool IsSuccess { get; }

    // 성공이면 null이다.
    public AuthFailReason? FailReason { get; }

    // 로그인한 계정의 이메일. 실패하면 null이다.
    public string Email { get; }

    // 서버가 발급한 액세스 토큰. 서버 요청에 담아 누구인지 알린다. 실패하거나 기기 안 로그인이면 null이다.
    public string AccessToken { get; }

    public AuthResult(bool isSuccess, AuthFailReason? failReason, string email = null, string accessToken = null)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
        Email = email;
        AccessToken = accessToken;
    }
}
