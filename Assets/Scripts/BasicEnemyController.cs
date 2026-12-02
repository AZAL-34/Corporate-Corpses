using UnityEngine;

public class BasicEnemyController : MonoBehaviour
{
    public PlayerController player;
    public int health;
    public int maxHealth;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        health = maxHealth;
    }

    void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Sword"))
        {
            health -= player.attackDamage;
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
        }
    }
}
