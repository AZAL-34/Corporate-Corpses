using UnityEngine;

public class Sword : MonoBehaviour
{
    private float startTime;
    private PlayerController player;
    private Rigidbody2D rb;

    void Start()
    {
        startTime = Time.time;
        player = FindAnyObjectByType<PlayerController>();
        rb = GetComponent<Rigidbody2D>();

        // throw the sword left if the player is facing left
        if (player.directionEnum == PlayerController.Direction.LEFT)
        {
            transform.Rotate(new Vector3(0, 0, 180));
            rb.AddForce(-player.transform.right * 1000f);
        }

        // throw the sword right if the player is facing right
        else if (player.directionEnum == PlayerController.Direction.RIGHT)
        {
            rb.AddForce(player.transform.right * 1000f);
        }

        // throw the sword up if the player is not facing left or right
        else
        {
            rb.AddForce(player.transform.up * 1000f);
            transform.Rotate(new Vector3(0, 0, 90)); // visually face upwards
        }
    }

    void Update()
    {
        // destroy the gameobject if it has existed for 1 second or longer
        if (Time.time - startTime >= 1)
        {
            Destroy(gameObject);
        }
    }
}