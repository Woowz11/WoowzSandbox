using System;
using Mirror;
using Steamworks;
using UnityEngine;

public class SteamLobby : MonoBehaviour
{
    private NetworkManager NM;

    protected Callback<LobbyCreated_t> lobbyCreated;
    protected Callback<GameLobbyJoinRequested_t> gameLobbyJoinR;
    protected Callback<LobbyEnter_t> lobbyEntered;

    private const string HostKey = "HostKey";
    private void Start()
    {
        NM = GetComponent<NetworkManager>();

        if (!SteamManager.Initialized) { return; }

        lobbyCreated = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
        gameLobbyJoinR = Callback<GameLobbyJoinRequested_t>.Create(OnLobbyJoinRequested);
        lobbyEntered = Callback<LobbyEnter_t>.Create(OnLobbyEnter);

        HostLobby();
    }

    public void HostLobby()
    {
        SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, NM.maxConnections);
    }

    private void OnLobbyCreated(LobbyCreated_t e)
    {
        NM.StartHost();
        SteamMatchmaking.SetLobbyData(new CSteamID(e.m_ulSteamIDLobby), HostKey, SteamUser.GetSteamID().ToString());

    }
    private void OnLobbyJoinRequested(GameLobbyJoinRequested_t e)
    {
        SteamMatchmaking.JoinLobby(e.m_steamIDLobby);
    }

    private void OnLobbyEnter(LobbyEnter_t e)
    {
        if (NetworkServer.active)
        {
            return;
        }

        string hostA = SteamMatchmaking.GetLobbyData(new CSteamID(e.m_ulSteamIDLobby), HostKey);
        NM.networkAddress = HostKey;
        NM.StartClient();
    }
}
