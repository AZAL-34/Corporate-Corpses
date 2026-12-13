using UnityEngine;

public class BasicEnemyController : MonoBehaviour
{
    public bool invincible;
    public GameObject projectile;
    public PlayerController player;
    public int health;
    public int maxHealth;

    private AudioSource audioSource;
    private bool flipped;
    private int attackDelay;
    private float attackTimer;
    private float flipDelay;
    private float flipTimer;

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
        flipDelay = 0.5f;
        flipTimer = 0f;
        flipped = false;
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

        flipTimer += Time.deltaTime;
        if (flipTimer >= flipDelay)
        {
            flipped = !flipped;
            GetComponent<SpriteRenderer>().flipX = flipped;
            flipTimer = 0f;
        }
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Sword") && !invincible)
        {
            collision.gameObject.GetComponent<AudioSource>().Play();
            health -= player.attackDamage;
        }
    }
}
