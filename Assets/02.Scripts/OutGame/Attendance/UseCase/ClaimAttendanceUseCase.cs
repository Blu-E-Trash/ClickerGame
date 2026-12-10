// 오늘 출석 보상을 받는 일을 맡는 유스케이스 클래스. 출석 기록과 보상 지급을 잇는다.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 보상 표를 받았고 오늘 받을 수 있을 때만 실행할 수 있다.
        AttendanceManager attendance = AttendanceManager.Instance;
        return attendance.IsRewardTableReady && attendance.CanClaim;
    }

    public bool Execute()
    {
        // 받을 수 없으면 아무것도 하지 않는다.
        if (!CanExecute())
        {
            return false;
        }

        // 기록하면 오늘 받을 칸이 바뀌므로, 기록하기 전에 오늘 칸의 보상을 먼저 읽어 둔다.
        AttendanceManager attendance = AttendanceManager.Instance;
        Currency reward = attendance.GetReward(attendance.ClaimableDay.Value);

        // 출석을 먼저 기록해 중복 지급을 막는다.
        if (!attendance.TryClaim())
        {
            return false;
        }

        // 읽어 둔 보상을 지급한다.
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
