using UnityEngine;

public class BreakableWall : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D c)
    {
        if (c.gameObject.CompareTag("Player")) Destroy(gameObject);
    }
}
