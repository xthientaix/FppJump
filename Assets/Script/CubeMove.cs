using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeMove : MonoBehaviour
{
    [SerializeField] Vector3 firstPos;
    [SerializeField] Vector3 lastPos;
    [SerializeField] float moveSpeed;
    Vector3 moveDirection;

    private void Start()
    {
        moveDirection = (lastPos - firstPos).normalized;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(moveDirection*moveSpeed*Time.deltaTime);
    }
}
