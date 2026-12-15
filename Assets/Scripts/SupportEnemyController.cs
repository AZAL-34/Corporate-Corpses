using UnityEngine;

public class SupportEnemyController : MonoBehaviour
{
    public GameObject particle; // the particle prefab to track protection
    public GameObject target; // the enemy to protect
    public int health;
    public int maxHealth;
    public string targetTag; // the tag of the enemy to protect

    private PlayerController player;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        health = maxHealth;
        // if there is no gameobject reference given - for example, if the support
        // enemy or its target is spawned in by a spawner, then attempt to find a
        // target from the provided tag. this is used in start() if the support
        // enemy is spawned by a spawner.
        if (target == null)
        {
            target = GameObject.FindWithTag(targetTag);
        }
    }

    void Update()
    {
        // this is used in update() if the support enemy's target is spawned by a
        // spawner.
        if (target == null)
        {
            target = GameObject.FindWithTag(targetTag);
        }
        if (target != null)
        {
            // visually indicate which enemy is being protected
            Instantiate(particle, transform);
        }
        if (health <= 0)
        {
            if (target != null)
            {
                // stop protecting the target on death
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
