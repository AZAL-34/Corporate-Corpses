using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    private float timeAlive;
    private GameObject player;
    private PlayerController playerController;
    private Rigidbody2D rb;

    public int timeLimit;

    void Start()
    {
        timeAlive = 0f;
        player = GameObject.FindWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
        transform.LookAt(player.transform.position);
        rb.AddForce(transform.forward * 300);
    }

    void Update()
    {
        timeAlive += Time.deltaTime;
        transform.rotation = new Quaternion(0, 0, 0, 0);
        if (timeAlive >= timeLimit)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == player)
        {
            playerController.TakeDamage();
        }
    }
}
