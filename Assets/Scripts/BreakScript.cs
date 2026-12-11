using System;
using UnityEngine;

public class BreakScript : MonoBehaviour
{
    [SerializeField]
    private GameObject BreakHitbox;

    [SerializeField] private Sprite BrokenSprite;
    [SerializeField] private Vector2 TransformChange = Vector2.zero;

    private Sprite FixedSprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FixedSprite = GetComponent<SpriteRenderer>().sprite;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Attack"))
        {
            Break();
        }
    }

    public void Break()
    {
        GameManager.ObjBreak();
        BreakHitbox.SetActive(false);
        GetComponent<SpriteRenderer>().sprite = BrokenSprite;
        transform.position +=  (Vector3)TransformChange;
    }

    public void Reset()
    {
        if (!BreakHitbox.active)
        {
            GetComponent<SpriteRenderer>().sprite = FixedSprite;
            BreakHitbox.SetActive(true);
            transform.position -=  (Vector3)TransformChange;
        }
    }
}
