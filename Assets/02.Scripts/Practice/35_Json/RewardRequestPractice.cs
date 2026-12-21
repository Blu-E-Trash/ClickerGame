using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 서버에서 출석 보상표를 JSON으로 받아 C# 객체로 읽는 연습 스크립트.
public class RewardRequestPractice : MonoBehaviour
{
    [SerializeField] private string _url = "http://127.0.0.1:8000/tables/attendance_reward";

    private async void Start()
    {
        // 주소로 GET 요청을 만든다.
        using UnityWebRequest request = UnityWebRequest.Get(_url);

        try
        {
            // 요청을 보내고 응답이 올 때까지 기다린다.
            await request.SendWebRequest();
        }
        catch (UnityWebRequestException)
        {
            // 실패했으면 상태 코드와 서버가 보낸 본문을 남기고 끝낸다.
            Debug.LogError($"보상표를 받지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            return;
        }

        // 받은 JSON을 C# 객체로 바꾼다.
        AttendanceRewardDtoList table = JsonUtility.FromJson<AttendanceRewardDtoList>(request.downloadHandler.text);

        // 칸의 순서가 아니라 이름으로 값을 꺼낸다.
        foreach (AttendanceRewardDto reward in table.rewards)
        {
            Debug.Log($"{reward.day}일차 보상: {reward.type} {reward.amount}");
        }
    }
}
