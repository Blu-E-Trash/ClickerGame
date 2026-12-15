using UnityEngine;

// 이메일과 비밀번호를 JSON 본문에 담아 POST로 보내는 연습 스크립트.
public class AccountRequestPractice : MonoBehaviour
{
    // /auth/register(가입) 또는 /auth/login(로그인).
    [SerializeField] private string _path = "/auth/register";
    [SerializeField] private string _email = "frog@example.com";
    [SerializeField] private string _password = "Frog1234!";

    private async void Start()
    {
        // 객체를 JSON 글자로 바꿔 본문에 담아 보낸다.
        string json = JsonUtility.ToJson(new AccountRequest(_email, _password));
        ServerResponse response = await ServerApi.PostAsync(_path, json, destroyCancellationToken);

        // 상태 코드와 서버의 답을 찍는다.
        Debug.Log($"{_path} → {response.StatusCode}: {response.Body}");
    }
}
