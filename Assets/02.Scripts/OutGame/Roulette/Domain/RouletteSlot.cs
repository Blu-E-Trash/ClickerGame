using System;
using UnityEngine;

// 룰렛 한 칸의 기획 값(보상 종류, 수량, 확률 %). Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class RouletteSlot
{
    [SerializeField] private CurrencyType _type = CurrencyType.Gem;
    [SerializeField] private double _amount = 1;
    [SerializeField] private int _weight;

    public CurrencyType Type => _type;

    public double Amount => _amount;

    // 이 칸이 나올 확률(정수 %). 여섯 칸의 합은 100이다.
    public int Weight => _weight;
}
