using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Controls;
using System.Collections;
using System;
using JetBrains.Annotations;

public class Movement : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D player;
    public Animator animator;
    public SpriteRenderer target;
    private Vector2 movementplayer = Vector2.zero;
    public float Acceleration = 2500;
    public float MaxSpeed = 7;
    public float JumpForce = 25;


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
    [SerializeField]
    private float WallJumpStrength = 10;
  
    public void HandleMovement(InputAction.CallbackContext callbackContext)
    {
        movementplayer = callbackContext.ReadValue<Vector2>();
    }
    void Update()
    {
        Debug.Log(movementplayer);
        if (Mathf.Abs(player.linearVelocityX) <= MaxSpeed)
        {
            if (movementplayer.x < -0.5f)
            {
                target.flipX = false;
                player.AddForceX(-Acceleration * Time.deltaTime);
            }
            if (movementplayer.x > 0.5f)
            {
                target.flipX = true;
                player.AddForceX(Acceleration * Time.deltaTime);
            }
            if (movementplayer.x < -0.5f) FacingDirection = -1;
            if (movementplayer.x > 0.5f) FacingDirection = 1;
        }

        animator.SetFloat("Speed", Mathf.Abs(player.linearVelocityX));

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
        if (callbackContext.performed && Grounded && !IsDashing) player.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
    }
    public void HandleDash(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.started && CanDash && !IsDashing)
        {
            StartCoroutine(Dash());
        }
    }
    private IEnumerator Dash()
        {
        IsDashing = true;
        CanDash = false;
        animator.SetBool("isDash", true);
        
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
        animator.SetBool("isDash", false);
        player.linearVelocity = OriginalVelocity;
   }

    internal void Die()
    {
        throw new NotImplementedException();
    }

       
    }
