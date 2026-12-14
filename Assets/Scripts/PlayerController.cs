using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private enum State
    {
        IDLE,
        WALK,
        HURT
    }

    public enum Direction
    {
        DOWN,
        LEFT,
        RIGHT
    }

    public CameraController camera;
    public ConstantForce2D gravity; // gravity local to the player
    public Direction directionEnum;
    public GameObject swordPrefab;
    public float attackDelay;
    public float attackTime;
    public int attackDamage;
    public int maxHealth;
    public int moveSpeed;

    // all sprites to use
    public Sprite IdleDown;
    public Sprite IdleLeft;
    public Sprite IdleRight;
    public Sprite WalkDown;
    public Sprite WalkLeft;
    public Sprite WalkRight;
    public Sprite HurtDown;
    public Sprite HurtLeft;
    public Sprite HurtRight;

    // UI stat displays
    public TMP_Text AttackDamageText;
    public TMP_Text AttackDelayText;
    public TMP_Text HealthText;

    public Vector2 direction;

    private AudioSource audioSource;
    private float hurtTimer;
    private float hurtTime = 0.5f;
    private int currentHealth;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRend;
    private State state;

    public void TakeDamage()
    {
        if (state != State.HURT)
        {
            currentHealth--; // reduce health
            state = State.HURT; // disable movement
            hurtTimer = 0f;
            HealthText.text = $"HP: {currentHealth}/{maxHealth}";
        }
    }

    public void UpgradeHealth()
    {
        maxHealth++; // increase max health
        currentHealth = maxHealth; // heal to full
        HealthText.text = $"HP: {currentHealth}/{maxHealth}"; // update UI
    }

    public void UpgradeAttackDamage()
    {
        attackDamage++; // increase attack damage
        currentHealth = maxHealth; // heal to full
        AttackDamageText.text = $"Attack Damage: {attackDamage}"; // update UI
        HealthText.text = $"HP: {currentHealth}/{maxHealth}"; // update UI
    }

    public void UpgradeAttackSpeed()
    {
        attackDelay -= 0.1f; // decrease attack delay
        currentHealth = maxHealth; // heal to full
        AttackDelayText.text = $"Attack Delay: {attackDelay} Sec."; // update UI
        HealthText.text = $"HP: {currentHealth}/{maxHealth}"; // update UI
    }

    void Attack()
    {
        Instantiate(swordPrefab, transform); // create the sword
        transform.DetachChildren(); // enable sword to move fully independently to the player
        audioSource.Play();
    }

    void GetInput()
    {
        if (Input.GetKey(KeyCode.W))
        {
            if (state != State.HURT) // only allow movement if player is not currently being hurt
            {
                gravity.force = Vector2.zero;
                transform.Rotate(new Vector3(0, 0, 100) * Time.deltaTime); // rotate player anti-clockwise
                directionEnum = Direction.DOWN;
            }
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (state != State.HURT)
            {
                state = State.WALK;
                direction += Vector2.left; // this one is used for actual movement
                directionEnum = Direction.LEFT; // this one is used for upfating the sprite
            }
        }
        if (Input.GetKey(KeyCode.S))
        {
            if (state != State.HURT)
            {
                gravity.force = Vector2.zero; // disable gravity
                transform.Rotate(new Vector3(0, 0, -100) * Time.deltaTime); // rotate player clockwise
                directionEnum = Direction.DOWN;
            }
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            if (state != State.HURT)
            {
                state = State.WALK;
                direction += Vector2.right;
                directionEnum = Direction.RIGHT;
            }
        }
        if (Input.GetKeyUp(KeyCode.W))
        {
            if (state == State.WALK)
            {
                gravity.force = (
                    -transform.up // there's no transform.down so transform.up is inverted
                    * 9.8f // 9.8 is the generally accepted value of earth's gravity
                );
            }
        }
        if (Input.GetKeyUp(KeyCode.A))
        {
            if (state == State.WALK)
            {
                direction -= Vector2.left;
            }
        }
        if (Input.GetKeyUp(KeyCode.S))
        {
            if (state == State.WALK)
            {
                gravity.force = -transform.up * 9.8f;
            }
        }
        if (Input.GetKeyUp(KeyCode.D))
        {
            if (state == State.WALK)
            {
                direction -= Vector2.right;
            }
        }
        if (direction == Vector2.zero && state == State.WALK)
        {
            state = State.IDLE;
        }
    }

    void UpdateSprite() // change player sprite based on state and direction
    {
        if (state == State.IDLE)
        {
            if (directionEnum == Direction.DOWN)
            {
                spriteRend.sprite = IdleDown;
            }
            else if (directionEnum == Direction.LEFT)
            {
                spriteRend.sprite = IdleLeft;
                spriteRend.flipX = true;
            }
            else if (directionEnum == Direction.RIGHT)
            {
                spriteRend.sprite = IdleRight;
                spriteRend.flipX = false;
            }
        }
        else if (state == State.WALK)
        {
            if (directionEnum == Direction.DOWN)
            {
                spriteRend.sprite = WalkDown;
            }
            else if (directionEnum == Direction.LEFT)
            {
                spriteRend.sprite = WalkLeft;
                spriteRend.flipX = true;
            }
            else if (directionEnum == Direction.RIGHT)
            {
                spriteRend.sprite = WalkRight;
                spriteRend.flipX = false;
            }
        }
        else if (state == State.HURT)
        {
            if (directionEnum == Direction.DOWN)
            {
                spriteRend.sprite = HurtDown;
            }
            else if (directionEnum == Direction.LEFT)
            {
                spriteRend.sprite = HurtLeft;
                spriteRend.flipX = true;
            }
            else if (directionEnum == Direction.RIGHT)
            {
                spriteRend.sprite = HurtRight;
                spriteRend.flipX = false;
            }
        }
    }

    void Move()
    {
        if (state != State.HURT)
        {
            transform.Translate(direction * moveSpeed * Time.deltaTime);
        }
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        currentHealth = maxHealth;
        spriteRend = GetComponent<SpriteRenderer>();
        state = State.IDLE;
        attackTime = 0;
        direction = Vector2.zero;
        directionEnum = Direction.DOWN;
        gravity = GetComponent<ConstantForce2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        gravity.force = -(transform.up * 9.8f);
        GetInput();
        UpdateSprite();
        Move();
        attackTime += Time.deltaTime;
        if (attackTime >= attackDelay)
        {
            Attack();
            attackTime = 0;
        }
        if (state == State.HURT)
        {
            hurtTimer += Time.deltaTime;
            if (hurtTimer >= hurtTime)
            {
                state = State.IDLE;
                hurtTimer = 0f;
                direction = Vector2.zero;
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0;
            }
        }
        if (currentHealth == 0)
        {
            SceneManager.LoadScene("LoseScreen");
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Camera Trigger"))
        {
            CameraTrigger trigger = other.gameObject.GetComponent<CameraTrigger>();
            camera.locked = true;
            camera.lockpoint = trigger.lockpoint; // lock the camera to the lockpoint associated with the trigger collided with
        }
        else if (other.gameObject.CompareTag("Camera Unlock"))
        {
            camera.locked = false; // unlock the camera
        }
    }
}