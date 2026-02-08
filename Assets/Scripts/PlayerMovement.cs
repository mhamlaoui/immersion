using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    private float rollTimer;
    private float rollSpeed = 10f;
    [SerializeField] private float rollDuration = 0.4f;
    [SerializeField] public float speed;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private GameObject pauseMenu;
    private const float speedjump = 10f; 
    private int jumpCount;
    private int maxJumps = 2;
    
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private float horizontalInput;
    private bool isDead = false;

    private void Start()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        body.freezeRotation = true;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePauseMenu();
        }

        if (isDead)
        {
            body.linearVelocity = new Vector2(0, 0);
            body.gravityScale = 100;
            return;
        }
        
        horizontalInput = Input.GetAxis("Horizontal");

        if (horizontalInput > 0.01f)
            transform.localScale = Vector3.one;
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);

        if (onWall() && !isGrounded())
        {
            body.gravityScale = 0.5f;
            if (body.linearVelocity.y < 0)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, body.linearVelocity.y * 0.5f);
            }
        }
        else
        {
            body.gravityScale = 3f;
            body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);
        }

        if (isGrounded() || onWall())
        {
            jumpCount = 0;
        }

        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumps)
        {
            Jump();
            jumpCount++;
        }

        if (Input.GetKeyDown(KeyCode.E) && isGrounded() && !onWall() && !isRolling() && horizontalInput != 0)
        {
            Roll();
        }

        if (isRolling())
        {
            body.linearVelocity = new Vector2(transform.localScale.x * rollSpeed, body.linearVelocity.y);
            rollTimer -= Time.deltaTime;
            return; 
        }

        anim.SetBool("run", horizontalInput != 0);
        anim.SetBool("grounded", isGrounded());
    }

    private void Roll()
    {
        rollTimer = rollDuration;
        anim.SetTrigger("roll");
        AudioManager.Instance.PlayRollSound();
    }

    private void Jump()
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, speedjump);
        anim.SetTrigger("jump");

        if (jumpCount == 0)
        {
            AudioManager.Instance.PlayJumpSound();
        }
        else if (jumpCount == 1)
        {
            AudioManager.Instance.PlayDoubleJumpSound();
        }
    }

    private bool isRolling()
    {
        return rollTimer > 0f;
    }

    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }
    
    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer);
        return raycastHit.collider != null;
    }
    
    public bool canAttack()
    {
        return horizontalInput == 0 && isGrounded() && !onWall();
    }
    
    public void PlayDamageSound()
    {
        AudioManager.Instance.PlayDamageSound();
    }

    public void PlayDeathSound()
    {
        AudioManager.Instance.PlayDeathSound();
    }
    
    public void SetDead(bool dead)
    {
        isDead = dead;
        if (isDead)
        {
            Debug.Log("Personnage immobile avec le son de mort");
        }
    }

    private void TogglePauseMenu()
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(!pauseMenu.activeSelf);
            Time.timeScale = pauseMenu.activeSelf ? 0f : 1f;
        }
    }
}
