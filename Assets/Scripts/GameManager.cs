using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static int score = 0;
    public static int winBonus = 0;
    public static int Score
    {
        get => score +  winBonus;
        set => score = value;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ObjBreak()
    {
        score += 1000;
    }

    public void Win()
    {
        winBonus += (int) (LevelTimer.TimeRemaining * 100);
    }
}
