using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class UpgradeChest : MonoBehaviour
{
    public GameObject lastArena;
    public PlayerController player;
    public Sprite openSprite;

    private AudioSource audioSource;
    private bool opened;
    private SpriteRenderer spriteRend;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    void Open()
    {
        int rand;
        rand = Random.Range(1, 3);
        switch (rand)
        {
            case 1: player.UpgradeAttackDamage(); break;
            case 2: player.UpgradeAttackSpeed(); break;
            case 3: player.UpgradeHealth(); break;
            default: Debug.Log("Something's gone wrong here"); break;
        }
        spriteRend.sprite = openSprite;
        audioSource.Play();
        opened = true;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (
            collision.gameObject.CompareTag("Player")
            && !opened
            && (lastArena.transform.childCount == 0 || lastArena == null)
        )
        {
            Open();
        }
    }
}
