using UnityEngine;

public class PlayerHandLightONOFF : MonoBehaviour
{
    private Light playerHandLight;

    private void Start()
    {
        playerHandLight = GetComponent<Light>();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }
    }
}
