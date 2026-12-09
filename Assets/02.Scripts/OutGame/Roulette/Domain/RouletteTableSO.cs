using System;
using System.Collections.Generic;
using UnityEngine;

// 룰렛 여섯 칸의 보상과 확률을 들고, 굴린 값으로 칸을 고르는 기획 값 표 ScriptableObject.
[CreateAssetMenu(fileName = "RouletteTable", menuName = "CapybaraClicker/Roulette Table")]
public class RouletteTableSO : ScriptableObject
{
    // 판의 칸 수.
    public const int SlotCount = 6;

    // 확률(정수 %)의 합.
    private const int TotalWeight = 100;

    [SerializeField] private List<RouletteSlot> _slots = new List<RouletteSlot>();

    public IReadOnlyList<RouletteSlot> Slots => _slots;

    public Currency GetReward(int slot)
    {
        // 칸 번호가 0~5가 아니거나 표에 그 칸이 없으면 알린다.
        if (slot < 0 || slot >= SlotCount || slot >= _slots.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(slot), slot, $"칸 번호는 0~{SlotCount - 1}이어야 하고 표에 있어야 합니다(표 칸 {_slots.Count}개).");
        }

        // 그 칸의 보상을 재화 값으로 바꾼다.
        RouletteSlot reward = _slots[slot];
        return new Currency(reward.Type, reward.Amount);
    }

    public int PickSlot(double roll)
    {
        // 굴린 값은 0 이상 1 미만이어야 한다. NaN은 비교가 모두 거짓이라 여기서 걸린다.
        if (!(roll >= 0) || !(roll < 1))
        {
            throw new ArgumentOutOfRangeException(nameof(roll), roll, "굴린 값은 0 이상 1 미만이어야 합니다.");
        }

        // 굴린 값을 0~100 사이 자리로 바꾸고, 앞 칸부터 확률을 더해 가며 그 자리를 넘는 첫 칸을 고른다.
        double point = roll * TotalWeight;
        int cumulative = 0;
        for (int i = 0; i < _slots.Count; i++)
        {
            cumulative += _slots[i].Weight;
            if (point < cumulative)
            {
                return i;
            }
        }

        // 확률 합이 100이면 여기에 오지 않는다. 검사를 통과하지 못한 표다.
        throw new InvalidOperationException("룰렛 확률 합이 100이 아니어서 칸을 고를 수 없습니다.");
    }

    public static IReadOnlyList<string> Validate(RouletteTableSO table)
    {
        // 틀린 점을 모아 둘 목록을 만든다.
        List<string> errors = new List<string>();

        // 표가 연결되지 않았으면 더 볼 것이 없다.
        if (table == null)
        {
            errors.Add("룰렛 표(RouletteTableSO)가 연결되지 않았습니다.");
            return errors;
        }

        // 칸 수가 6이 아니면 알린다.
        List<RouletteSlot> slots = table._slots;
        if (slots.Count != SlotCount)
        {
            errors.Add($"칸 수가 {SlotCount}이어야 합니다(현재 {slots.Count}개).");
        }

        // 칸마다 확률, 수량, 종류를 검사하며 확률을 더한다.
        int sum = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            sum += slots[i].Weight;
            AddSlotErrors(errors, i, slots[i]);
        }

        // 확률 합이 100이 아니면 알린다.
        if (sum != TotalWeight)
        {
            errors.Add($"확률 합이 {TotalWeight}이어야 합니다(현재 {sum}).");
        }

        // 모은 목록을 돌려준다. 비어 있으면 통과다.
        return errors;
    }

    private static void AddSlotErrors(List<string> errors, int index, RouletteSlot slot)
    {
        // 확률은 0 이상이어야 한다.
        if (slot.Weight < 0)
        {
            errors.Add($"칸 {index}: 확률은 0 이상이어야 합니다(현재 {slot.Weight}).");
        }

        // 수량은 0보다 큰 유한한 수여야 한다.
        if (!(slot.Amount > 0) || double.IsInfinity(slot.Amount))
        {
            errors.Add($"칸 {index}: 수량은 0보다 큰 유한한 수여야 합니다(현재 {slot.Amount}).");
        }

        // 종류는 골드나 젬이어야 한다.
        if (slot.Type != CurrencyType.Gold && slot.Type != CurrencyType.Gem)
        {
            errors.Add($"칸 {index}: 보상 종류는 골드나 젬이어야 합니다(현재 {slot.Type}).");
        }
    }
}
