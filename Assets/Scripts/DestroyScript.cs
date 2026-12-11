using System.Collections;
using UnityEngine;

namespace DefaultNamespace
{
    public class DestroyScript : MonoBehaviour
    {
        
        [SerializeField]
        private GameObject BreakHitbox;

        [SerializeField] private Sprite BrokenSprite;
        [SerializeField] private Vector2 TransformChange = Vector2.zero;
        [SerializeField] private float speed = 1.0F;
        private Sprite FixedSprite;
        private SpriteRenderer sr;

        void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            FixedSprite = sr.sprite;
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
            transform.position +=  (Vector3)TransformChange;
            sr.sprite = BrokenSprite;
            StartCoroutine(BreakCR());
        }

        private IEnumerator BreakCR()
        {
            yield return new WaitForSeconds(speed);
            sr.sprite = null;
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
}