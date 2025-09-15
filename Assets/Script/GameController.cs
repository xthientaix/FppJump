using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private GameObject canvas;
    private UI ui;

    [Header("Sound")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip dieSound;
    [SerializeField] AudioClip completeSound;

    [Header("Start Setup")]
    [SerializeField] GameObject startCamera;
    [SerializeField] GameObject playerPrefab;

    [SerializeField] private PlayerCharacterController playerCharacterController;
    private CheckPointController checkPointController;

    private bool playTime;
    private float time;

    private void Awake()
    {
        //playerCharacterController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCharacterController>();
        checkPointController = GameObject.FindGameObjectWithTag("CheckPointController").GetComponent<CheckPointController>();
        ui = canvas.GetComponent<UI>();
        //startCamera = GameObject.Find("Start Camera");
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        canvas.SetActive(true);
        playTime = false;
        time = 0;

        Time.timeScale = 1;

        //checkPointController.StartSpawn();
    }

    private void Update()
    {
        if (playTime)
        {
            time += Time.deltaTime;
            ui.time.text = System.Math.Round(time, 2).ToString();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseAndResume();
        }
    }

    public void GetPlayer()
    {
        playerCharacterController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCharacterController>();
    }

    public void StartGame()
    {
        ui.StartGame();

        GameObject player = Instantiate(playerPrefab, checkPointController.startCheckPoint.position + new Vector3(0, 1.2f, 0), Quaternion.identity);
        player.name = "Player";
        startCamera.SetActive(false);
        GetPlayer();
        checkPointController.GetPlayerComponent(player);
        checkPointController.ApplyCheckPointDifficultMode();

        //mặc định đầu game player trạng thái dying (ko tương tác gì) , chuyển player sang trạng thái normal
        //playerCharacterController.NormalState();

        //lock trỏ chuột , để điều khiển player
        Cursor.lockState = CursorLockMode.Locked;

        playTime = true;
    }

    public void PlayerDead()
    {
        playTime = false;

        //play âm thanh khi chết
        audioSource.clip = dieSound;
        audioSource.Play();

        //ko lock trỏ chuột nữa , để chỉnh UI
        Cursor.lockState = CursorLockMode.None;

        //hiện panel UI khi player chết
        ui.OnDeadPanel();
    }

    public void ReSpawnPlayer()
    {
        //tắt panel UI khi hồi sinh
        ui.OffDeadPanel();

        //lock trỏ chuột , để điều khiển player
        Cursor.lockState = CursorLockMode.Locked;

        //hồi sinh lại player về vị trí checkpoint
        checkPointController.RespawnPlayer();

        playTime = true;
    }

    public async void PauseAndResume()
    {
        if (!ui.CheckPanel())
        {
            if (Time.timeScale != 0)
            {
                //true = pause
                await ui.PauseAndResumePanel(true);

                Time.timeScale = 0;
                Cursor.lockState = CursorLockMode.None;
                playerCharacterController.PauseAndResume(true);
            }
            else
            {
                //flase = ko pause
                await ui.PauseAndResumePanel(false);

                Time.timeScale = 1;
                Cursor.lockState = CursorLockMode.Locked;
                playerCharacterController.PauseAndResume(false);
            }
        }
    }

    public void PlayTime()
    {
        Time.timeScale = 1;
    }

    public void StopTime()
    {
        Time.timeScale = 0;
    }

    public void Complete()
    {
        playTime = false;

        //hiện panel UI mission complete
        ui.OnCompletePanel();

        //ko lock trỏ chuột nữa , để chỉnh UI
        Cursor.lockState = CursorLockMode.None;

        //play âm thanh khi hoàn thành
        audioSource.clip = completeSound;
        audioSource.Play();

        //cập nhật kết quả
        time = (float)System.Math.Round(time, 2);
        ui.yourTime.text = "Your time : " + time.ToString() + "s";
        if (PlayerPrefs.GetFloat("lowesttime") == 0)
        {
            PlayerPrefs.SetFloat("lowesttime", time);
        }
        else
        {
            if (time < PlayerPrefs.GetFloat("lowesttime"))
            {
                PlayerPrefs.SetFloat("lowesttime", time);
            }
        }
        ui.lowestTime.text = "Lowest time : " + PlayerPrefs.GetFloat("lowesttime").ToString() + "s";
    }

    public void Restart()
    {
        SceneManager.LoadScene("SinglePlayer");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
