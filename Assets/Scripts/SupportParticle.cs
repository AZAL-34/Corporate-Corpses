using UnityEngine;

public class SupportParticle : MonoBehaviour
{
    public GameObject target;

    private SupportEnemyController parent;
    private Rigidbody2D rb;

    void Start()
    {
        parent = GetComponentInParent<SupportEnemyController>();
        if (parent.target == null)
        {
            target = GameObject.FindWithTag(parent.targetTag);
        }
        else
        {
            target = parent.target;
        }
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
