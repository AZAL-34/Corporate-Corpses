using UnityEngine;

public class SupportEnemyController : MonoBehaviour
{
    public GameObject particle;
    public int health;
    public int maxHealth;

    private PlayerController player;
    private GameObject target;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        health = maxHealth;
    }

    void Update()
    {
        if (GameObject.FindWithTag("Enemy") != null)
        {
            Instantiate(particle, transform);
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
