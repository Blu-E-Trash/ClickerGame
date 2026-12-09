// 룰렛을 한 번 돌리는 일을 맡는 유스케이스 클래스. 횟수 기록과 보상 지급을 잇는다.
public class SpinRouletteUseCase
{
    public bool CanExecute()
    {
        // 오늘 남은 횟수가 있을 때만 실행할 수 있다.
        return RouletteManager.Instance.CanSpin;
    }

    public bool Execute(out int slot)
    {
        // 돌릴 수 없으면 아무것도 하지 않는다.
        slot = -1;
        if (!CanExecute())
        {
            return false;
        }

        // 칸을 정하고 횟수를 먼저 기록해 중복 지급을 막는다.
        RouletteManager roulette = RouletteManager.Instance;
        if (!roulette.TrySpin(out slot))
        {
            return false;
        }

        // 정해진 칸의 보상을 지급한다. 화면은 돌려준 칸까지 판을 돌린다.
        CurrencyManager.Instance.Add(roulette.GetReward(slot));
        return true;
    }
}
