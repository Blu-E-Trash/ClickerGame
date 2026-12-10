using System;
using System.Collections;

// 출석 보상 표를 받아 오는 곳의 약속. 지금은 서버의 CSV이고, 어디서 어떻게 받는지는 구현이 정한다.
public interface IAttendanceRewardTableSource
{
    // 코루틴으로 표를 받아, 성공하면 표를, 실패하면 이유를 콜백으로 넘긴다.
    IEnumerator Load(Action<AttendanceRewardTable> onLoaded, Action<string> onFailed);
}
