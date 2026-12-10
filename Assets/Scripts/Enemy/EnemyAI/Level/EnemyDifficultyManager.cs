using UnityEngine;
using System;

public class EnemyDifficultyManager : MonoBehaviour
{
    public static EnemyDifficultyManager Instance
    {
        get;
        private set;
    }

    [Header("AIレベル")]
    [SerializeField, Min(1)]
    private int aiLevel = 1;

    public int AILevel => aiLevel;
    public event Action<int> OnAILevelChanged;

    private void Awake()
    {
        //重複生成防止
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        aiLevel = Mathf.Max(1, aiLevel);

        //シーン遷移しても破棄しない
        DontDestroyOnLoad(gameObject);
    }

    //AIレベル上昇
    public void IncreaseAILevel()
    {
        //おばふろ防止
        if (aiLevel == int.MaxValue) { return; }
        SetAILevel(aiLevel + 1);
    }

    //AIレベル指定
    public void SetAILevel(int level)
    {
        int nextLevel = Mathf.Max(1, level);
        if (aiLevel == nextLevel) { return; }

        aiLevel = nextLevel;
        Debug.Log($"現在のAIレベル : {aiLevel}");

        //外部に通知
        OnAILevelChanged?.Invoke(nextLevel);
    }

    //新しくゲーム開始したときとかにつかう
    public void ResetAILevel()
    {
        SetAILevel(1);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
