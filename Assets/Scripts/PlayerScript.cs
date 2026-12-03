using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Something entered the DeathZone!");
        Movement player = collision.GetComponentInParent<Movement>();

        if (player != null)
        {
            Debug.Log("Player detected! Respawning...");
            player.Die();
        }
    }
}