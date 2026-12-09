using UnityEngine;

public class SupportParticle : MonoBehaviour
{
    public GameObject target;

    private Rigidbody2D rb;

    void Start()
    {
        target = GameObject.FindWithTag("Enemy");
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (target != null)
        {
            transform.LookAt(target.transform.position);
        }
        else
        {
            Destroy(gameObject);
        }
        rb.AddForce(transform.forward * 30);
        transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("it's colliding");
        if (collision.gameObject == target)
        {
            Debug.Log("it's doing the if statement");
            target.GetComponent<BasicEnemyController>().health = target.GetComponent<BasicEnemyController>().maxHealth + 1;
            Destroy(gameObject);
        }
    }
}
