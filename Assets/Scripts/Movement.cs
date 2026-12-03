using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Controls;
using System.Collections;
public class Movement : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D player;
    private Vector2 movementplayer = Vector2.zero;
    public float Acceleration = 1000;
    public float MaxSpeed = 1000;
    public float JumpForce = 5;

    public bool Grounded
    {
        get => grounded;
        set => grounded = value;
    }

    public bool grounded;
    [Header("Dash Settings")]
    public float DashSpeed = 15f;
    public float DashDuration = 0.15f;
    private bool CanDash = true;
    private bool IsDashing = false;
    private int FacingDirection = 1;
    private bool WasGrounded = false;

    private Vector2 SpawnPosition;
    private bool IsDead = false;
    private float OriginalGravity;
    void Start()
    {
        if (IsDead) return; 
    }
    public void HandleMovement(InputAction.CallbackContext callbackContext)
    {
        movementplayer = callbackContext.ReadValue<Vector2>();
    }
    void Update()
    {
        Debug.Log(movementplayer);
        if (Mathf.Abs(player.linearVelocityX) <= MaxSpeed)
        {
            if (movementplayer.x < -0.5f) player.AddForceX(-Acceleration * Time.deltaTime);
            if (movementplayer.x > 0.5f) player.AddForceX(Acceleration * Time.deltaTime);
            if (movementplayer.x < -0.5f) FacingDirection = -1;
            if (movementplayer.x > 0.5f) FacingDirection = 1;
        }
        List<Collider2D> colliders = new List<Collider2D>();
        player.GetAttachedColliders(colliders);
        Collider2D col = colliders[1];
        Debug.Log(col.Overlap(colliders));
        Grounded = col.Overlap(colliders) > 0;
        if (Grounded && !IsDashing)
            CanDash = true;
    }
    public void HandleJump(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed && Grounded && !IsDashing && !IsDead) player.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
    }
    public void HandleDash(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.started && CanDash && !IsDashing && !IsDead)
        {
            StartCoroutine(Dash());
        }
    }
    private IEnumerator Dash()
        {
        IsDashing = true;
        CanDash = false;

        List<Collider2D> colliders = new List<Collider2D>();
        player.GetAttachedColliders(colliders);
        Collider2D col = colliders[1];
        Debug.Log(col.Overlap(colliders));
        Grounded = col.Overlap(colliders) > 0;
        
        if (Grounded && !WasGrounded)
        {
           CanDash = true;
        }
           WasGrounded = Grounded;
        Vector2 OriginalVelocity = player.linearVelocity;
        float OriginalGravity = player.gravityScale;
        player.gravityScale = 0f;
        player.linearVelocity = new Vector2(FacingDirection * DashSpeed, 0f);
        yield return new WaitForSeconds(DashDuration);
        player.gravityScale = OriginalGravity;
        IsDashing = false;
        player.linearVelocity = OriginalVelocity;
   }
        public void Die()
    {
        if (IsDead) return;
        IsDead = true;  
        player.linearVelocity = Vector2.zero;
        player.gravityScale = OriginalGravity;
        player.position = SpawnPosition;

        CanDash = true;
        IsDashing = false;
        
        WasGrounded = false;
        Grounded = false;
        
        IsDead= false;
    }
}