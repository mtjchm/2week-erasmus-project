using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
public class Movement : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D player;
    private Vector2 movementplayer = Vector2.zero;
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
        if (movementplayer.x < -0.5) player.AddForceX(-1000 * Time.deltaTime);
        if (movementplayer.x > 0.5) player.AddForceX(1000 * Time.deltaTime);
    }
    public void HandleJump(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed) player.AddForce(Vector2.up * 5f, ForceMode2D.Impulse);
    }
}