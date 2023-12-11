using System;
using Mirror;
using Steamworks;
using UnityEngine;

public class SteamLobby : MonoBehaviour
{
    private NetworkManager NM;
    private const string HAK = "HostAddress";

    protected Callback<LobbyCreated_t> lobbyCreated;
    protected Callback<GameLobbyJoinRequested_t> lobbyJoin;
    protected Callback<LobbyEnter_t> lobbyEnter;
    private void Start()
    {
        NM = GetComponent<NetworkManager>();
        if (!SteamManager.Initialized) { return; }
        lobbyCreated = Callback<LobbyCreated_t>.Create(OnLobbyCreated);
        lobbyJoin = Callback<GameLobbyJoinRequested_t>.Create(OnLobbyJoin);
        lobbyEnter = Callback<LobbyEnter_t>.Create(OnLobbyEnter);
    }

    public void HostLobby()
    {
        print("Start Host Steam Lobby");
        SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, NM.maxConnections);
    }

    private void OnLobbyEnter(LobbyEnter_t e)
    {
        if(NetworkServer.active){return;}

        string HA = SteamMatchmaking.GetLobbyData(new CSteamID(e.m_ulSteamIDLobby),HAK);

        NM.networkAddress = HAK;
        NM.StartClient();
    }

    private void OnLobbyJoin(GameLobbyJoinRequested_t e)
    {
        SteamMatchmaking.JoinLobby(e.m_steamIDLobby);
    }
    private void OnLobbyCreated(LobbyCreated_t e)
    {
        if (e.m_eResult != EResult.k_EResultOK)
        {
            return;
        }

        NM.StartHost();

        SteamMatchmaking.SetLobbyData(
            new CSteamID(e.m_ulSteamIDLobby),
            HAK,
            SteamUser.GetSteamID().ToString()
        );
    }
}
