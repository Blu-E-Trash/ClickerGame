using System;
using System.Collections.Generic;

// 출석 보상표 전체. 서버가 {"rewards": [...]}로 보낸 목록이 담긴다.
// 게임 본편의 AttendanceRewardTable과 이름이 겹치지 않도록 DtoList로 지었다.
[Serializable]
public class AttendanceRewardDtoList
{
    public List<AttendanceRewardDto> rewards;
}
