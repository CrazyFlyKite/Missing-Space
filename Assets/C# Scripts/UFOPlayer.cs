using UnityEngine;

public class UFOPlayer : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public float moveInput;
    private bool facingRight;

    private new Rigidbody2D rigidbody;
    private new AudioSource audio;
    private GameObject game;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        game = GameObject.FindGameObjectWithTag("GameController");
        audio = GetComponent<AudioSource>();
    }

    private void FixedUpdate()
    {
        if (Game.isActive)
        {
            rigidbody.velocity = new Vector2(moveInput * speed, rigidbody.velocity.y);
            moveInput = Input.GetAxisRaw("Horizontal");

            if (facingRight && moveInput > 0)
                Flip();
            else if (!facingRight && moveInput < 0)
                Flip();
        }
        else
        {
            rigidbody.velocity = new Vector2(0, rigidbody.velocity.y);
        }
    }

    private void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)))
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
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 Scaler = transform.localScale;
        Scaler.x *= -1;
        transform.localScale = Scaler;
    }
}
