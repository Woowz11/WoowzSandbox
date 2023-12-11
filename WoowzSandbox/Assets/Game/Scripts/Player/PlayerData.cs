using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    private PlayerKeyboard PK;
    private PlayerMovement PM;

    [Header("Movement")]
    public float SpeedWalk = 2;
    public float SpeedRun = 6;

    [Header("Animations")]
    public float AnimationBlend = 8.9f;

    [Header("Camera")]
    public Vector2 CameraLimit = new Vector2(-100, 90);
    public Vector2 Sensitivity = new Vector2(250, 250);

    [Header("Data")]
    public bool Running = false;

    private void Start()
    {
        PK = GetComponent<PlayerKeyboard>();
        PM = GetComponent<PlayerMovement>();
    }
}
