using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("-----Moving-----")]
    [SerializeField] Transform startPoint;
    [SerializeField] Transform endPoint;
    [SerializeField] float travelTime;

    [Header("-----Check point-----")]
    [Space(15)]
    [SerializeField] Transform checkPoint;

    private Rigidbody rb;
    private Vector3 currentPos;

    private CharacterController playerCharacterController;

    private float timer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (travelTime <= 0)
        {
            travelTime = 1;
        }

        timer = 0;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        currentPos = Vector3.Lerp(startPoint.position, endPoint.position, Mathf.Cos(/*Time.time*/timer / travelTime * Mathf.PI * 2) * -0.5f + 0.5f);
    }

    private void FixedUpdate()
    {
        if (startPoint != null && endPoint != null)
        {
            rb.MovePosition(currentPos);
            checkPoint.position = currentPos;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerCharacterController = other.GetComponent<CharacterController>();
            Debug.Log("trigger enter");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerCharacterController != null)
            {
                Vector3 veloc = rb.velocity + new Vector3(0, -9.81f, 0);
                playerCharacterController.Move(veloc * Time.deltaTime);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (playerCharacterController != null)
            { playerCharacterController = null; }
        }
    }

    public void ResetMovingPlatformPosition()
    {
        timer = 0;
        currentPos = startPoint.position;
        transform.position = startPoint.position;
        checkPoint.position = startPoint.position;
    }
}
