using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static int score = 0;
    public static int winBonus = 0;
    public string nextLevel;
    public static int Score
    {
        get => score +  winBonus;
        set => score = value;
    }
    void Start()
    {
        score = 0;
        winBonus = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void ObjBreak()
    {
        score += 1000;
    }

    public void Win()
    {
        winBonus += (int) (LevelTimer.TimeRemaining * 100);
        LevelTimer.Pause(true);
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(nextLevel);
    }

    public void RestartLevel()
    {
        //LevelTimer.Pause(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
