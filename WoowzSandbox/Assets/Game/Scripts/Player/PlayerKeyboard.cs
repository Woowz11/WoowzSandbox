using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerKeyboard : MonoBehaviour
{
    public Dictionary<KeyCode, bool> Inputs = new Dictionary<KeyCode, bool>();

    private void Awake()
    {
        for (int i = 0; i < Enum.GetNames(typeof(KeyCode)).Length; i++)
        {
            Inputs[(KeyCode)i] = false;
        }

    }
    private void OnGUI()
    {
        if (Event.current.isKey)
        {
            if (Event.current.type == EventType.KeyDown)
            {
                KeyCode k = Event.current.keyCode;

                Inputs[k] = true;
            }

            if (Event.current.type == EventType.KeyUp)
            {
                Inputs[Event.current.keyCode] = false;

            }
        }
    }
}
