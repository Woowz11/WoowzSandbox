using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform CameraRoot;
    public Transform Camera;
    private PlayerData PD;
    private PlayerMovement PM;

    public void LockCursor(bool lockcur = true)
    {
        Cursor.lockState = lockcur ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !lockcur;
    }

    private void Start()
    {
        PD = GetComponent<PlayerData>();
        PM = GetComponent<PlayerMovement>();

        LockCursor();
    }

    private void LateUpdate()
    {
        CameraMovement();
    }

    private void CameraMovement()
    {
        if (!PM.HasAnimator) { return; }

        float mX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * PD.Sensitivity.x;
        float mY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * PD.Sensitivity.y;
        Camera.position = CameraRoot.position;

        PM.xRot -= mY;
        PM.xRot = Mathf.Clamp(PM.xRot, PD.CameraLimit.x,PD.CameraLimit.y);
        Camera.localRotation = Quaternion.Euler(PM.xRot,0,0);
        transform.Rotate(Vector3.up, mX); 
    }
}
