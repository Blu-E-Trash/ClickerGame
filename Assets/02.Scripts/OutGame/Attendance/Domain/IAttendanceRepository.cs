// 출석 상태를 저장하고 불러오는 저장소 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface IAttendanceRepository
{
    // 저장된 출석 상태를 돌려준다. 값이 없거나 깨졌으면 0칸, 날짜 없음이다.
    Attendance Load();

    // 출석 상태(받은 칸 수, 마지막 수령 날짜)를 저장한다.
    void Save(IReadOnlyAttendance attendance);
}
