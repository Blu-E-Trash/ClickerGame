using System;

// 서버의 로그인 응답. 필드 이름을 JSON 키와 같게 짓는다.
[Serializable]
public class LoginResponse
{
    public string email;
    public string access_token;
}
