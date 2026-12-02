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
        if (player.directionEnum == PlayerController.Direction.LEFT)
        {
            transform.Rotate(new Vector3(0, 0, 180));
            rb.AddForce(-player.transform.right * 1000f);
        }
        else if (player.directionEnum == PlayerController.Direction.RIGHT)
        {
            rb.AddForce(player.transform.right * 1000f);
        }
        else
        {
            rb.AddForce(player.transform.up * 1000f);
            transform.Rotate(new Vector3(0, 0, 90));
        }
    }

    void Update()
    {
        if (Time.time - startTime >= 1)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
