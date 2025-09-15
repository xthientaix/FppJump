using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController characterController;
    private AudioSource audioSource;

    private float moveX;
    private float moveZ;
    [SerializeField] private bool moveable;

    private Vector3 characterVelocity;
    private float characterVelocityY;

    [Header("Speed")]
    [SerializeField] float moveSpeed;
    [SerializeField] private float jumpSpeed;

    [Header("Gravity")]
    [SerializeField] private float gravityForceBonus;
    private const float gravityForce = -9.81f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        moveSpeed = 5f;
        jumpSpeed = 22f;

        gravityForceBonus = -20f;

        moveable = true;
        Moveable(moveable);
    }

    private void Update()
    {
        CharacterMovement();
    }

    private void CharacterMovement()    //hàm di chuyển player
    {
        moveX = Input.GetAxisRaw("Horizontal");
        moveZ = Input.GetAxisRaw("Vertical");

        characterVelocity = (transform.right * moveX + transform.forward * moveZ).normalized * moveSpeed;

        if (characterController.isGrounded)
        {
            ResetGravity();

            //nhảy
            if (CheckInputJump())
            {
                audioSource.Play();
                characterVelocityY = gravityForce + jumpSpeed;
            }
        }

        //tính toán vận tốc tổng hợp theo chiều dọc thay đổi trong suốt quá trình nhảy
        //làm player rơi xuống nhanh hơn , đỡ bị cảm giác rơi chậm (lơ lửng)
        characterVelocityY += (gravityForce + gravityForceBonus) * Time.deltaTime;

        //áp dụng vận tốc tổng hợp chiều dọc đã tính toán dô player
        characterVelocity.y = characterVelocityY;

        //di chuyển player
        characterController.Move(characterVelocity * Time.deltaTime);
    }

    public bool Moveable(bool moveable)
    {
        this.moveable = moveable;
        return moveable;
    }

    private bool CheckInputJump()
    {
        return Input.GetButtonDown("Jump");
    }

    private void ResetGravity()
    {
        characterVelocityY = gravityForce;
    }

    public void ReadPlayerState(out bool grounded, out Vector3 velocity)
    {
        grounded = characterController.isGrounded;
        velocity = characterController.velocity;
    }
}
