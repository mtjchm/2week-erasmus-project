using UnityEngine;
using TMPro;
public class LevelTimer : MonoBehaviour
{
    [Header("Time Settings")]
    public float LevelTime = 60f;
    [Header("References")]
    public TMP_Text TimerText;
    public Movement PlayerMovement;

    private float TimeRemaining;
    private bool TimerFinished = false;

    void Start()
    {
        TimeRemaining = LevelTime;
    }
    void Update()
    {
        if (TimerFinished) return;
        TimeRemaining -= Time.deltaTime;
        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            TimerFinished = true;

            UpdateTimerDisplay();
<<<<<<< Updated upstream
            PlayerMovement.Die();
=======
>>>>>>> Stashed changes
                return;
        }
        UpdateTimerDisplay();
        
        void UpdateTimerDisplay()
        {
<<<<<<< Updated upstream
            int Minutes = Mathf.FloorToInt(TimeRemaining / 60f);
=======
            int Minutes = Mathf.FloorToInt(TimeRemaining / 60f );
>>>>>>> Stashed changes
            int Seconds = Mathf.FloorToInt(TimeRemaining % 60f);
            TimerText.text = string.Format("{0:00}:{1:00}",Minutes,Seconds);
        }
    }
}