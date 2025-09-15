using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPointController : MonoBehaviour
{
    [SerializeField] private Transform player;

    [SerializeField] private Transform checkPoint0;
    public Transform startCheckPoint;
    [SerializeField] private int currentCheckPointNumber;
    [SerializeField] private Transform currentCheckPoint;

    CharacterController characterController;
    PlayerCharacterController playerCharacterController;

    public List<CheckPoint> listCheckPoint = new();

    private void Start()
    {
        startCheckPoint = checkPoint0.Find("CheckPoint").Find("SpawnPosition").transform;
        currentCheckPoint = startCheckPoint;
        currentCheckPointNumber = 0;
    }

    public void GetPlayerComponent(GameObject playerPrefab)
    {
        player = playerPrefab.transform;
        characterController = playerPrefab.GetComponent<CharacterController>();
        playerCharacterController = playerPrefab.GetComponent<PlayerCharacterController>();
    }

    public void WriteCheckPoint(Transform checkPoint, int number)
    {
        if(CheckCheckPoint(number))
        {
            currentCheckPoint = checkPoint;
            currentCheckPointNumber = number;
        }
    }

    public void AddCheckPoint(CheckPoint checkpoint)  //add checkpoint vào list để điều chỉnh sau này
    {
        listCheckPoint.Add(checkpoint);
    }

    private bool CheckCheckPoint(int number)
    {
        return number > currentCheckPointNumber;
    }

    public void RespawnPlayer()
    {
        //phải disable những component liên quan tới di chuyển của player để có thế chỉnh position của player
        DisablePlayer();
        player.position = currentCheckPoint.position;
        EnablePlayer();
        playerCharacterController.NormalState();
    }

    public void StartSpawn()
    {
        DisablePlayer();
        player.position = startCheckPoint.position;
        EnablePlayer();
    }

    private void EnablePlayer()
    {
        characterController.enabled = true;
        playerCharacterController.enabled = true;
    }

    private void DisablePlayer()
    {
        characterController.enabled = false;
        playerCharacterController.enabled = false;
    }

    public void ApplyCheckPointDifficultMode()
    {
        foreach (CheckPoint checkpoint in listCheckPoint)
        {
            checkpoint.CheckPointDifficultMode(Setting.difficultMode);
        }
    }
}
