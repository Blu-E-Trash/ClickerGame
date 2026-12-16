using System;
using NUnit.Framework;

// 진행 데이터 저장 시점 규칙(바로 저장, 디바운스, 최대 대기, 실패 후 다시 저장)을 확인하는 테스트.
public class PlayerDataSaveSchedulerTests
{
    private const float Debounce = 3f;
    private const float MaxWait = 3f;
    private const float RetryDelay = 3f;

    private PlayerDataSaveScheduler _scheduler;

    [SetUp]
    public void SetUp()
    {
        _scheduler = new PlayerDataSaveScheduler(Debounce, MaxWait, RetryDelay);
    }

    [Test]
    public void 바뀐_값이_없으면_저장하지_않는다()
    {
        Assert.IsFalse(_scheduler.IsDirty);
        Assert.IsFalse(_scheduler.ShouldSave(100f));
    }

    [Test]
    public void 골드는_마지막_변경_후_3초가_지나면_저장한다()
    {
        _scheduler.MarkChanged(1f, false);

        Assert.IsFalse(_scheduler.ShouldSave(3.9f));
        Assert.IsTrue(_scheduler.ShouldSave(4f));
    }

    [Test]
    public void 골드가_계속_바뀌어도_첫_변경_후_3초가_지나면_저장한다()
    {
        // 1초마다 계속 바뀌어 디바운스가 끝나지 않는 상황.
        _scheduler.MarkChanged(1f, false);
        _scheduler.MarkChanged(2f, false);
        _scheduler.MarkChanged(3f, false);
        Assert.IsFalse(_scheduler.ShouldSave(3.5f));

        _scheduler.MarkChanged(4f, false);
        Assert.IsTrue(_scheduler.ShouldSave(4f));
    }

    [Test]
    public void 디바운스가_짧으면_최대_대기보다_먼저_저장한다()
    {
        PlayerDataSaveScheduler scheduler = new PlayerDataSaveScheduler(1f, 3f, RetryDelay);
        scheduler.MarkChanged(1f, false);

        Assert.IsTrue(scheduler.ShouldSave(2f));
    }

    [Test]
    public void 젬_같은_중요한_변경은_바로_저장한다()
    {
        _scheduler.MarkChanged(1f, true);

        Assert.IsTrue(_scheduler.ShouldSave(1f));
    }

    [Test]
    public void 골드를_기다리는_중에_젬이_바뀌면_바로_저장한다()
    {
        _scheduler.MarkChanged(1f, false);
        Assert.IsFalse(_scheduler.ShouldSave(1.5f));

        _scheduler.MarkChanged(1.5f, true);
        Assert.IsTrue(_scheduler.ShouldSave(1.5f));
    }

    [Test]
    public void 저장에_성공하면_다시_바뀔_때까지_저장하지_않는다()
    {
        _scheduler.MarkChanged(1f, true);
        _scheduler.BeginSave();
        _scheduler.EndSave(true, 1.2f);

        Assert.IsFalse(_scheduler.IsDirty);
        Assert.IsFalse(_scheduler.ShouldSave(100f));
    }

    [Test]
    public void 저장_중에는_다시_보내지_않는다()
    {
        _scheduler.MarkChanged(1f, true);
        _scheduler.BeginSave();

        _scheduler.MarkChanged(1.1f, true);

        Assert.IsTrue(_scheduler.IsSaving);
        Assert.IsFalse(_scheduler.ShouldSave(1.1f));
    }

    [Test]
    public void 저장_중에_바뀐_값은_저장이_끝난_뒤_다시_저장한다()
    {
        _scheduler.MarkChanged(1f, false);
        _scheduler.BeginSave();
        _scheduler.MarkChanged(5f, false);
        _scheduler.EndSave(true, 5.2f);

        Assert.IsTrue(_scheduler.IsDirty);
        Assert.IsFalse(_scheduler.ShouldSave(7.9f));
        Assert.IsTrue(_scheduler.ShouldSave(8f));
    }

    [Test]
    public void 저장_중에_젬이_바뀌면_저장이_끝나자마자_다시_저장한다()
    {
        _scheduler.MarkChanged(1f, true);
        _scheduler.BeginSave();
        _scheduler.MarkChanged(1.1f, true);
        _scheduler.EndSave(true, 1.2f);

        Assert.IsTrue(_scheduler.ShouldSave(1.2f));
    }

    [Test]
    public void 저장에_실패하면_3초_뒤에_다시_저장한다()
    {
        _scheduler.MarkChanged(1f, false);
        _scheduler.BeginSave();
        _scheduler.EndSave(false, 4f);

        Assert.IsTrue(_scheduler.IsDirty);
        Assert.IsFalse(_scheduler.ShouldSave(6.9f));
        Assert.IsTrue(_scheduler.ShouldSave(7f));
    }

    [Test]
    public void 저장에_실패한_뒤에도_젬이_바뀌면_바로_저장한다()
    {
        _scheduler.MarkChanged(1f, false);
        _scheduler.BeginSave();
        _scheduler.EndSave(false, 4f);

        _scheduler.MarkChanged(4.5f, true);

        Assert.IsTrue(_scheduler.ShouldSave(4.5f));
    }

    [Test]
    public void 음수_시간은_받지_않는다()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerDataSaveScheduler(-1f, MaxWait, RetryDelay));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerDataSaveScheduler(Debounce, -1f, RetryDelay));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerDataSaveScheduler(Debounce, MaxWait, -1f));
    }
}
