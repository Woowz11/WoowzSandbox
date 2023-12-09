using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public PlayerData PD;
    public Transform orientation;

    float xRot,yRot;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        float mX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * PD.Sensitivity.x;
        float mY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * PD.Sensitivity.y;
        
        yRot += mX;
        xRot -= mY;
        xRot = Mathf.Clamp(xRot,PD.CameraLimit.x,PD.CameraLimit.y);

        transform.rotation = Quaternion.Euler(xRot,yRot,0);
        orientation.rotation = Quaternion.Euler(0,yRot,0);
    }
}
