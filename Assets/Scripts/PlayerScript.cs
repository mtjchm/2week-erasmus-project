using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [Header("Animation")]
    public Animator playerAnimator;
    public SpriteRenderer playerSpriteRenderer;

    private bool falling;

    [Header("Attack")]
    [SerializeField]
    private float AttackDuration = 1;
    [SerializeField]
    private float AttackDelay = 0;
    [SerializeField]
    private GameObject AttackHitbox;
    [SerializeField]
    private GameObject LevelTimer;
    [SerializeField]
    private GameObject WinScreen;
    [SerializeField] 
    private GameManager GameManager;

    private Vector2 SpawnPosition;
    private float OriginalGravity;

    private Rigidbody2D player;
    private Vector2 movementplayer = Vector2.zero;
    [Header("Movement")]
    public float Acceleration = 2500;
    public float MaxSpeed = 7;
    public float JumpForce = 25;

    private bool Grounded;
    [Header("Dash Settings")]
    public float DashSpeed = 15f;
    public float DashDuration = 0.15f;
    private bool CanDash = true;
    private bool IsDashing = false;
    private int FacingDirection = 1;
    private bool WasGrounded = false;
    [SerializeField]
    private float WallJumpStrength = 3;

    private Collider2D WallCollision = null;

    private float CurrWallJumpStrength;
    public bool CanWallJump = false;

    private ContactPoint2D[] contacts = new ContactPoint2D[8];

    private bool CheckGrounded()
    {
        int n = player.GetContacts(contacts);
        for (int i = 0; i < n; i++)
            if (contacts[i].normal.y > 0.5f) return true;   // něco pevného pod nohama
        return false;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        SpawnPosition = transform.position;
        player = GetComponent<Rigidbody2D>();
        OriginalGravity = player.gravityScale;
        CurrWallJumpStrength = WallJumpStrength;
    }

    public void HandleMovement(InputAction.CallbackContext callbackContext)
    {
        movementplayer = callbackContext.ReadValue<Vector2>();
    }
    bool won = false;

    void Update()
    {
        if (Mathf.Abs(player.linearVelocityX) <= MaxSpeed && !won)
        {
            if (movementplayer.x < -0.5f)
            {
                player.AddForceX(-Acceleration * Time.deltaTime);
                playerSpriteRenderer.flipX = false;
            }
            if (movementplayer.x > 0.5f)
            {
                player.AddForceX(Acceleration * Time.deltaTime);
                playerSpriteRenderer.flipX = true;
            }
            if (movementplayer.x < -0.5f) FacingDirection = -1;
            if (movementplayer.x > 0.5f) FacingDirection = 1;

            playerAnimator.SetFloat("Speed", Mathf.Abs(player.linearVelocityX));

        }

        Grounded = CheckGrounded();
        if (Grounded && !IsDashing)
            CanDash = true;
        if (Grounded) CurrWallJumpStrength = WallJumpStrength;

        //Jump Animation
        float vy = IsDashing ? 0 : player.linearVelocityY;
        if (vy < -0.1f) falling = true;
        if (falling && Grounded && !IsDashing && Mathf.Abs(vy) < 0.1f)
        {
            StartCoroutine(Squish()); 
            falling = false;
        }
        playerAnimator.SetFloat("isJump", vy);
    }
    
    public void HandleJump(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed && Grounded && !IsDashing && !won) player.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
        else if (CanWallJump && !Grounded && callbackContext.performed && !IsDashing && !won)
        {
            Debug.Log(string.Format("Player pos: {1} Collision center: {0}", WallCollision.gameObject.transform.position.x, player.position.x));
            player.AddForce( WallCollision.gameObject.transform.position.x > player.position.x ? (Vector2.left * 1.1F + Vector2.up * 1.5F) * CurrWallJumpStrength : ((Vector2.right * 1.1F + Vector2.up * 1.5F) * CurrWallJumpStrength), ForceMode2D.Impulse );
        }
    }
    public void HandleDash(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.started && CanDash && !IsDashing && !won)
        {
            StartCoroutine(Dash());
        }
    }
    private IEnumerator Dash()
        {
        IsDashing = true;
        playerAnimator.SetBool("isDash", true);
        CanDash = false;      

        List<Collider2D> colliders = new List<Collider2D>();
        player.GetAttachedColliders(colliders);
        Collider2D col = colliders[1];
       // Debug.Log(col.Overlap(colliders));
        Grounded = col.Overlap(colliders) > 0;
        
        if (Grounded && !WasGrounded)
        {
           CanDash = true;
        }
           WasGrounded = Grounded;
        Vector2 OriginalVelocity = player.linearVelocity;
        float OriginalGravity = player.gravityScale;
        player.gravityScale = 0f;
        if (Mathf.Abs(movementplayer.x) > 0.1 || Mathf.Abs(movementplayer.y) > 0.1)
        {
            player.linearVelocity = new Vector2(movementplayer.x * DashSpeed, movementplayer.y * DashSpeed);
        }
        else
        {
            player.linearVelocity = new Vector2(FacingDirection * DashSpeed, 0f);
        }
        //player.transform.DOScaleY(1.5f, 0.05f);
        yield return new WaitForSeconds(DashDuration);
        player.gravityScale = OriginalGravity;
        IsDashing = false;
        playerAnimator.SetBool("isDash", false);
        player.linearVelocity = Vector2.zero;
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
        playerAnimator.SetBool("Atk", true);
        yield return new WaitForSeconds(AttackDelay);
        AttackHitbox.SetActive(true);
        yield return new WaitForSeconds(AttackDuration);
        playerAnimator.SetBool("Atk", false);
        AttackHitbox.SetActive(false);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Win"))
        {
            try
            {
                LevelTimer.SendMessage("Pause", true);
                GameManager.Win();
                won = true;
                WinScreen.SetActive(true);
            }
            catch (Exception e)
            {
                GameManager.NextLevel();
            }
        }
        /*
        else if (other.CompareTag("Breakable"))
        {
            other.gameObject.SendMessageUpwards("Break");
            GameManager.ObjBreak();
        }
        */
        else if (other.CompareTag("kill"))
        {
            Debug.Log("Player detected! Respawning...");
            Die();
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.isTrigger || other.otherCollider.isTrigger) return;
        if (other.otherCollider.bounds.min.y >= other.collider.bounds.max.y) return;

        CanWallJump = true;
        Debug.Log(other.collider.gameObject.transform.position.x);
        playerAnimator.SetBool("wallJump", true);
        if (WallCollision != null && other.collider.gameObject.name.Equals(WallCollision.gameObject.name)) 
        {
            playerAnimator.SetBool("wallJump", true);
            CurrWallJumpStrength *= 0.9F;
        }
        else
        {
            playerAnimator.SetBool("wallJump", false);
            WallCollision = other.collider;
            CurrWallJumpStrength = WallJumpStrength;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        try
        {
            if (collision.collider.gameObject.name.Equals(WallCollision.gameObject.name))
            {
                playerAnimator.SetBool("wallJump", false);
                CanWallJump = false;
            }
        }
        catch (Exception e)
        {
            playerAnimator.SetBool("wallJump", false);
            CanWallJump = false;
        }
    }

    public void Die()
    {
        Rigidbody2D player = GetComponent<Rigidbody2D>();
        player.linearVelocity = Vector2.zero;
        player.gravityScale = OriginalGravity;
        player.position = SpawnPosition;
        foreach (var rootGameObject in gameObject.scene.GetRootGameObjects())
        {
            rootGameObject.SendMessage("Reset", options: SendMessageOptions.DontRequireReceiver);
        }
    }

    public IEnumerator Squish()
    {
        playerAnimator.SetBool("Squish", true);
        yield return new WaitForSeconds(0.0f);
        playerAnimator.SetBool("Squish", false);
    }
}