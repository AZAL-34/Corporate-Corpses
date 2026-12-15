using UnityEngine;

public class UpgradeChest : MonoBehaviour
{
    public GameObject lastArena; // the spawn trigger of the last arena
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
        rand = Random.Range(1, 4); // randomise the stat to upgrade
        switch (rand)
        {
            case 1: player.UpgradeAttackDamage(); break;
            case 2: player.UpgradeAttackSpeed(); break;
            case 3: player.UpgradeHealth(); break;
            default: Debug.LogError("Something's gone wrong here"); break;
        }
        spriteRend.sprite = openSprite; // visually open the chest
        audioSource.Play();
        opened = true;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (
            collision.gameObject.CompareTag("Player")
            && !opened // require the chest to not already be opened
            // and the previous arena to be cleared (or null)
            && (lastArena.transform.childCount == 0 || lastArena == null)
        )
        {
            Open();
        }
    }
}
