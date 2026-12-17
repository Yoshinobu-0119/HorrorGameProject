using TMPro;
using UnityEngine;

public class TitleView : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private TextMeshProUGUI TitleText; // 専用セリフ表示用
    [SerializeField] private TextMeshProUGUI StartText;
    [SerializeField] private TextMeshProUGUI EndText;

    [SerializeField] private JudgeEyes judgeEyesScript; // Inspectorで割り当てる
    [SerializeField] private string nextSceneName = "MiniMapCreate_nakada"; // 遷移先のシーン名

    [Header("タイトル点滅設定")]
    [SerializeField] private Color colorA = new Color32(174, 27, 23, 255);
    [SerializeField] private Color colorB = new Color32(255, 7, 0, 255);
    [SerializeField] private float blinkInterval = 0.5f;   // 切り替わる間隔（秒）

    private float blinkTimer = 0f;
    private bool isColorA = true;

    void Update()
    {
        if (TitleText != null)
        {
            blinkTimer += Time.deltaTime;
            if (blinkTimer >= blinkInterval)
            {
                blinkTimer = 0f;
                isColorA = !isColorA; // 色フラグを反転
                TitleText.color = isColorA ? colorA : colorB;
            }
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (judgeEyesScript != null)
            {
                judgeEyesScript.SceneNext(nextSceneName);
            }
            else
            {
                Debug.LogWarning("judgeEyes が Inspector に設定されていません！");
            }
        }
    }


}
