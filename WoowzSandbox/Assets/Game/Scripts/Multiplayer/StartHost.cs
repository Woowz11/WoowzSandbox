using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class StartHost : NetworkBehaviour
{
    public SteamLobby SL;
    public bool Host = false;

    private void Update()
    {
        if (Host || !isLocalPlayer){return;}
        GameObject Network = GameObject.Find("Network");
        if (Network != null)
        {
            SL = Network.transform.GetComponent<SteamLobby>();
            if (SL != null)
            {
                SL.HostLobby();
                Host = true;
            }
        }
    }
}
