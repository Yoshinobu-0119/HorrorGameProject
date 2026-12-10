using UnityEngine;
using TMPro;
using UnityEngine.UI; // 標準のTextを使うために必要
using UnityEngine.SceneManagement;

public class ResultView : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private Text messageText; // 専用セリフ表示用
    [SerializeField] private Text scoreText;
    [SerializeField] private Text levelText;

    void Start()
    {
        scoreText.text = $"獲得ゴールド: {ResultDate.GoldScore} G";
        levelText.text = $"到達レベル: Lv.{ResultDate.StageLvl}";

        // 終了理由に応じたタイトルとデフォルトセリフの設定
        switch (ResultDate.Reason)
        {
            case ResultReason.hpZero:
                messageText.text = "力尽きてしまった……探索に失敗した。";
                break;

            case ResultReason.timeUpOver:
                messageText.text = "欲深く宝を求めた結果……探索に失敗した。";
                break;

            case ResultReason.mastarDeath:
                messageText.text = "金額が足りず……支配人に殺された。";
                break;

            case ResultReason.magumaDeath:
                messageText.text = "罠にかかり行動不能になった……探索に失敗した。";
                break;

            case ResultReason.clear:
                messageText.text = "あなたは使命から逃げてしまった。";
                break;

            default:
                messageText.text = "";
                break;
        }

        // 遷移時に個別セリフ（CustomMessage）が指定されていれば、そちらで上書きする
        if (!string.IsNullOrEmpty(ResultDate.CustomMessage))
        {
            messageText.text = ResultDate.CustomMessage;
        }
    }

    void Update()
    {
        // エンターキー（メインキー または テンキー）が押されたらタイトルへ戻る
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            OnResetButton();
        }
    }

    public void OnResetButton()
    {
        ResultDate.Reset();
        SceneManager.LoadScene("TitleScene");
    }
}
