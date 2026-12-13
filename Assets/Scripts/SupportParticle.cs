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
        transform.Translate(transform.forward * 30 * Time.deltaTime);
        transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == target)
        {
            if (target.GetComponent<BasicEnemyController>() != null)
            {
                target.GetComponent<BasicEnemyController>().health = target.GetComponent<BasicEnemyController>().maxHealth + 1;
            }
            else if (target.GetComponent<SpawnerEnemyController>() != null)
            {
                target.GetComponent<SpawnerEnemyController>().health = target.GetComponent<SpawnerEnemyController>().maxHealth + 1;
            }
            Destroy(gameObject);
        }
    }
}
