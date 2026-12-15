using UnityEngine;

public class SpawnerEnemyController : MonoBehaviour
{
    public bool invincible;
    public GameObject summon; // the enemy prefab to spawn
    public PlayerController player;
    public int health;
    public int maxHealth;
    public int minXSpawn; // the the leftmost X coordinate to spawn enemies
    public int maxXSpawn; // the rightmost X coordinate to spawn enemies
    public int minYSpawn; // the lowest Y coordinate to spawn enemies
    public int maxYSpawn; // the highest Y coordinate to spawn enemies

    private AudioSource audioSource;
    private int summonDelay; // the time to wait until the next spawn
    private float summonTimer; // the time since the last spawn

    private void Summon()
    {
        Vector3 startPos = transform.position;
        int randX = Random.Range(minXSpawn, maxXSpawn); // randomise X
        int randY = Random.Range(minYSpawn, maxYSpawn); // randomise Y
        transform.position = new Vector3(randX, randY, 0); // go to the new position
        Instantiate(summon, transform); // spawn the enemy at the new position
        for (int i = 0; i < transform.childCount; i++)
        {
            // set the spawned enemy to be counted under the room's spawn trigger
            transform.GetChild(i).gameObject.transform.SetParent(transform.parent);
        }
        transform.position = startPos; // go back to the old position
    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        health = maxHealth;
        summonDelay = Random.Range(1, 4); // shorter wait for the first spawn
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
            summonDelay = Random.Range(3, 5); // longer wait for subsequesnt spawns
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