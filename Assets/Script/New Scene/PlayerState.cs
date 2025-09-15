using UnityEngine;

public class PlayerState : MonoBehaviour
{
    private PlayerController playerController;

    Animator animator;

    private bool grounded;
    private Vector3 playerVelocity;
    [SerializeField] private float fallingDelayTime;
    [SerializeField] private float fallingTime;

    private int animVertical;
    private int animHorizontal;

    public enum State
    {
        Idle,
        Moving,
        Jumping,
        Falling
    }

    [Header("Player State")]
    public State state;
    public bool isIdle;
    private bool isJumping;
    private bool isFalling;
    public float velocityMagnitude;
    public float velocityY;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        fallingDelayTime = 0.1f;
        fallingTime = 0f;
        isIdle = true;
        isJumping = false;
        isFalling = false;
    }

    private void Update()
    {
        playerController.ReadPlayerState(out grounded, out playerVelocity);
        velocityY = playerVelocity.y;

        UpdateState();
        CheckFallingState();
        Animation();
    }


    //cập nhật trạng thái chuyển động của nhân vật
    private void UpdateState()
    {
        velocityMagnitude = playerVelocity.magnitude;
        if (grounded)
        {
            if (velocityMagnitude == 0)
            {
                state = State.Idle;
                isIdle = true;
                isJumping = false;
                isFalling = false;
            }
            else
            {
                state = State.Moving;
                isIdle = false;
                isJumping = false;
                isFalling = false;
            }

            fallingTime = 0f;
            return;
        }

        if (playerVelocity.y > 0)
        {
            state = State.Jumping;
            isIdle = false;
            isJumping = true;
            isFalling = false;
            return;
        }
    }

    private void CheckFallingState()
    {
        if (!grounded && playerVelocity.y < 0 && !isFalling)
        {
            fallingTime += Time.deltaTime;

            if (fallingTime > fallingDelayTime)
            {
                state = State.Falling;
                isIdle = false;
                isJumping = false;
                isFalling = true;
                fallingTime = 0f;
            }
        }
    }

    private void CheckKeyPress()
    {
        animVertical = 0;
        animHorizontal = 0;

        if (Input.GetKey(KeyCode.A))
        {
            animHorizontal--;
        }

        if (Input.GetKey(KeyCode.D))
        {
            animHorizontal++;
        }

        if (Input.GetKey(KeyCode.W))
        {
            animVertical++;
        }

        if (Input.GetKey(KeyCode.S))
        {
            animVertical--;
        }
    }

    private void Animation()
    {
        CheckKeyPress();

        animator.SetFloat("VelocityX", animHorizontal);
        animator.SetFloat("VelocityZ", animVertical);
        animator.SetBool("grounded", grounded);
        animator.SetBool("isJumping", isJumping);
        animator.SetBool("isFalling", isFalling);
    }
}