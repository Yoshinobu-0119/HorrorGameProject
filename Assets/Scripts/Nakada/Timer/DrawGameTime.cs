using TMPro;
using UnityEngine;


public class DrawGameTime : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [field: SerializeField] public float countDownTime { get; private set; } = 180f;

    private void Update()
    {
        countDownTime -= Time.deltaTime;

        //カウントダウンする
        timerText.text = string.Format("{0:D2}:{1:D2}",
           (int)countDownTime / 60,
           (int)countDownTime % 60
           );

        //ゲーム時間が0以下になったらテキストを消す
        if (countDownTime <= 0f)
        {
            timerText.text = "";
        }
    }
}
