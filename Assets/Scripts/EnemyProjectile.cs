using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    private float timeAlive;
    private GameObject player;
    private PlayerController playerController;
    private Rigidbody2D rb;

    public int timeLimit; // seconds the projectile should exist for

    void Start()
    {
        timeAlive = 0f;
        player = GameObject.FindWithTag("Player"); // find the player
        playerController = player.GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
        transform.LookAt(player.transform.position); // face towards the player
        rb.AddForce(transform.forward * 300); // move towards the player
    }

    void Update()
    {
        timeAlive += Time.deltaTime;
        transform.rotation = new Quaternion(0, 0, 0, 0); // visually reset rotation
        if (timeAlive >= timeLimit)
        {
            Destroy(gameObject); // destroy if it's been around too long
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == player)
        {
            playerController.TakeDamage(); // damage the player
        }
    }
}
