using System;
using NUnit.Framework;

// 출석 수령 규칙(이슈 2)과 여러 날에 걸친 연속 출석(이슈 3)을 확인하는 테스트.
public class AttendanceClaimTests
{
    private static readonly DateTime Today = new DateTime(2026, 3, 10);
    private static readonly DateTime Yesterday = Today.AddDays(-1);

    [Test]
    public void 처음_출석에서_수령하면_1칸이고_날짜는_오늘이다()
    {
        // 준비: 0칸, 날짜 없음.
        Attendance attendance = new Attendance();

        // 실행: 오늘 수령한다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 1칸, 오늘, 더 받을 수 없다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void 오늘_이미_받았으면_수령이_거부되고_상태는_그대로다()
    {
        // 준비: 3칸, 오늘 받음.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 다시 수령한다.
        bool claimed = attendance.TryClaim(Today.AddHours(20));

        // 확인: 거부되고 그대로다.
        Assert.That(claimed, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 어제_받았으면_수령해서_다음_칸이_된다()
    {
        // 준비: 3칸, 어제 받음.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 수령한다.
        attendance.TryClaim(Today);

        // 확인: 4칸이다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
    }

    [Test]
    public void 이틀_전에_받았으면_수령해서_1칸이_된다()
    {
        // 준비: 3칸, 이틀 전 받음.
        Attendance attendance = new Attendance(3, Today.AddDays(-2));

        // 실행: 수령한다.
        attendance.TryClaim(Today);

        // 확인: 끊겨서 1칸이다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 일곱_칸을_어제_받았으면_수령해서_1칸이_된다()
    {
        // 준비: 7칸, 어제 받음.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 수령한다.
        attendance.TryClaim(Today);

        // 확인: 새 바퀴의 1칸이다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 수령할_보상은_수령_전_오늘_받을_칸의_보상이다()
    {
        // 준비: 3칸, 어제 받음. 정상 보상 표.
        Attendance attendance = new Attendance(3, Yesterday);
        int day = attendance.GetClaimableDay(Today).Value;

        // 실행: 수령한다.
        attendance.TryClaim(Today);

        // 확인: 수령 전에 읽은 칸은 4일차이고, 수령 뒤에는 받을 칸이 없다.
        Assert.That(day, Is.EqualTo(4));
        Assert.That(attendance.GetClaimableDay(Today), Is.Null);
    }

    [Test]
    public void 다음_날에는_다음_칸을_받는다()
    {
        // 준비: 1칸, 어제 받음.
        Attendance attendance = new Attendance(1, Yesterday);

        // 실행 · 확인: 오늘 받을 칸은 2이고, 수령하면 2칸이다.
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(2));
        attendance.TryClaim(Today);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void 자정에_받으면_그날_23시59분59초에는_받을_수_없다()
    {
        // 준비: 오늘 0시에 수령한다.
        Attendance attendance = new Attendance();
        attendance.TryClaim(Today);

        // 실행 · 확인: 그날 끝까지는 받을 수 없다.
        Assert.That(attendance.CanClaim(Today.AddDays(1).AddSeconds(-1)), Is.False);
    }

    [Test]
    public void 자정에_받으면_다음_날_0시에는_받을_수_있다()
    {
        // 준비: 오늘 0시에 수령한다.
        Attendance attendance = new Attendance();
        attendance.TryClaim(Today);

        // 실행 · 확인: 다음 날 0시에는 받을 수 있다.
        Assert.That(attendance.CanClaim(Today.AddDays(1)), Is.True);
    }

    [Test]
    public void 여섯_칸을_어제_받았으면_수령해서_7칸_모두_체크다()
    {
        // 준비: 6칸, 어제 받음.
        Attendance attendance = new Attendance(6, Yesterday);

        // 실행: 7일차를 수령한다.
        attendance.TryClaim(Today);

        // 확인: 7칸, 체크 7, 더 받을 수 없다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(7));
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void 여섯_칸을_이틀_전에_받았으면_7일차를_놓치고_1일차다()
    {
        // 준비: 6칸, 이틀 전 받음.
        Attendance attendance = new Attendance(6, Today.AddDays(-2));

        // 실행 · 확인: 1일차다.
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(1));
    }

    [Test]
    public void 일주일을_매일_받으면_7칸이고_다음_날_새_바퀴다()
    {
        // 준비: 처음 출석.
        Attendance attendance = new Attendance();

        // 실행: 7일 동안 매일 수령한다.
        for (int i = 0; i < Attendance.DayCount; i++)
        {
            Assert.That(attendance.GetClaimableDay(Today.AddDays(i)), Is.EqualTo(i + 1));
            attendance.TryClaim(Today.AddDays(i));
        }

        // 확인: 7칸이고, 다음 날은 체크 0, 1일차다.
        DateTime nextDay = Today.AddDays(Attendance.DayCount);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
        Assert.That(attendance.GetCheckedCount(nextDay), Is.EqualTo(0));
        Assert.That(attendance.GetClaimableDay(nextDay), Is.EqualTo(1));
    }
}
