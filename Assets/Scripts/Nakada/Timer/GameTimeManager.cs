using TMPro;
using UnityEngine;

public class GameTimeManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;

    public float gameTime { get; private set; }

    private void Start()
    {
        gameTime = 0f;
    }

    private void Update()
    {
        gameTime += Time.deltaTime;

        //タイマーを切り捨てで整数表示する
        timerText.text = Mathf.FloorToInt(gameTime).ToString();
    } 
}
