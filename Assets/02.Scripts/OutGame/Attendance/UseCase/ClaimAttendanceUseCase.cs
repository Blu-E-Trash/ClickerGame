// 오늘 출석 보상을 받는 일을 맡는 유스케이스 클래스. 수령(Execute)은 이슈 2에서 더한다.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 오늘 받을 수 있을 때만 실행할 수 있다.
        return AttendanceManager.Instance.CanClaim;
    }
}
