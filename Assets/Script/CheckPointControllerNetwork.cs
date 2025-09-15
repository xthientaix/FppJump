using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPointControllerNetwork : MonoBehaviour
{
    [SerializeField] private Transform player;      //tự động lấy khi player đc spawn ra

    [SerializeField] private Transform startCheckPoint;     //vị trí spawn position trong checkpoint khởi đầu
    [SerializeField] private int currentCheckPointNumber;   //tự động gán khi game bắt đầu
    [SerializeField] private Transform currentCheckPoint;   //tự động gán khi game bắt đầu

    [SerializeField] CharacterController characterController;
    [SerializeField] PlayerNetwork playerNetwork;

    public List<CheckPointNetwork> listCheckPoint = new();  //tự động add các checkpoint vào list khi game bắt đầu

    void Start()
    {
        SetFirstCheckPoint();
    }

    private void SetFirstCheckPoint()   //gán checkpoint đầu tiên của player là checkpoint ở điểm bắt đầu
    {
        currentCheckPoint = startCheckPoint;
        currentCheckPointNumber = 0;
    }

    public void GetPlayerComponent(GameObject playerPrefab)
    {
        player = playerPrefab.transform;
        characterController = playerPrefab.GetComponent<CharacterController>();
        playerNetwork = playerPrefab.GetComponent<PlayerNetwork>();
    }

    public void WriteCheckPoint(Transform checkPoint, int number)
    {
        if (CheckCheckPoint(number))
        {
            currentCheckPoint = checkPoint;
            currentCheckPointNumber = number;
        }
    }

    private bool CheckCheckPoint(int number)
    {
        return number > currentCheckPointNumber;
    }

    public void RespawnPlayer()     //hồi sinh player ở checkpoint gần nhất
    {
        //phải disable những component liên quan tới di chuyển của player để có thế chỉnh position của player
        DisablePlayer();
        player.position = currentCheckPoint.position;
        EnablePlayer();
        playerNetwork.NormalState();
    }

    private void EnablePlayer()
    {
        characterController.enabled = true;
        playerNetwork.enabled = true;
    }

    private void DisablePlayer()
    {
        characterController.enabled = false;
        playerNetwork.enabled = false;
    }

    public void AddCheckPointNetwork(CheckPointNetwork checkpoint)  //add checkpoint vào list để điều chỉnh sau này
    {
        listCheckPoint.Add(checkpoint);
    }

    public void ResetAllCheckpoint()    //reset toàn bộ checkpoint về cấu hình ban đầu
    {
        foreach(CheckPointNetwork checkpoint in listCheckPoint)
        {
            checkpoint.ResetCheckPoint();
        }

        SetFirstCheckPoint();
    }

    private void RestartPlayer()     //hồi sinh player về điểm đầu game, bắt đầu lại game
    {
        //SetFirstCheckPoint();   //gán lại checkpoint player về điểm bắt đầu
        RespawnPlayer();        //hồi sinh player về lại điểm đó
        playerNetwork.transform.rotation = Quaternion.identity;
        playerNetwork.PlayerCameraAngle(Vector3.zero);
        playerNetwork.DyingState();
    }

    public void RestartGame()
    {
        ResetAllCheckpoint();
        RestartPlayer();
    }
}
