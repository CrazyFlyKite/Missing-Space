using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public float moveInput;
    private bool facingRight;

    private new Rigidbody2D rigidbody;
    private new AudioSource audio;
    private new Animator animation;
    private GameObject game;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        animation = GetComponent<Animator>();
        audio = GetComponent<AudioSource>();
        game = GameObject.FindGameObjectWithTag("GameController");
    }

    private void FixedUpdate()
    {
        if (Game.isActive)
        {
            rigidbody.velocity = new Vector2(moveInput * speed, rigidbody.velocity.y);
            moveInput = Input.GetAxisRaw("Horizontal");

            if (moveInput == 0)
                animation.SetBool("isRun", false);
            else
                animation.SetBool("isRun", true);

            if (facingRight && moveInput > 0)
                Flip();
            else if (!facingRight && moveInput < 0)
                Flip();
        }
        else
        {
            rigidbody.velocity = new Vector2(0, rigidbody.velocity.y);
            animation.SetBool("isRun", false);
        }
    }

    private void Update()
    {
        if (Game.isActive)
            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) && Trigger.isGrounded)
                Jump();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Respawn"))
            game.GetComponent<Game>().ResetGame();
    }

    public void Jump()
    {
        rigidbody.velocity = Vector2.up * jumpForce;
        audio.Play();
        animation.SetTrigger("Jump");
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 Scaler = transform.localScale;
        Scaler.x *= -1;
        transform.localScale = Scaler;
    }
}
