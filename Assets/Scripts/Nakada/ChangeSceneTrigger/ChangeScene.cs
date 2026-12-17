using UnityEngine;

public class ChangeScene : MonoBehaviour
{
    [SerializeField] private string sceneName = "HomeArea";

    [SerializeField] private JudgeEyes eyes;

    EnemyDifficultyManager difficulty = EnemyDifficultyManager.Instance;


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LoadScene();
        }
    }

    private void LoadScene()
    {
        difficulty.BeginExpedition();
        difficulty.CompleteExpedition();

        eyes.SceneNext(sceneName);
    }
}
