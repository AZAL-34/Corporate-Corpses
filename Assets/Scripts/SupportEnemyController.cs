using UnityEngine;

public class SupportEnemyController : MonoBehaviour
{
    public GameObject particle;
    public GameObject target;
    public int health;
    public int maxHealth;
    public string targetTag;

    private PlayerController player;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        health = maxHealth;
        if (target == null)
        {
            target = GameObject.FindWithTag(targetTag);
        }
    }

    void Update()
    {
        if (target == null)
        {
            target = GameObject.FindWithTag(targetTag);
        }
        if (target != null)
        {
            Instantiate(particle, transform);
        }
        if (health <= 0)
        {
            if (target != null)
            {
                if (target.GetComponent<BasicEnemyController>() != null)
                {
                    target.GetComponent<BasicEnemyController>().invincible = false;
                }
                else if (target.GetComponent<SpawnerEnemyController>() != null)
                {
                    target.GetComponent<SpawnerEnemyController>().invincible = false;
                }
            }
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
