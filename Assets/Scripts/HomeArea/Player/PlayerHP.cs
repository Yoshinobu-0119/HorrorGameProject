using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHP : MonoBehaviour
{
    [Header("参照するステータススクリプト")]
    [SerializeField] public PlayerDateManager p_date;

    [Header("バーUI設定")]
    public Image imgHP;
    public Image imgStamina;

    [Header("スコアUI設定")]
    public TextMeshProUGUI scoreText;

    [Header("危険度レベル")]
    public TextMeshProUGUI lvlText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        p_date = FindFirstObjectByType<PlayerDateManager>();

        if (p_date != null)
        {
            UpdateUI();
        }
        else
        {
            Debug.LogWarning("StatusManagerが見つかりませんでした！");
        }
    }

    void Update()
    {
        if (p_date == null) return;
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (imgHP != null && p_date.maxHp > 0f)
        {
            // ゲージの長さ（0.0 ～ 1.0）を反映
            imgHP.fillAmount = p_date.currentHp / p_date.maxHp;
        }
        if (imgStamina != null && p_date.maxStamina > 0f)
        {
            imgStamina.fillAmount = p_date.currentStamina / p_date.maxStamina;
        }


        if (scoreText != null)
        {
            scoreText.text = "$" + p_date.goldscore.ToString() + "/" + p_date.check.ToString();
        }

        if(lvlText != null)
        {
            lvlText.text = "危険度レベル　[" + p_date.stagelvl.ToString() + "]";
        }
    }
}
