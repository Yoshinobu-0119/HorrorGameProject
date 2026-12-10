using UnityEngine;

public class ChangeScene : MonoBehaviour
{
    [SerializeField] private string sceneName = "HomeArea";

    [SerializeField] private JudgeEyes eyes;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LoadScene();
        }
    }

    private void LoadScene()
    {
        eyes.SceneNext(sceneName);
    }
}
