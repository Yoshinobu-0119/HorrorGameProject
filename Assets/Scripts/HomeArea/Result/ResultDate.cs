using UnityEngine;

public enum ResultReason
{
    none,
    hpZero,         // HPが0になってやられた
    timeUpOver,     // 時間切れ
    mastarDeath,    // 金額が足らなかった
    magumaDeath,    // ギミックでやられた
    clear     // 脱出したクリア
}

public static class ResultDate
{
    public static int GoldScore = 0;
    public static int StageLvl = 1;
    public static ResultReason Reason = ResultReason.none;
    public static string CustomMessage = ""; // 任意の専用セリフを入れたい場合

    // PlayerDateManagerからデータをまとめてコピーするメソッド
    public static void SetResult(PlayerDateManager p_date, ResultReason reason, string customMessage = "")
    {
        GoldScore = p_date.goldscore;
        StageLvl = p_date.stagelvl;
        Reason = reason;
        CustomMessage = customMessage;
        p_date.DataReset();
    }

    // タイトルに戻る・リトライする時に初期化するメソッド
    public static void Reset()
    {
        GoldScore = 0;
        StageLvl = 1;
        Reason = ResultReason.none;
        CustomMessage = "";
    }
}
