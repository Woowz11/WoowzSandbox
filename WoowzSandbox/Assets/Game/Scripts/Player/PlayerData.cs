using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public PlayerKeyboard PK;
    public PlayerMovement PM;

    [Header("Movement")]
    public float SpeedWalk = 2;
    public float SpeedRun = 6;

    [Header("Animations")]
    public float AnimationBlend = 8.9f;

    [Header("Camera")]
    public Vector2 CameraLimit = new Vector2(-100, 70);
    public Vector2 Sensitivity = new Vector2(300, 300);

    [Header("Body")]
    public GameObject Player;
    public GameObject Ragdoll;
    public Transform Head;
    public Transform Chest;

    [Header("Data")]
    public bool Running = false;
    public bool Moving = false;

    private void Start()
    {
        PK = GetComponent<PlayerKeyboard>();
        PM = GetComponent<PlayerMovement>();

        Player = transform.gameObject;
        Ragdoll = transform.Find("Skeleton").gameObject;
        Chest = Ragdoll.transform.Find("Hips").Find("Spine").Find("Chest");
        Head = Chest.Find("UpperChest").Find("Neck").Find("Head");
    }
}
