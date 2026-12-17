using UnityEngine;
using System;

public class EnemyDifficultyManager : MonoBehaviour
{
    //一度でも出撃したか
    private bool hasDeparted = false;
    //現在出撃中か
    private bool isExpeditionActive = false;
    //外部から出撃状態を取得
    public bool IsExpeditionActive => isExpeditionActive;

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

    public bool BeginExpedition()
    {
        //二重出撃を防止
        if (isExpeditionActive){ return false; }
        //初回出撃かどうかを記録
        bool isRedeployment = hasDeparted;
        //出撃状態へ変更
        hasDeparted = true;
        isExpeditionActive = true;
        //再出撃時のみレベル上昇
        if(isRedeployment)
        {
            IncreaseAILevel();
        }

        Debug.Log($"出撃開始：AI Lv.{AILevel}");
        return true;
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

    public void CompleteExpedition()
    {
        // 出撃中でなければ処理しない
        if (!isExpeditionActive)
            return;

        isExpeditionActive = false;

    }

    public void ResetForNewGame()
    {
        hasDeparted = false;
        isExpeditionActive = false;

        ResetAILevel();

        Debug.Log("新規ゲーム用に敵難易度を初期化しました");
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
