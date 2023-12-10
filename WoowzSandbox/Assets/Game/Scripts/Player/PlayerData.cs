using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    [Header("Movement")]
    public float RunSpeed = 8;
    public float WalkSpeed = 6;
    public float CrawlSpeed = 2;
    public bool Crawl = false;

    public float JumpPower = 8;

    [Header("Camera")]
    public Vector2 CameraLimit = new Vector2(-100, 100);
    public Vector2 Sensitivity = new Vector2(250, 250);

    [Header("Other")]
    public int FPSLimit = 60;
    public PlayerSteamData SteamData;

    [Header("Data")]
    public bool HasFloor;
    public Dictionary<KeyCode, bool> Keyboard = new Dictionary<KeyCode, bool>();

    private void Awake()
    {
        for (int i = 0; i < Enum.GetNames(typeof(KeyCode)).Length; i++)
        {
            Keyboard[(KeyCode)i] = false;
        }

    }
    private void OnGUI()
    {
        if (Event.current.isKey)
        {
            if (Event.current.type == EventType.KeyDown)
            {
                KeyCode k = Event.current.keyCode;

                if (Keyboard[k] == false)
                {
                    if (k == KeyCode.C)
                    {
                        Crawl = !Crawl;
                    }

                    if (k == KeyCode.Space)
                    {
                        if (Crawl)
                        {
                            Crawl = false;
                        }
                    }
                }

                Keyboard[k] = true;
            }

            if (Event.current.type == EventType.KeyUp)
            {
                Keyboard[Event.current.keyCode] = false;

            }
        }
    }
}
