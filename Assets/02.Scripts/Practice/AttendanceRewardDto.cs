using System;

// 서버가 JSON으로 보낸 출석 보상 하나. 필드 이름을 JSON 키와 같게 짓는다.
// 게임 본편의 AttendanceReward와 이름이 겹치지 않도록 Dto를 붙였다.
[Serializable]
public class AttendanceRewardDto
{
    public int day;
    public string type;
    public int amount;
}
