using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20f;
    private EnemyHealth enemyhealth;
    private Animator animator;

    private void Awake()
    {
    animator = GetComponent<Animator>();
    }  


    private void Update()
    {
        MoveProjectile();
    }

    private void MoveProjectile()
    {
        transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            if(enemyHealth != null)
            {
                enemyHealth.OntakingDamage(16);
                Destroy(gameObject);
            }
            Destroy(gameObject);
        }
    }
}