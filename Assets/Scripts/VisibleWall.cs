using UnityEngine;

public class VisibleWall : MonoBehaviour

{
    [SerializeField] SpriteRenderer target;   // objekt, který se bude zprůhledňovat
    [SerializeField, Range(0, 1)] float alpha = 0.4f;
    [SerializeField] float speed = 4f;

    float goal = 1f;

    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Player")) goal = alpha;
    }

    void OnTriggerExit2D(Collider2D c)
    {
        if (c.CompareTag("Player")) goal = 1f;
    }

    void Update()
    {
        if (!target) return;
        var col = target.color;
        col.a = Mathf.MoveTowards(col.a, goal, speed * Time.deltaTime);
        target.color = col;
    }
}
