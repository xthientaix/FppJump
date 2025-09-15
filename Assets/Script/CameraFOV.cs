using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFOV : MonoBehaviour
{
    private Camera PlayerCamera;
    private float targetFOV;
    private float currentFOV;
    private const float changeFOVSpeed = 7f;

    private void Awake()
    {
        PlayerCamera = GetComponent<Camera>();
        targetFOV = PlayerCamera.fieldOfView;
        currentFOV = targetFOV;
    }


    // Update is called once per frame
    void Update()
    {
        currentFOV = Mathf.Lerp(currentFOV, targetFOV, changeFOVSpeed * Time.deltaTime);
        PlayerCamera.fieldOfView = currentFOV;
    }

    public void SetCameraFOV(float targetFOV)
    {
        this.targetFOV = targetFOV;
    }
}
