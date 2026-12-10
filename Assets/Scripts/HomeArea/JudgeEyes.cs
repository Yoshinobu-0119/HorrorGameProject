using UnityEngine;
using UnityEngine.SceneManagement;

public class JudgeEyes : MonoBehaviour
{

    [SerializeField] private PlayerDateManager p_date;


    void Start()
    {
        if (p_date == null)
        {
            p_date = FindFirstObjectByType<PlayerDateManager>();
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
        ResultDate.SetResult(p_date, ResultReason.mastarDeath);
    }

    public void Clear()
    {
        ResultDate.SetResult(p_date, ResultReason.clear);
    }

    public void Hp0Over()
    {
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
