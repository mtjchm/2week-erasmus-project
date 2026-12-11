using UnityEngine;
using UnityEngine.InputSystem;

public class PauseHandler : MonoBehaviour
{
    private bool paused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void HandlePause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (paused)
        {
            Time.timeScale = 1;
            paused = false;
            this.gameObject.SetActive(false);
        }
        else
        {
            Time.timeScale = 0;
            paused = true;
            this.gameObject.SetActive(true);
        }
        LevelTimer.Pause(paused);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
