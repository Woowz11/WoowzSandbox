using System;
using UnityEngine;
using Mirror;
using Steamworks;

public class PlayerSteamData : NetworkBehaviour
{
    [SyncVar] public int ConnectionID;
    [SyncVar] public int PlayerID;
    [SyncVar] public ulong SteamID;
    [SyncVar(hook = nameof(PlayerNameUpdate))] public string PlayerName;

   

    public void PlayerNameUpdate(string oldval, string newval)
    {

    }
}
