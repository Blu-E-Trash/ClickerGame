using System;
using System.Collections.Generic;
using UnityEngine;

// 다섯 종류의 업그레이드를 만들어 들고, 레벨 올리기를 맡는 싱글톤 클래스.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    private Upgrade[] _upgrades;

    // 레벨이 오를 때마다 오른 뒤의 업그레이드를 담아 호출되는 이벤트.
    public event Action<Upgrade> OnUpgradeChanged;

    protected override void OnAwake()
    {
        // 표의 줄마다 레벨 0의 업그레이드를 만든다.
        _upgrades = CreateUpgrades(_specTable);
    }

    public Upgrade Get(UpgradeType type)
    {
        // 해당 종류의 업그레이드를 돌려준다.
        return _upgrades[(int)type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 해당 종류의 레벨을 올린다. 최대 레벨이면 알리지 않고 끝낸다.
        Upgrade upgrade = Get(type);
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 뒤의 업그레이드를 구독자에게 알린다.
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }

    private static Upgrade[] CreateUpgrades(UpgradeSpecTableSO table)
    {
        // 표가 없으면 만들 수 없다.
        if (table == null)
        {
            throw new InvalidOperationException("UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        // 표의 줄마다 업그레이드를 종류 칸에 넣으며 겹친 종류를 모은다.
        Upgrade[] upgrades = new Upgrade[Enum.GetValues(typeof(UpgradeType)).Length];
        List<string> duplicated = new List<string>();
        for (int i = 0; i < table.Specs.Count; i++)
        {
            Upgrade upgrade = new Upgrade(table.Specs[i]);
            int index = (int)upgrade.Type;
            if (upgrades[index] != null)
            {
                duplicated.Add(upgrade.Type.ToString());
                continue;
            }

            upgrades[index] = upgrade;
        }

        // 비어 있는 칸의 종류를 빠진 종류로 모은다.
        List<string> missing = new List<string>();
        for (int i = 0; i < upgrades.Length; i++)
        {
            if (upgrades[i] == null)
            {
                missing.Add(((UpgradeType)i).ToString());
            }
        }

        // 빠졌거나 겹친 종류가 있으면 무엇인지 적어 예외를 던진다.
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 표에는 다섯 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }

        return upgrades;
    }
}
