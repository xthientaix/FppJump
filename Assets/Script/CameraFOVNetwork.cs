using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class CameraFOVNetwork : NetworkBehaviour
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

    public override void OnNetworkSpawn()
    {
        if(!IsOwner)
        {
            PlayerCamera.gameObject.SetActive(false);
        }
        base.OnNetworkSpawn();
    }

    // Update is called once per frame
    void Update()
    {
        if (IsOwner)
        {
            currentFOV = Mathf.Lerp(currentFOV, targetFOV, changeFOVSpeed * Time.deltaTime);
            PlayerCamera.fieldOfView = currentFOV;
        }
    }

    public void SetCameraFOV(float targetFOV)
    {
        this.targetFOV = targetFOV;
    }
}
