using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPointNetwork : MonoBehaviour
{
    [SerializeField] CheckPointControllerNetwork checkPointControllerNetwork;

    [SerializeField] private Transform spawnTransform;
    [SerializeField] private int number;

    [SerializeField] ParticleSystem checkPointEffect;
    [SerializeField] private Light checkPointLight;
    [SerializeField] private GameObject redCube;
    [SerializeField] private GameObject greenCube;

    [SerializeField] private MovingPlatform movingPlatform;

    private void Awake()
    {
        checkPointControllerNetwork = transform.GetComponentInParent<CheckPointControllerNetwork>();
    }

    private void Start()
    {
        checkPointControllerNetwork.AddCheckPointNetwork(this);
        ResetCheckPoint();
    }

    private void OnTriggerEnter(Collider other)     //khi player chạm checkpoint
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if(!greenCube.activeSelf)
            {
                checkPointLight.color = Color.green;
                redCube.SetActive(false);
                greenCube.SetActive(true);

                checkPointEffect.Play();
            }
            checkPointControllerNetwork.WriteCheckPoint(spawnTransform, number);
        }
    }

    public void ResetCheckPoint()   //reset cấu hình ban đầu của checkpoint
    {
        checkPointLight.color = Color.red;
        redCube.SetActive(true);
        greenCube.SetActive(false);

        movingPlatform.ResetMovingPlatformPosition();
    }
}
