using UnityEngine;

public class PlayerScript : MonoBehaviour
{

    private Vector2 SpawnPosition;
    private float OriginalGravity;

    private void Start()
    {
        SpawnPosition = transform.position;
        OriginalGravity = GetComponent<Rigidbody2D>().gravityScale;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Something entered the DeathZone!");


        if (collision.CompareTag("kill"))
        {
            Debug.Log("Player detected! Respawning...");
            Die();
        }
    }
    public void Die()
    {
        Rigidbody2D player = GetComponent<Rigidbody2D>();
        player.linearVelocity = Vector2.zero;
        player.gravityScale = OriginalGravity;
        player.position = SpawnPosition;     
    }
}