using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyPatrol : MonoBehaviour
{
    public float speed = 3f;
    public Transform pointA;
    public Transform pointB;
    public int damage = 1;

    private Transform target;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        target = pointB;
        if (anim != null) anim.SetBool("IsMoving", true);
    }

    void Update()
    {
        if (pointA == null || pointB == null) return;

        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            target = (target == pointA) ? pointB : pointA;
            Vector3 scale = transform.localScale;
            scale.x *= -1f;
            transform.localScale = scale;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (GameManagerHUD.Instance != null)
            {
                GameManagerHUD.Instance.TakeDamage(damage, "Cuidado com o inimigo!");
            }
        }
    }
}
