using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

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
    [SerializeField] public float maxStamina = 100f;
    [SerializeField] public float currentStamina = 100f;

    [Header("スコア")]
    [SerializeField] public int goldscore = 0;

    [Header("各種支払いコスト設定")]
    [SerializeField] public int item1 = 1000;
    [SerializeField] public int item2 = 2000;
    [SerializeField] public int item3 = 2500;
    [SerializeField] public int healCost = 10000;

    [Header("必要スコア条件設定")]
    [SerializeField] public int check = 5000;
    [SerializeField] private int upcheck = 2500;

    [Header("ステージの探索回数（レベル）カウント")]
    [SerializeField] public int stagelvl = 1;

    [Header("judgeEyesの関数を呼び出すためのスクリプト")]
    [SerializeField] private JudgeEyes eyes;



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

    //HP加減処理
    public void HealthHeal(float healHP, float healStamina)
    {
        currentHp = Mathf.Min(currentHp + healHP, maxHp);
        currentStamina = Mathf.Min(currentStamina + healStamina, maxStamina);
        Debug.Log($"HP回復: {healHP} / 現在HP: {currentHp} & スタミナ回復: {healStamina} / 現在スタミナ: {currentStamina}");
    }
    public void HealthDamege(float damage)
    {
        currentHp = Mathf.Max(currentHp - damage, 0);
        Debug.Log($"ダメージを受けた: {damage} / 現在HP: {currentHp}");

        //プレイヤーのHpが０になった時にリザルトdateにわたし、シーン移動
        if(currentHp <= 0)
        {
            if (eyes == null)
            {
                eyes = FindFirstObjectByType<JudgeEyes>();
            }

            eyes.Hp0Over();
        }
    }

    public void AddMaxStatus(float amountHP,float amountStamina)
    {
        maxHp += amountHP;
        currentHp += amountHP;
        maxStamina += amountStamina;
        currentStamina += amountStamina;
    }

    // スタミナ加減処理
    public void StaminaRecover(float recover)
    {
        currentStamina = Mathf.Min(currentStamina + recover, maxStamina);
    }

    public void StaminaConsume(float consume)
    {
        currentStamina = Mathf.Max(currentStamina - consume, 0f);
    }

    //スコア加減処理
    public void UpGoldScore(int score)
    {
        goldscore += score;
        Debug.Log($"宝の金額: {score}/現在の金額:{goldscore}");
    }
    public void PayGoldScore(int score)
    {
        goldscore -= score;
        Debug.Log($"引かれる金額: {score}/現在の金額:{goldscore}");
    }

    //ステージレベル上げの処理
    public void StageLevelUp()
    {
        stagelvl++;
        check += upcheck;
        Debug.Log($"レベルアップ！ 現在のレベル: {stagelvl}");
    }

    public void DataReset()
    {
        stagelvl = 1;
        check = 1000;
        currentHp = 100;
        currentStamina = 100;
        goldscore = 0;
    }

    public void MaxHeal()
    {
        currentHp = maxHp;
    }
}
