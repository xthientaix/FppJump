using UnityEngine;

public class PlayerTPPCamera : MonoBehaviour
{
    private float cameraVerticalAngle;
    private float cameraHorizontalAngle;
    [SerializeField] Transform player;

    private float mouseX;
    private float mouseY;

    public bool pause;

    private void Awake()
    {
        GameObject.Find("Canvas").GetComponent<UIController>().pause += Pause;
    }

    private void Start()
    {
        transform.localEulerAngles = Vector3.zero;
        pause = true;
    }

    // Update is called once per frame
    private void Update()
    {
        if (!pause)
        {
            CharacterLook();
        }
    }

    private void CharacterLook()    //hàm góc nhìn thứ 3 TPP
    {
        mouseX = Input.GetAxisRaw("Mouse X");
        mouseY = Input.GetAxisRaw("Mouse Y");

        //nhìn ngang
        if (Input.GetKey(KeyCode.LeftControl))
        {
            cameraHorizontalAngle += mouseX * 1;
        }
        else
        {
            cameraHorizontalAngle = 0;
            player.Rotate(new Vector3(0, mouseX * 1/*Setting.mouseSen*/, 0), Space.Self);
        }

        //nhìn dọc
        cameraVerticalAngle -= mouseY * 1/*Setting.mouseSen*/;
        cameraVerticalAngle = Mathf.Clamp(cameraVerticalAngle, -90f, 90f);      //giới hạn góc nhìn dọc

        transform.localEulerAngles = new Vector3(cameraVerticalAngle, cameraHorizontalAngle, 0);
    }

    public void Pause()
    {
        pause = !pause;
    }

    /*private void OnDestroy()
    {
        GameObject.Find("Canvas").GetComponent<UIController>().pause -= Pause;
    }*/
}
