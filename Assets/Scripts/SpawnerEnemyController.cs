using UnityEngine;

public class SpawnerEnemyController : MonoBehaviour
{
    public bool invincible;
    public GameObject summon;
    public PlayerController player;
    public int health;
    public int maxHealth;
    public int minXSpawn;
    public int maxXSpawn;
    public int minYSpawn;
    public int maxYSpawn;

    private AudioSource audioSource;
    private int summonDelay;
    private float summonTimer;

    private void Summon()
    {
        Vector3 startPos = transform.position;
        int randX = Random.Range(minXSpawn, maxXSpawn);
        int randY = Random.Range(minYSpawn, maxYSpawn);
        transform.position = new Vector3(randX, randY, 0);
        Instantiate(summon, transform);
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.transform.SetParent(transform.parent);
        }
        transform.position = startPos;
    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        health = maxHealth;
        summonDelay = Random.Range(1, 4);
        summonTimer = 0f;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        summonTimer += Time.deltaTime;
        if (summonTimer >= summonDelay)
        {
            Summon();
            summonTimer = 0f;
            summonDelay = Random.Range(3, 5);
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