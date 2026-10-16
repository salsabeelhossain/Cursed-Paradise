using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    private Rigidbody2D rigidBody;
    public float speedX, speedY;
    private Animator animator;
    private Vector2 moveInput;
    private float baseSpeed;

    public float boostTimeRemaining { get; private set; }

    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        baseSpeed = moveSpeed;
    }

    void Update()
    {
        if (UIManager.isGamePaused == true)
        {
            return;
        }

        if (boostTimeRemaining > 0)
        {
            boostTimeRemaining -= Time.deltaTime;
            if (boostTimeRemaining <= 0)
            {
                boostTimeRemaining = 0;
                moveSpeed = baseSpeed;
            }
        }

        speedX = Input.GetAxisRaw("Horizontal");
        speedY = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(speedX, speedY).normalized;
        rigidBody.linearVelocity = moveInput * moveSpeed;
        animator.SetBool("isWalking", moveInput != Vector2.zero);
        if (moveInput != Vector2.zero)
        {
            animator.SetFloat("InputX", moveInput.x);
            animator.SetFloat("InputY", moveInput.y);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        moveSpeed = baseSpeed * multiplier;
        boostTimeRemaining = duration;
    }
}