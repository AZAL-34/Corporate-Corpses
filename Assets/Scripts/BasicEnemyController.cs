using UnityEngine;

public class BasicEnemyController : MonoBehaviour
{
    public GameObject projectile;
    public PlayerController player;
    public int health;
    public int maxHealth;

    private AudioSource audioSource;

    private int attackDelay;
    private float attackTimer;

    private void FireProjectile()
    {
        Instantiate(projectile, transform);
    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        health = maxHealth;
        attackDelay = Random.Range(1, 4);
        attackTimer = 0f;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        attackTimer += Time.deltaTime;
        if (attackTimer >= attackDelay)
        {
            FireProjectile();
            attackTimer = 0f;
            attackDelay = Random.Range(1, 4);
        }
        if (health == 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Sword"))
        {
            collision.gameObject.GetComponent<AudioSource>().Play();
            health -= player.attackDamage;
        }
    }
}
