using UnityEngine;

public class PlayerClimb : MonoBehaviour
{
    public float climbSpeed = 3f;
    private bool isClimbing = false;
    private float verticalInput;

    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        verticalInput = Input.GetAxisRaw("Vertical");

        if (isClimbing)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, verticalInput * climbSpeed);
            rb.gravityScale = 0;

            if (anim != null)
                anim.SetBool("isClimbing", verticalInput != 0);
        }
        else
        {
            rb.gravityScale = 1;

            if (anim != null)
                anim.SetBool("isClimbing", false);
        }
    }

    void OnTriggerStay2D(Collider2D other)
{
    if (other.CompareTag("Ladder"))
    {
        isClimbing = true;
    }
}

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            isClimbing = false;
        }
    }
}
