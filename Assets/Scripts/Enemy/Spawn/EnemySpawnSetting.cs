using UnityEngine;

[System.Serializable]
public class EnemySpawnSetting
{
    [Header("基本生成設定")]
    //生成する敵プレファブ
    public GameObject enemyPrefab;
    //生成する敵の数
    [Min(0)]
    public int spawnCount = 1;

    [Header("出現設定")]
    //出現可能になるAIレベル
    [Min(1)]
    public int unlockLevel = 1;

    [Header("生成数の増加設定")]
    //なんレベルごとに生成数が増えるか
    [Min(1)]
    public int levelsPerIncrease = 2;
    //一度に増加する生成数
    [Min(0)]
    public int spawnIncreaseAmount = 1;
    //この種類の最大生成数
    [Min(0)]
    public int maxSpawnCount = 10;

    //現在のAIレベルで解放されているか
    public bool IsUnlocked(int aiLevel)
    {
        return aiLevel >= Mathf.Max(1, unlockLevel);
    }

    //AIレベルに応じた生成数の計算
    public int CalculateSpawnCount(int aiLevel)
    {
        //未開放なら生成しない
        if (!IsUnlocked(aiLevel)) { return 0; }

        // Prefab未設定なら生成しない
        if (enemyPrefab == null)
            return 0;

        // 基本生成数が0以下なら生成しない
        if (spawnCount <= 0)
            return 0;

        int safeUnlockLevel = Mathf.Max(1, unlockLevel);
        int interval = Mathf.Max(1, levelsPerIncrease);

        // 解放されてから上昇したレベル
        int levelOffset = aiLevel - safeUnlockLevel;

        // 生成数が増加した回数
        int increaseCount = levelOffset / interval;

        // 生成数を計算
        // オーバーフロー防止のためlong型を使用
        long count =
            (long)spawnCount +
            (long)increaseCount *
            Mathf.Max(0, spawnIncreaseAmount);

        // 最大生成数を超えないようにする
        return (int)System.Math.Min(
            count,
            Mathf.Max(0, maxSpawnCount)
        );
    }
}
