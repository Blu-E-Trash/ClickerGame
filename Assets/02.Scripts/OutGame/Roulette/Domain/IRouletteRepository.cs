// 룰렛 횟수 상태를 저장하고 불러오는 저장소 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface IRouletteRepository
{
    // 저장된 상태를 돌려준다. 값이 없거나 깨졌으면 처음(0번, 날짜 없음)이다.
    Roulette Load();

    // 쓴 횟수와 마지막으로 돌린 날짜를 저장한다.
    void Save(IReadOnlyRoulette roulette);
}
