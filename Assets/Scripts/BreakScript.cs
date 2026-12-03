using System;
using UnityEngine;

public class BreakScript : MonoBehaviour
{
    [SerializeField]
    private GameObject BreakHitbox;
    [SerializeField]
    private Sprite BrokenSprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Break()
    {
        BreakHitbox.SetActive(false);
        GetComponent<SpriteRenderer>().sprite = BrokenSprite;
    }
}
