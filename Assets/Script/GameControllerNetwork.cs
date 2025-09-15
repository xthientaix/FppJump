using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControllerNetwork : NetworkBehaviour
{
    public List<Transform> spawnPoint;
    [SerializeField] private GameObject playerNetworkPrefab;

    public PlayerNetwork playerNetwork;
    private NetworkObject playerNetworkObject;
    [SerializeField] private GameObject startCamera;

    [SerializeField] private CheckPointControllerNetwork checkPointControllerNetwork;
    [SerializeField] private CheckPointControllerNetwork checkPointControllerNetworkOther;
    [SerializeField] private UINetwork uiNetwork;

    [Header("Sound")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip dieSound;
    [SerializeField] AudioClip winSound;
    [SerializeField] AudioClip loseSound;

    public NetworkVariable<int> playerNum = new(0, NetworkVariableReadPermission.Everyone);
    private int playerNumbefore = 0;
    private bool shuttingdown = false;


    private void Start()
    {
        startCamera.SetActive(true);
        Time.timeScale = 1;

        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (!IsServer)
            return;

        if (!shuttingdown)
        {
            playerNum.Value = NetworkManager.Singleton.ConnectedClients.Count;
            if (playerNumbefore < 2 && playerNum.Value == 2)
            {
                playerNumbefore = playerNum.Value;
            }

            if (playerNumbefore == 2 && playerNum.Value < 2)
            {
                playerNumbefore = playerNum.Value;
                shuttingdown = true;
                Invoke(nameof(Shutdown), 0.5f);
            }
        }
    }

    private void Shutdown()
    {
        NetworkManager.Singleton.Shutdown();

        //uiNetwork.ShowtNotification("Người chơi còn lại đã thoát");
    }

    public override void OnNetworkSpawn()
    {
        shuttingdown = false;
    }

    public override void OnNetworkDespawn()
    {
        ResetAllCheckpointBothSide();
    }

    [ServerRpc(RequireOwnership = false)]
    public void UpdateClientNumberServerRpc()
    {
        playerNum.Value = NetworkManager.Singleton.ConnectedClients.Count;
    }

    public int CheckClientNumber()
    {
        return playerNum.Value;
    }

    public void OffStartCamera()
    {
        startCamera.SetActive(false);
    }

    public void OnStartCamera()
    {
        startCamera.SetActive(true);
    }

    public void GetPlayer(GameObject player)
    {
        playerNetwork = player.GetComponent<PlayerNetwork>();
        playerNetworkObject = player.GetComponent<NetworkObject>();
        if (player.name == "Player 1")
        {
            
            checkPointControllerNetwork = GameObject.Find("Zone 1/CheckPoint Controller Network").GetComponent<CheckPointControllerNetwork>();
            checkPointControllerNetworkOther = GameObject.Find("Zone 2/CheckPoint Controller Network").GetComponent<CheckPointControllerNetwork>();
        }

        if (player.name == "Player 2")
        {
            checkPointControllerNetwork = GameObject.Find("Zone 2/CheckPoint Controller Network").GetComponent<CheckPointControllerNetwork>();
            checkPointControllerNetworkOther = GameObject.Find("Zone 1/CheckPoint Controller Network").GetComponent<CheckPointControllerNetwork>();
        }

        checkPointControllerNetwork.GetPlayerComponent(player);
    }

    public void PlayGame()
    {
        if(playerNetwork != null)
        {
            playerNetwork.NormalState();
        }
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void PlayerDead()
    {
        audioSource.clip = dieSound;
        audioSource.Play();
        //Cursor.lockState = CursorLockMode.None;

        //delay 0.2s, sau đó respawn player
        Invoke(nameof(RespawnPlayer), 0.2f);

    }

    private void RespawnPlayer()
    {
        checkPointControllerNetwork.RespawnPlayer();
    }

    [ServerRpc(RequireOwnership = false)]
    public void PlayerWinServerRpc(ServerRpcParams serverRpcParams) //player báo về sever mình đã win, gửi kèm clientID của player win
    {
        ulong winClientID = serverRpcParams.Receive.SenderClientId;
        CompleteClientRpc(winClientID);
    }

    [ClientRpc]
    private void CompleteClientRpc(ulong winClientID)
    {
        //Time.timeScale = 0;
        //playerNetwork.DyingState();
        playerNetwork.DefaultPlayer();
        bool win = playerNetworkObject.OwnerClientId == winClientID;
        Debug.Log("win ID : " + winClientID + ", Owner ID : " + playerNetworkObject.OwnerClientId);
        Debug.Log(playerNetwork.ShowState());
        if (win)
        {
            audioSource.clip = winSound;
        }
        else
        {
            audioSource.clip = loseSound;
        }
        audioSource.Play();
        uiNetwork.Complete(win);
    }

    [ServerRpc(RequireOwnership = false)]
    public void CallBackMainMenuServerRpc()
    {
        BackMainMenuClientRpc();
    }

    [ClientRpc]
    public void BackMainMenuClientRpc()
    {
        NetworkManager.Singleton.Shutdown();
        SceneManager.LoadScene("Menu");
    }

    public void MainMenuBeforeHost()
    {
        LoadMenuScene();
    }

    public void LoadMenuScene()
    {
        SceneManager.LoadScene("Menu");
    }

    public void RestartGame()
    {
        checkPointControllerNetwork.RestartGame();
        checkPointControllerNetworkOther.ResetAllCheckpoint();
        uiNetwork.StartPanelClientRpc();
    }

    public void ResetAllCheckpointBothSide()
    {
        checkPointControllerNetwork.ResetAllCheckpoint();
        checkPointControllerNetworkOther.ResetAllCheckpoint();
    }

    [ServerRpc(RequireOwnership = false)]
    public void ThongBaoDisconnectServerRpc(ServerRpcParams serverRpcParams)
    {
        Debug.Log("PlayerID " + serverRpcParams.Receive.SenderClientId + " đã diconnect");

        Cursor.lockState = CursorLockMode.None;
        playerNetwork.DyingState();
    }
}