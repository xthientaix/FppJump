using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{

    [SerializeField] ParticleSystem flyingParticleSystem;
    //[SerializeField] private float mouseSensitivity;

    private CharacterController characterController;

    private GameControllerNetwork gameControllerNetwork;

    private AudioSource audioSource;

    private Camera playerCamera;
    private float cameraVerticalAngle;
    private CameraFOVNetwork cameraFOV;

    private float playerRadius;
    private float playerHeight;

    private const float normalFOV = 60f;
    private const float flyingFOV = 100f;

    private Vector3 characterVelocity;                      //vector vận tốc chung của player
    private float characterVelocityY;                       //độ lớn vận tốc thêm vào theo chiều thẳng đứng (dùng khi nhảy)
    private Vector3 characterVelocityMomentum;              //vector vận tốc quán tính (dùng khi bay)


    [Space(15)]
    [Header("-----Momentum-----")]
    [SerializeField] private float momentumDragSpeed;       //tốc độ mất quán tính
    [SerializeField] private float momentumSpeedMultiplier;

    private float mouseX;
    private float mouseY;

    private float moveX;
    private float moveZ;


    [Space(15)]
    [Header("-----Speed-----")]
    [SerializeField] float moveSpeed;
    [SerializeField] private float jumpSpeed;


    [Space(15)]
    [Header("-----Gravity-----")]
    [SerializeField] private float gravityForceBonus;
    private const float gravityForce = -9.81f;


    [Header("-----Hook-----")]
    [Space(15)]
    [SerializeField] private Transform hookGun;
    [SerializeField] private Transform hook;
    [SerializeField] private Transform hookPosition;
    [SerializeField] private Vector3 hookHitPosition;
    [SerializeField] private float hookShotSpeed;
    [SerializeField] private float hookSpeed;
    [SerializeField] private float hookDistance;
    Transform raycastHitTransform;
    Vector3 hookOnTargetPosition;

    private float hookShotSize;

    public enum State
    {
        Normal,
        HookShotting,
        HookShotFlying,
        Dying
    }

    [SerializeField] private State state;

    [SerializeField] private State previousState;    //dùng khi pause game


    private void Awake()
    {
        gameControllerNetwork = GameObject.FindGameObjectWithTag("GameControllerNetwork").GetComponent<GameControllerNetwork>();
        playerCamera = transform.Find("PlayerCamera").GetComponent<Camera>();
        cameraFOV = playerCamera.transform.GetComponent<CameraFOVNetwork>();
        characterController = GetComponent<CharacterController>();

        audioSource = GetComponent<AudioSource>();

        playerCamera.transform.localRotation = Quaternion.identity;
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            if (IsServer)    //Nếu player này là người host
            {
                //player spawn ở zone 1
                gameObject.name = "Player 1";
                transform.position = gameControllerNetwork.spawnPoint[0].position;
            }
            else
            {
                //player spawn ở zone 2
                gameObject.name = "Player 2";
                transform.position = gameControllerNetwork.spawnPoint[1].position;
            }

            gameControllerNetwork.GetPlayer(gameObject);

            gameControllerNetwork.OffStartCamera();

            base.OnNetworkSpawn();
        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner)
        {
            gameControllerNetwork.OnStartCamera();
        }

        base.OnNetworkDespawn();
    }

    private void Start()
    {
        playerRadius = characterController.radius + characterController.skinWidth;
        playerHeight = characterController.height + characterController.skinWidth * 2;

        //mouseSensitivity = 1f;

        moveSpeed = 12f;

        hookShotSpeed = 40f;
        hookSpeed = 150f;
        hookGun.gameObject.SetActive(false);
        hook.gameObject.SetActive(false);

        characterVelocityMomentum = Vector3.zero;
        momentumDragSpeed = 3f;
        momentumSpeedMultiplier = 1.7f;

        state = State.Dying;
        previousState = state;
        flyingParticleSystem.Stop();
    }

    private void Update()
    {
        if (!IsOwner)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Owner ID : " + OwnerClientId);
        }

        switch (state)
        {
            case State.Normal:
                {
                    CharacterLook();
                    CharacterMovement();
                    HookShot();
                    break;
                }
            case State.HookShotting:
                {
                    HookShotting();
                    CharacterLook();
                    CharacterMovement();
                    break;
                }
            case State.HookShotFlying:
                {
                    CharacterLook();
                    HookShotMovement();
                    break;
                }
            default:
                break;
        };
    }

    private void LateUpdate()
    {
        hook.position = hookPosition.position;
        //lấy góc xoay của dây hook để chỉnh góc xoay của hook
        hook.eulerAngles = new(hookGun.eulerAngles.x, hookGun.eulerAngles.y, hookGun.eulerAngles.z);
    }

    private void CharacterLook()    //hàm góc nhìn thứ nhất FPP
    {
        mouseX = Input.GetAxisRaw("Mouse X");
        mouseY = Input.GetAxisRaw("Mouse Y");

        //nhìn ngang
        transform.Rotate(new Vector3(0, mouseX * 0.8f, 0), Space.Self);

        //nhìn dọc
        cameraVerticalAngle -= mouseY * 0.8f;
        cameraVerticalAngle = Mathf.Clamp(cameraVerticalAngle, -90f, 90f);      //giới hạn góc nhìn dọc
        playerCamera.transform.localEulerAngles = new Vector3(cameraVerticalAngle, 0, 0);
    }

    private void CharacterMovement()    //hàm di chuyển player
    {
        moveX = Input.GetAxisRaw("Horizontal");
        moveZ = Input.GetAxisRaw("Vertical");

        characterVelocity = (transform.right * moveX + transform.forward * moveZ) * moveSpeed;

        if (characterController.isGrounded)
        {
            ResetGravity();

            //nhảy
            if (CheckInputJump())
            {
                audioSource.Play();
                characterVelocityY = jumpSpeed;
            }
        }

        //tính toán vận tốc tổng hợp theo chiều dọc thay đổi trong suốt quá trình nhảy
        //làm player rơi xuống nhanh hơn , đỡ bị cảm giác rơi chậm (lơ lửng)
        characterVelocityY += (gravityForce + gravityForceBonus) * Time.deltaTime;

        //áp dụng vận tốc tổng hợp chiều dọc đã tính toán dô player
        characterVelocity.y = characterVelocityY;

        //áp dụng quán tính dô player khi vừa ngắt dây chuyển từ trạng thái HookShotFlying -> Normal
        characterVelocity += characterVelocityMomentum;

        //di chuyển player
        characterController.Move(characterVelocity * Time.deltaTime);

        if (characterVelocityMomentum.magnitude > 0f)
        {
            characterVelocityMomentum -= momentumDragSpeed * Time.deltaTime * characterVelocityMomentum;
            if (characterVelocityMomentum.magnitude < 3f)
            {
                characterVelocityMomentum = Vector3.zero;
            }
        }
    }

    private void HookShot()     //hàm bắn tia để lấy điểm bắn móc
    {
        if (CheckInputHookShot())
        {
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit raycastHit, hookDistance))
            {
                raycastHitTransform = raycastHit.transform;
                hookOnTargetPosition = raycastHit.point - raycastHitTransform.position;
                hookShotSize = 0f;
                hookGun.gameObject.SetActive(true);
                hook.gameObject.SetActive(true);
                state = State.HookShotting;
            }
        }
    }

    private void HookShotting()     //lấy điểm bắn móc thành công -> bắn ra móc
    {
        hookHitPosition = raycastHitTransform.position + hookOnTargetPosition;
        hookGun.LookAt(hookHitPosition);
        hookShotSize += hookSpeed * Time.deltaTime;
        hookGun.localScale = new Vector3(1, 1, hookShotSize);

        if (hookShotSize >= Vector3.Distance(transform.position, hookHitPosition))
        {
            state = State.HookShotFlying;
            cameraFOV.SetCameraFOV(flyingFOV);

            //bật hiệu ứng gió khi bay
            flyingParticleSystem.Play();
        }
    }

    private void HookShotMovement()     //player bay theo chiều bắn móc
    {
        hookHitPosition = raycastHitTransform.position + hookOnTargetPosition;
        hookGun.LookAt(hookHitPosition);
        Vector3 hookShotDirection = (hookHitPosition - transform.position).normalized;

        //di chuyển player theo chiều hook
        characterController.Move(hookShotSpeed * Time.deltaTime * hookShotDirection);

        //bay tới đủ gần cái hook thì tự động ngắt dây , chuyển về trạng thái thường
        //thu nhỏ scale dây hook trong quá trình bay
        float distance = Vector3.Distance(hookHitPosition, transform.position);
        hookGun.localScale = new Vector3(1, 1, distance);
        if (StopHookCondition(distance))
        {
            StopHookShot();
        }

        //ngắt dây giữa chừng bằng cách nhấn lại nút hook , chuyển về trạng thái thường (có quán tính)
        if (CheckInputHookShot())
        {
            characterVelocityMomentum = hookShotDirection * hookShotSpeed;
            StopHookShot();
        }

        //ngắt dây giữa chừng và nhảy giữa ko trung bằng cách nhấn nút nhảy khi đang hook , chuyển về trạng thái thường (có quán tính)
        if (CheckInputJump())
        {
            audioSource.Play();
            characterVelocityMomentum = hookShotSpeed * momentumSpeedMultiplier * hookShotDirection + Vector3.up * jumpSpeed;
            StopHookShot();
        }
    }

    private void StopHookShot()     //ngưng bắn móc , cắt dây móc , tắt hiệu ứng khi bay
    {
        state = State.Normal;
        ResetGravity();
        hookGun.gameObject.SetActive(false);
        hook.gameObject.SetActive(false);
        cameraFOV.SetCameraFOV(normalFOV);
        flyingParticleSystem.Stop();
        raycastHitTransform = null;
        hookOnTargetPosition = Vector3.zero;
    }

    private void ResetGravity()
    {
        characterVelocityY = gravityForce;
    }

    private bool CheckInputHookShot()
    {
        return Input.GetButtonDown("Fire1");
    }

    private bool CheckInputJump()
    {
        return Input.GetButtonDown("Jump");
    }

    //CharacterController ko thể sử dụng OnCollisionEnter() thông thường mà phải sử dụng hàm dưới
    //player chết
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        //player chạm vật thể làm chết player
        if (hit.gameObject.CompareTag("KillPlayer"))
        {
            DefaultPlayer();
            gameControllerNetwork.PlayerDead();
        }
    }

    //player chạm vạch đích = WIN
    private void OnTriggerEnter(Collider other)
    {
        //player chạm vạch đích = WIN
        if (other.CompareTag("EndPoint"))
        {
            /*state = State.Dying;
            characterVelocityMomentum = Vector3.zero;
            cameraFOV.SetCameraFOV(normalFOV);
            flyingParticleSystem.Stop();*/
            gameControllerNetwork.PlayerWinServerRpc(new ServerRpcParams());
        }
    }

    public void DefaultPlayer()
    {
        state = State.Dying;
        characterVelocityMomentum = Vector3.zero;
        cameraFOV.SetCameraFOV(normalFOV);
        flyingParticleSystem.Stop();
    }

    public void NormalState()       //chuyển player về trạng thái bình thường
    {
        state = State.Normal;
        hookGun.gameObject.SetActive(false);
        hook.gameObject.SetActive(false);
    }

    public void DyingState()
    {
        state = State.Dying;
    }

    public State ShowState()
    {
        return state;
    }

    public void PlayerCameraAngle(Vector3 cameraAngles)
    {
        transform.eulerAngles = new Vector3(0, cameraAngles.y, 0);
        cameraVerticalAngle = cameraAngles.x;
        playerCamera.transform.localEulerAngles = new Vector3(cameraVerticalAngle, 0, 0);
    }

    public void PauseAndResume(bool pause)
    {
        if (pause)
        {
            previousState = state;  //ghi lại trạng thái trước khi pause , để sau resume lại đúng trạng thái đó
            state = State.Dying;
        }
        else
        {
            state = previousState;
        }
    }

    private bool StopHookCondition(float distance)      //điều kiện để cắt dây móc , khi player bay tới đủ gần móc 
    {
        distance = (float)System.Math.Round(distance, 2);

        Vector3 vector = transform.position - hookHitPosition;
        vector = Vector3.Normalize(new Vector3((float)System.Math.Round(vector.x, 1), (float)System.Math.Round(vector.y, 1), (float)System.Math.Round(vector.z, 1)));

        bool vectorUp = vector.normalized == Vector3.up || vector.normalized == -Vector3.up;

        return distance <= playerRadius || (vectorUp && (distance <= playerHeight / 2));
    }
}