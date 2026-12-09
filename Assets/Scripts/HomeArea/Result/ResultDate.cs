using UnityEngine;

public enum ResultReason
{
    None,
    HpZero,         // HPが0になってやられた
    TimeUpOver,     // 時間切れ
    MastarDeath,    // 特定の罠・イベントで失敗
    magumaDeath,    // 通常のステージクリア
    SecretClear     // 隠し条件でクリア
}

public class ResultDate : MonoBehaviour
{
    public static int GoldScore = 0;
    public static int StageLvl = 1;
    public static ResultReason Reason = ResultReason.None;
    public static string CustomMessage = ""; // 任意の専用セリフを入れたい場合

    // PlayerDateManagerからデータをまとめてコピーするメソッド
    public static void SetResult(PlayerDateManager p_date, ResultReason reason, string customMessage = "")
    {
        GoldScore = p_date.goldscore;
        StageLvl = p_date.stagelvl;
        Reason = reason;
        CustomMessage = customMessage;
    }

    // タイトルに戻る・リトライする時に初期化するメソッド
    public static void Reset()
    {
        GoldScore = 0;
        StageLvl = 1;
        Reason = ResultReason.None;
        CustomMessage = "";
    }
}
