using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public float SensX,SensY;
    public Transform orientation;

    float xRot,yRot;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        float mX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * SensX;
        float mY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * SensY;
        
        yRot += mX;
        xRot -= mY;
        xRot = Mathf.Clamp(xRot,-90f,90f);

        transform.rotation = Quaternion.Euler(xRot,yRot,0);
        orientation.rotation = Quaternion.Euler(0,yRot,0);
    }
}
