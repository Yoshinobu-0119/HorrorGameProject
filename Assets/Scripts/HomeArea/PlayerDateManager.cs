using UnityEngine;
using static Unity.VisualScripting.Dependencies.Sqlite.SQLite3;

//[Header("各種支払いコスト設定")]
public enum CostType
{
    Free,
    Item1,
    Item2,
    Item3,
    HealCost
}

//[Header("必要スコア条件設定")]
public enum ClearCost
{
    None,
    CostCheck
}


public class PlayerDateManager : MonoBehaviour
{
    [Header("ステータス")]
    [SerializeField] public float maxHp = 100f;
    [SerializeField] public float currentHp = 100f;

    [Header("スコア")]
    [SerializeField] public int goldscore = 0;

    [Header("各種支払いコスト設定")]
    [SerializeField] public int item1 = 1000;
    [SerializeField] public int item2 = 2000;
    [SerializeField] public int item3 = 2500;
    [SerializeField] public int healCost = 10000;

    [Header("必要スコア条件設定")]
    [SerializeField] public int check = 5000;

    public int GetCost(CostType type)
    {
        switch (type)
        {
            case CostType.Free:
                return 0;
            case CostType.Item1:
                return item1;
            case CostType.Item2:
                return item2;
            case CostType.Item3:
                return item3;
            case CostType.HealCost:
                return healCost;
            default:
                return 0;
        }
    }

    public int GetCheckCost(ClearCost clear)
    {
        switch (clear)
        {
            case ClearCost.None:
                return 0;
            case ClearCost.CostCheck:
                return check;
            default:
                return 0;
        }

    }
}
