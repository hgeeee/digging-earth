
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleScript : MonoBehaviour
{
    [Header("크기속도 조절")]
    [SerializeField] [Range(1f, 5f)] float scaleSpeed = 1f;
    [Header("회전속도 조절")]
    [SerializeField] [Range(1f, 100f)] float rotateSpeed = 20f;

    void Update()
    {
        //크기
        if (Input.GetKey(KeyCode.C))
            transform.localScale = new Vector3(transform.localScale.x + 1f * scaleSpeed * Time.deltaTime,
                                                transform.localScale.y + 1f * scaleSpeed * Time.deltaTime, 
                                                transform.localScale.z +1f * scaleSpeed * Time.deltaTime);

        if (Input.GetKey(KeyCode.V))
        {
            transform.localScale = new Vector3(transform.localScale.x - 1f * scaleSpeed * Time.deltaTime,
                                                transform.localScale.y - 1f * scaleSpeed * Time.deltaTime,
                                                transform.localScale.z - 1f * scaleSpeed * Time.deltaTime);
        }

        // 회전 (오른쪽 회전 Z/ 왼쪽 회전 X)
        if (Input.GetKey(KeyCode.Z))
            transform.Rotate(0, 0, Time.deltaTime * rotateSpeed, Space.Self);

        if (Input.GetKey(KeyCode.X))
            transform.Rotate(0, 0, -Time.deltaTime * rotateSpeed, Space.Self);
    }
}