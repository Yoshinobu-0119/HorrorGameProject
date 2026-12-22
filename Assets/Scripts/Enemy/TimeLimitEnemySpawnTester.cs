using UnityEngine;

public class TimeLimitEnemySpawnTester : MonoBehaviour
{
    [SerializeField]
    private TimeLimitEnemySpawner spawner;

    private void Update()
    {
        // TƒL[‚Å§ŒÀŠÔI—¹‚ğÄŒ»
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (spawner != null)
            {
                spawner.OnTimeLimitReached();
            }
        }
    }
}