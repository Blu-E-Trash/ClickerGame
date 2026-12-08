using System;
using NUnit.Framework;

// 출석 엔티티의 읽기 규칙(받을 수 있는가, 오늘 받을 칸, 체크 칸 수)을 확인하는 테스트.
public class AttendanceTests
{
    private static readonly DateTime Today = new DateTime(2026, 3, 10);
    private static readonly DateTime Yesterday = Today.AddDays(-1);
    private static readonly DateTime TwoDaysAgo = Today.AddDays(-2);
    private static readonly DateTime Tomorrow = Today.AddDays(1);

    [Test]
    public void 생성자_3칸과_어제로_만들면_값이_그대로다()
    {
        // 준비 · 실행: 3칸, 어제로 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 확인: 받은 칸 수와 날짜가 그대로다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Yesterday));
    }

    [Test]
    public void 처음_출석이면_받을_수_있다()
    {
        // 준비: 0칸, 날짜 없음.
        Attendance attendance = new Attendance();

        // 실행 · 확인: 받을 수 있다.
        Assert.That(attendance.CanClaim(Today), Is.True);
    }

    [Test]
    public void 처음_출석이면_오늘_받을_칸은_1이다()
    {
        // 준비: 0칸, 날짜 없음.
        Attendance attendance = new Attendance();

        // 실행 · 확인: 1일차다.
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(1));
    }

    [Test]
    public void 처음_출석이면_체크_칸은_0이다()
    {
        // 준비: 0칸, 날짜 없음.
        Attendance attendance = new Attendance();

        // 실행 · 확인: 체크가 없다.
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(0));
    }

    [Test]
    public void 오늘_받았으면_받을_수_없다()
    {
        // 준비: 3칸, 오늘 받음.
        Attendance attendance = new Attendance(3, Today);

        // 실행 · 확인: 받을 수 없다.
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void 오늘_받았으면_오늘_받을_칸이_없다()
    {
        // 준비: 3칸, 오늘 받음.
        Attendance attendance = new Attendance(3, Today);

        // 실행 · 확인: null이다.
        Assert.That(attendance.GetClaimableDay(Today), Is.Null);
    }

    [Test]
    public void 오늘_받았으면_체크_칸은_받은_칸_수다()
    {
        // 준비: 3칸, 오늘 받음.
        Attendance attendance = new Attendance(3, Today);

        // 실행 · 확인: 3칸이 체크다.
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(3));
    }

    [Test]
    public void 어제_받았으면_받을_수_있다()
    {
        // 준비: 3칸, 어제 받음.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행 · 확인: 받을 수 있다.
        Assert.That(attendance.CanClaim(Today), Is.True);
    }

    [Test]
    public void 어제_받았으면_다음_칸을_받는다()
    {
        // 준비: 3칸, 어제 받음.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행 · 확인: 4일차다.
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(4));
    }

    [Test]
    public void 어제_받았으면_체크_칸은_받은_칸_수다()
    {
        // 준비: 3칸, 어제 받음.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행 · 확인: 3칸이 체크다.
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(3));
    }

    [TestCase(0)]
    [TestCase(7)]
    public void 생성자_0칸과_7칸은_만들어진다(int claimedCount)
    {
        // 실행 · 확인: 예외 없이 만들어진다.
        Assert.DoesNotThrow(() => new Attendance(claimedCount, claimedCount == 0 ? null : Yesterday));
    }

    [Test]
    public void 생성자_시각이_든_날짜는_0시로_저장된다()
    {
        // 준비 · 실행: 14시 30분이 든 날짜로 만든다.
        Attendance attendance = new Attendance(1, Today.AddHours(14).AddMinutes(30));

        // 확인: 시각이 버려진다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_0시에_받았으면_14시에도_받을_수_없다()
    {
        // 준비: 오늘 0시에 받음.
        Attendance attendance = new Attendance(1, Today);

        // 실행 · 확인: 같은 날 14시 30분에도 받을 수 없다.
        Assert.That(attendance.CanClaim(Today.AddHours(14).AddMinutes(30)), Is.False);
    }

    [Test]
    public void 이틀_전에_받았으면_1일차로_돌아간다()
    {
        // 준비: 3칸, 이틀 전 받음.
        Attendance attendance = new Attendance(3, TwoDaysAgo);

        // 실행 · 확인: 끊겨서 1일차다.
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(1));
    }

    [Test]
    public void 이틀_전에_받았으면_체크가_없다()
    {
        // 준비: 3칸, 이틀 전 받음.
        Attendance attendance = new Attendance(3, TwoDaysAgo);

        // 실행 · 확인: 끊겨서 체크가 없다.
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(0));
    }

    [Test]
    public void 마지막_수령이_미래면_1일차로_돌아간다()
    {
        // 준비: 3칸, 내일 받음(시계를 되돌린 경우).
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행 · 확인: 끊겨서 1일차다.
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(1));
    }

    [Test]
    public void 마지막_수령이_미래면_체크가_없다()
    {
        // 준비: 3칸, 내일 받음.
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행 · 확인: 끊겨서 체크가 없다.
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(0));
    }

    [Test]
    public void 마지막_수령이_미래면_받을_수_있다()
    {
        // 준비: 3칸, 내일 받음.
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행 · 확인: 시계 조작은 막지 않는다.
        Assert.That(attendance.CanClaim(Today), Is.True);
    }

    [Test]
    public void 여섯_칸을_어제_받았으면_7일차를_받는다()
    {
        // 준비: 6칸, 어제 받음.
        Attendance attendance = new Attendance(6, Yesterday);

        // 실행 · 확인: 7일차다.
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(7));
    }

    [Test]
    public void 일곱_칸을_어제_받았으면_새_바퀴의_1일차다()
    {
        // 준비: 7칸, 어제 받음.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행 · 확인: 1일차다.
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(1));
    }

    [Test]
    public void 일곱_칸을_어제_받았으면_체크가_없다()
    {
        // 준비: 7칸, 어제 받음.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행 · 확인: 새 바퀴라 체크가 없다.
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(0));
    }

    [Test]
    public void 일곱_칸을_오늘_받았으면_7칸_모두_체크다()
    {
        // 준비: 7칸, 오늘 받음.
        Attendance attendance = new Attendance(7, Today);

        // 실행 · 확인: 7칸이 체크다.
        Assert.That(attendance.GetCheckedCount(Today), Is.EqualTo(7));
    }

    [Test]
    public void 일곱_칸을_오늘_받았으면_오늘_받을_칸이_없다()
    {
        // 준비: 7칸, 오늘 받음.
        Attendance attendance = new Attendance(7, Today);

        // 실행 · 확인: null이다.
        Assert.That(attendance.GetClaimableDay(Today), Is.Null);
    }

    [Test]
    public void 어제_23시59분에_받고_오늘_0시에_물으면_이어진다()
    {
        // 준비: 2칸, 어제 23시 59분에 받음.
        Attendance attendance = new Attendance(2, Yesterday.AddHours(23).AddMinutes(59));

        // 실행 · 확인: 자정이 지나 이어서 3일차다.
        Assert.That(attendance.GetClaimableDay(Today), Is.EqualTo(3));
    }

    [Test]
    public void 생성자_음수_칸이면_예외다()
    {
        // 실행 · 확인: 범위 밖이다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(-1, null));
    }

    [Test]
    public void 생성자_8칸이면_예외다()
    {
        // 실행 · 확인: 범위 밖이다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(8, Yesterday));
    }
}
