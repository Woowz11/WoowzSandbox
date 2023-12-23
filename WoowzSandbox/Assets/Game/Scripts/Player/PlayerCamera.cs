using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform CameraRoot;
    public Transform Camera;
    private PlayerData PD;
    private PlayerMovement PM;

    public Transform CameraPosition;

    public void LockCursor(bool lockcur = true)
    {
        Cursor.lockState = lockcur ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !lockcur;
    }

    private void Start()
    {
        PD = GetComponent<PlayerData>();
        PM = GetComponent<PlayerMovement>();
        CameraPosition = PD.Head.transform.Find("CameraPosition");

        LockCursor();
    }

    private void LateUpdate()
    {
        CameraMovement();
    }

    private void CameraMovement()
    {
        if (!PM.HasAnimator) { return; }

        float mX = Input.GetAxisRaw("Mouse X") * Time.smoothDeltaTime * PD.Sensitivity.x;
        float mY = Input.GetAxisRaw("Mouse Y") * Time.smoothDeltaTime * PD.Sensitivity.y;
        CameraRoot.position = CameraPosition.position;
        CameraRoot.rotation = PD.Player.transform.rotation;
        Camera.position = CameraRoot.position;

        PM.xRot -= mY;
        PM.xRot = Mathf.Clamp(PM.xRot, PD.CameraLimit.x, PD.CameraLimit.y);
        Camera.localRotation = Quaternion.Euler(PM.xRot, 0, 0);
        transform.GetComponent<Rigidbody>().MoveRotation(transform.GetComponent<Rigidbody>().rotation * Quaternion.Euler(0, mX, 0));
    }
}
