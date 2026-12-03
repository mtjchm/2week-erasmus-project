using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] 
    private float AttackDuration = 1;
    [SerializeField]
    private float AttackDelay = 0;
    [SerializeField] 
    private GameObject AttackHitbox;
    
    private Vector2 SpawnPosition;
    private float OriginalGravity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        SpawnPosition = transform.position;
        OriginalGravity = GetComponent<Rigidbody2D>().gravityScale;
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void HandleAttack(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            StartCoroutine(attack());
        }
    }
    private IEnumerator attack()
    {
        yield return new WaitForSeconds(AttackDelay);
        AttackHitbox.SetActive(true);
        yield return new WaitForSeconds(AttackDuration);
        AttackHitbox.SetActive(false);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Breakable"))
        {
            other.gameObject.SendMessageUpwards("Break");
        }

        if (other.CompareTag("kill"))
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