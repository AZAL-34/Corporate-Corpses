using UnityEngine;

public class SupportParticle : MonoBehaviour
{
    public GameObject target;

    // the support enemy that created the particle
    private SupportEnemyController parent;
    private Rigidbody2D rb;

    void Start()
    {
        parent = GetComponentInParent<SupportEnemyController>();
        target = parent.target; // get target from the parent
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        transform.LookAt(target.transform.position); // face towards the target
        // move towards the target
        transform.Translate(transform.forward * 30 * Time.deltaTime);
        // visually reset rotation
        transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == target)
        {
            // set the target to be invincible
            if (target.GetComponent<BasicEnemyController>() != null)
            {
                target.GetComponent<BasicEnemyController>().invincible = true;
            }
            else if (target.GetComponent<SpawnerEnemyController>() != null)
            {
                target.GetComponent<SpawnerEnemyController>().invincible = true;
            }
            Destroy(gameObject);
        }
    }
}
