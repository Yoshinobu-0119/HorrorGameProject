using UnityEngine;

public class PlayerDistanceLightController : MonoBehaviour
{
    private Light playerHandLight;
    [Header("色変更開始距離")]
    [SerializeField] private float searchDistance = 5f;
    [Header("色変更用の色")]
    [SerializeField] private Color defaltColor;
    [SerializeField] private Color nearColor;

    private void Start()
    {
        playerHandLight = GetComponent<Light>(); 
    }

    private void Update()
    {
        //レイを飛ばして前方オブジェクトとの距離に応じて色を変えることで白飛びを抑える
        Ray ray = new Ray(transform.position, transform.forward);
        bool frontObjectIsNear = Physics.Raycast(ray, searchDistance);
        Color targetColor = frontObjectIsNear ? nearColor : defaltColor;
        playerHandLight.color = Color.Lerp(
            playerHandLight.color,
            targetColor,
            Time.deltaTime);
    }
}
