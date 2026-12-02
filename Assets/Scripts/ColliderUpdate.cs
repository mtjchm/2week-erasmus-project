using UnityEngine;

public class ColliderUpdate : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(GetComponents<Collider2D>().Length);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("SolidFromTop") && GetComponents<Collider2D>()[1].IsTouching(other))
        {
            other.isTrigger = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("SolidFromTop"))
        {
            other.isTrigger = true;
        }
    }
}
