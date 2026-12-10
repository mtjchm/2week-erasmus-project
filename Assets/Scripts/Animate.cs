using System.Collections;
using UnityEngine;

public class Animate : MonoBehaviour
{
    [SerializeField]
    private Sprite sprite1;
    [SerializeField]
    private Sprite sprite2;

    [SerializeField] private float speed;

    private SpriteRenderer sr;
    private float lastStart;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr =  gameObject.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - lastStart > 2*speed)
        {
            StartCoroutine(ChangeSprite());
            lastStart = Time.time;
        }
    }

    public IEnumerator ChangeSprite()
    {
        if ((int)(Time.time * 100) % 2 == 1)
        {
            sr.sprite = sprite2;
            yield return new  WaitForSeconds(speed);
            sr.sprite = sprite1;
            yield return new  WaitForSeconds(speed);
        }
        else
        {
            sr.sprite = sprite1;
            yield return new  WaitForSeconds(speed);
            sr.sprite = sprite2;
            yield return new  WaitForSeconds(speed);
        }
    }
}
