using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class UINetwork : NetworkBehaviour
{
    [SerializeField] private GameControllerNetwork gameControllerNetwork;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private GameObject hostOrClientPanel;  //chứa host và client button
    [SerializeField] private GameObject notificationPanel;
    [SerializeField] private TextMeshProUGUI cooldownText;
    [SerializeField] private bool isConneted = false;

    [Header("Start UI")]
    [SerializeField] private GameObject startUI;            //chứa những phần bên dưới trong đây
    [SerializeField] private GameObject waitAnotherPlayer;  //dòng chữ
    [SerializeField] private GameObject startGamePanel;     //chứa startGameButton và waitHostStartGame
    [SerializeField] private GameObject waitHostStartGame;

    [Header("Complete UI")]
    [SerializeField] private GameObject completeUI;         //chứa những phần bên dưới trong đây, chứa restartButton
    [SerializeField] private GameObject winPanel;           //chứa dòng chữ chúc mừng chiến thắng
    [SerializeField] private GameObject losePanel;          //chứa dòng chữ bạn đã thua
    [SerializeField] private GameObject restartAndMenuButton;

    [Header("Button")]
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private Button startGameButton;
    [SerializeField] private Button restartButton;

    float cooldown = 0f;

    private void Awake()
    {
        hostButton.onClick.AddListener(() => HostButton());

        clientButton.onClick.AddListener(() => ClientButton());

        startGameButton.onClick.AddListener(() => StartGameClientRpc());

        restartButton.onClick.AddListener(() => RestartGameClientRpc());
    }

    private void Start()
    {
        crosshair.SetActive(false);
        startUI.SetActive(false);
        completeUI.SetActive(false);
        waitAnotherPlayer.SetActive(false);
        startGamePanel.SetActive(false);
        waitHostStartGame.SetActive(false);
        cooldownText.gameObject.SetActive(false);
        notificationPanel.SetActive(false);
        hostOrClientPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;     //bỏ khóa trỏ chuột để dùng UI
    }

    private void Update()
    {
        //cần coi lại
        if(cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
            if(cooldown <= 0f)
            {
                cooldown = 0;
                PlayGame();
            }
            cooldownText.text = Mathf.Round(cooldown).ToString();
        }
    }

    private void HostButton()
    {
        NetworkManager.Singleton.StartHost();
        //gameControllerNetwork.CreatPlayer();
        hostOrClientPanel.SetActive(false);
        startUI.SetActive(true);
        waitAnotherPlayer.SetActive(true);
        startGamePanel.SetActive(false);
    }

    private void ClientButton()
    {
        NetworkManager.Singleton.StartClient();
        //Invoke(nameof(ClientConnect), 1f);
        Invoke(nameof(CheckClient), 1f);
    }

    public override void OnNetworkSpawn()
    {
        isConneted = true;
        base.OnNetworkSpawn();
    }

    public override void OnNetworkDespawn()
    {
        if (gameControllerNetwork.playerNum.Value > 2)
        {
            ShowtNotification("Phòng chơi đã đủ người <br> Hãy thử lại");
        }
        else
        {
            ShowtNotification("Người chơi còn lại đã thoát");
        }
        Cursor.lockState = CursorLockMode.None;
        isConneted = false;
        base.OnNetworkDespawn();
    }

    private void CheckClient()
    {
        if (!isConneted) //chưa có host , ko thể kết nối
        {
            NetworkManager.Singleton.Shutdown();

            //sau khi tự disconnect sẽ hiện thông báo chưa tạo phòng
            ShowtNotification("Chưa tạo phòng");
            return;
        }

        if (gameControllerNetwork.playerNum.Value > 2)   //tối đa 1 phòng chỉ 2 người , người thứ 3 kết nối sẽ tự động disconnect
        {
            NetworkManager.Singleton.Shutdown();

            //sau khi tự disconnect sẽ hiện thông báo phòng đã đầy
            //ShowtNotification("Phòng chơi đã đủ người <br> Hãy thử lại");
            return;
        }

        //nếu phòng chưa đầy (ko bị tự disconnect)
        //gameControllerNetwork.CreatPlayer();
        hostOrClientPanel.SetActive(false);
        CallStartPanelServerRpc();
        //Invoke(nameof(CallStartPanelServerRpc), 0.5f);
    }

    private void ShowtNotification(string noti)
    {
        foreach (Transform t in this.transform)
        {
            t.gameObject.SetActive(false);
        }

        notificationPanel.GetComponentInChildren<TextMeshProUGUI>().text = noti;
        Notification();
    }

    private void Notification()
    {
        OnNoti();
        Invoke(nameof(OffNoti), 3f);
    }

    private void OnNoti()
    {
        hostOrClientPanel.SetActive(false);
        notificationPanel.SetActive(true);
    }
    
    private void OffNoti()
    {
        hostOrClientPanel.SetActive(true);
        notificationPanel.SetActive(false);
    }

    public void MainMenuButton()
    {
        gameControllerNetwork.BackMainMenuClientRpc();
    }

    public void MainMenuButtonBeforeHost()
    {
        gameControllerNetwork.LoadMenuScene();
    }

    [ServerRpc(RequireOwnership = false)]
    public void CallStartPanelServerRpc()
    {
        StartPanelClientRpc();
    }

    [ClientRpc]
    public void StartPanelClientRpc()
    {
        startUI.SetActive(true);
        if (IsServer)
        {
            waitAnotherPlayer.SetActive(false);

            waitHostStartGame.SetActive(false);
            startGameButton.gameObject.SetActive(true);
            startGamePanel.SetActive(true);
        }
        else
        {
            waitHostStartGame.SetActive(true);
            startGameButton.gameObject.SetActive(false);
            startGamePanel.SetActive(true);
        }
    }

    [ClientRpc]
    private void StartGameClientRpc()
    {
        //tắt giao diện lúc đầu , hiện đếm ngc 3s để play game
        startUI.SetActive(false);
        cooldownText.gameObject.SetActive(true);
        cooldown = 3.5f;
        Cursor.lockState = CursorLockMode.Locked;   //khóa trỏ chuột để chuẩn bị playgame
        //Time.timeScale = 1;

        gameControllerNetwork.ResetAllCheckpointBothSide();
    }

    [ClientRpc]
    private void RestartGameClientRpc()
    {
        completeUI.SetActive(false);
        gameControllerNetwork.RestartGame();
    }

    private void PlayGame()
    {
        cooldownText.gameObject.SetActive(false);
        crosshair.SetActive(true);
        gameControllerNetwork.PlayGame();
    }

    public void Complete(bool win)
    {
        crosshair.SetActive(false);
        completeUI.SetActive(true);
        winPanel.SetActive(win);
        losePanel.SetActive(!win);
        if(IsServer)
        {
            restartAndMenuButton.SetActive(true);
        }
        else
        {
            restartAndMenuButton.SetActive(false);
        }
        Cursor.lockState = CursorLockMode.None;
    }
}