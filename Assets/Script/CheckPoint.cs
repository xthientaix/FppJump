using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] CheckPointController checkPointController;

    [SerializeField] private Transform spawnTransform;
    [SerializeField] private int number;

    [SerializeField] ParticleSystem checkPointEffect;
    [SerializeField] private Light checkPointLight;
    [SerializeField] private GameObject Torch;
    [SerializeField] private GameObject redCube;
    [SerializeField] private GameObject greenCube;

    public string difficultMode;
    

    private void Awake()
    {
        checkPointController = transform.GetComponentInParent<CheckPointController>();
    }

    private void Start()
    {
        checkPointController.AddCheckPoint(this);
        difficultMode = "Normal";

        checkPointLight.color = Color.red;
        redCube.SetActive(true);
        greenCube.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(difficultMode == "Hard")
        {
            return;
        }

        if (other.gameObject.CompareTag("Player"))
        {
            if (!greenCube.activeSelf)
            {
                checkPointLight.color = Color.green;
                redCube.SetActive(false);
                greenCube.SetActive(true);

                checkPointEffect.Play();
            }
            checkPointController.WriteCheckPoint(spawnTransform, number);
        }
    }

    public void CheckPointDifficultMode(string difficult)
    {
        difficultMode = difficult;
        if (difficultMode == "Hard")
        {
            Torch.SetActive(false);
        }

        if(difficultMode == "Normal")
        {
            Torch.SetActive(true);
        }
    }
}
