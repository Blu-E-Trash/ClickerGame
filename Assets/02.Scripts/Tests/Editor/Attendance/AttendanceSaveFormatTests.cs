using System;
using NUnit.Framework;

// 저장값을 출석 상태로 되돌리는 규칙(이슈 5)과 날짜 형식을 확인하는 테스트.
public class AttendanceSaveFormatTests
{
    [Test]
    public void 날짜는_yyyy_MM_dd로_적는다()
    {
        // 실행 · 확인: 시각은 버리고 날짜만 적는다.
        Assert.That(AttendanceSaveFormat.FormatDate(new DateTime(2026, 3, 9, 14, 30, 0)), Is.EqualTo("2026-03-09"));
    }

    [Test]
    public void 정상_3칸과_날짜는_그대로_되돌린다()
    {
        // 실행: 3칸과 날짜를 읽는다.
        bool ok = AttendanceSaveFormat.TryParse(3, "2026-03-09", out Attendance attendance);

        // 확인: 그대로다.
        Assert.That(ok, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(new DateTime(2026, 3, 9)));
    }

    [Test]
    public void 정상_7칸은_그대로_되돌린다()
    {
        // 실행 · 확인: 7칸도 정상이다.
        Assert.That(AttendanceSaveFormat.TryParse(7, "2026-03-09", out Attendance attendance), Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 빈_칸과_날짜_없음은_처음_출석이다()
    {
        // 실행 · 확인: 정상이고 처음 출석이다.
        Assert.That(AttendanceSaveFormat.TryParse(0, string.Empty, out Attendance attendance), Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    [TestCase(-1)]
    [TestCase(8)]
    [TestCase(9)]
    public void 칸_수가_범위_밖이면_깨진_값이다(int claimedCount)
    {
        // 실행 · 확인: 깨졌고 처음 출석으로 돌린다.
        Assert.That(AttendanceSaveFormat.TryParse(claimedCount, "2026-03-09", out Attendance attendance), Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    [TestCase("2026/03/09")]
    [TestCase("어제")]
    [TestCase("2026-13-40")]
    public void 날짜를_읽지_못하면_깨진_값이다(string savedDate)
    {
        // 실행 · 확인: 깨졌다.
        Assert.That(AttendanceSaveFormat.TryParse(3, savedDate, out Attendance _), Is.False);
    }

    [Test]
    public void 빈_칸인데_날짜가_있으면_깨진_값이다()
    {
        // 실행 · 확인: "0칸 ⇔ 날짜 없음"을 어긴다.
        Assert.That(AttendanceSaveFormat.TryParse(0, "2026-03-09", out Attendance _), Is.False);
    }

    [Test]
    public void 받은_칸이_있는데_날짜가_없으면_깨진_값이다()
    {
        // 실행 · 확인: "0칸 ⇔ 날짜 없음"을 어긴다.
        Assert.That(AttendanceSaveFormat.TryParse(2, string.Empty, out Attendance _), Is.False);
    }

    [Test]
    public void 날짜가_null이어도_1칸_이상이면_깨진_값이다()
    {
        // 실행 · 확인: 날짜 키가 없는 경우다.
        Assert.That(AttendanceSaveFormat.TryParse(2, null, out Attendance _), Is.False);
    }
}
