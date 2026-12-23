using UnityEngine;
using UnityEngine.SceneManagement;

public class JudgeEyes : MonoBehaviour
{

    [SerializeField] private PlayerDateManager p_date;
    [SerializeField] private InventorySystem inventory;

    void Start()
    {
        if (p_date == null)
        {
            p_date = FindFirstObjectByType<PlayerDateManager>();
        }
        if (inventory == null)
        {
            inventory = FindFirstObjectByType<InventorySystem>();
        }
    }

    public  void LevelUp()
    {
        PlayerDateManager p_date = FindFirstObjectByType<PlayerDateManager>();
        p_date.StageLevelUp();
    }
    public void SceneNext(string NextScene)
    {
        SceneManager.LoadScene(NextScene);
    }

    public void MastarDeath()
    {
        inventory.ResetItem();
        ResultDate.SetResult(p_date, ResultReason.mastarDeath);
    }

    public void Clear()
    {
        inventory.ResetItem();
        ResultDate.SetResult(p_date, ResultReason.clear);
    }

    public void Hp0Over()
    {
        inventory.ResetItem();
        ResultDate.SetResult(p_date, ResultReason.hpZero);
        SceneNext("M_KilledScene");
    }

    public void EndGAME()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

}
