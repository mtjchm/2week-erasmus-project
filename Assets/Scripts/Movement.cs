using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Controls;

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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    public void HandleMovement(InputAction.CallbackContext callbackContext)
    {
        movementplayer = callbackContext.ReadValue<Vector2>();
    }
    // Update is called once per frame
    void Update()
    {
        Debug.Log(movementplayer);
        if (player.linearVelocityX <= MaxSpeed)
        {
            if (movementplayer.x < -0.5) player.AddForceX(-Acceleration * Time.deltaTime);
            if (movementplayer.x > 0.5) player.AddForceX(Acceleration * Time.deltaTime);
        }
        List<Collider2D> colliders = new List<Collider2D>();
        player.GetAttachedColliders(colliders);
        Collider2D col = colliders[1];
        Debug.Log(col.Overlap(colliders));
        Grounded = col.Overlap(colliders) > 0;

        //player.linearVelocityX =  Mathf.Clamp(player.linearVelocityX, -MaxSpeed, MaxSpeed);
    }
    public void HandleJump(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed && Grounded) player.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
        
    }
}