using TMPro;
using UnityEngine;
public class LevelTimer : MonoBehaviour
{
    [Header("Time Settings")]
    public float LevelTime = 60f;
    [Header("References")]
    public TMP_Text TimerText;
    public GameObject Player;

    static public float TimeRemaining;
    private bool TimerFinished = false;

    private void Start()
    {
        TimeRemaining = LevelTime;
        Debug.Log("Time Started " + TimeRemaining);
        UpdateTimerDisplay();
        Paused = false;
    }



    private void Update()
    {
        if (!Paused)
            TimeRemaining -= Time.unscaledDeltaTime;
        //Debug.Log("Timer is updating:" + TimeRemaining);
        UpdateTimerDisplay();
        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            TimerFinished = true;
            TimeRemaining = LevelTime;


            Player.SendMessage("Die");
            return;

        }

    }

    private static bool Paused = false;
    public static void Pause(bool p)
    {
        Paused = p; 
    }
    void UpdateTimerDisplay()
    {
        if (TimerText == null) return;
        int Minutes = Mathf.FloorToInt(TimeRemaining / 60f);
        float Seconds = TimeRemaining % 60f;
        TimerText.text = string.Format("{0:00}:{1:00.00}", Minutes, Seconds);
    }

    public void Reset()
    {
        TimeRemaining = LevelTime;
        Paused = false;
        Debug.Log(Paused);
    }
}