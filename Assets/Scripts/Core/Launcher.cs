using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class Launcher : MonoBehaviourPunCallbacks
{
    [SerializeField] private UIMainMenu mainMenu;
    
    void Start()
    {
        mainMenu.Hide();
        
        if (PhotonNetwork.IsConnected) return;
        
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.NickName = "player" + Random.Range(0, 999999);
        
        Debug.Log("connecting to server");
        PhotonNetwork.ConnectUsingSettings();
        PhotonNetwork.GameVersion = Application.version;
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to server");
        PhotonNetwork.JoinLobby();
    }
    
    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log("Disconnected from server. " + cause.ToString());
    }
    
    public override void OnJoinedLobby()
    {
        Debug.Log("Joined Lobby");
        PlayerState.instance.SetCurrentPhase(GamePhase.MainMenu);
        mainMenu.Show();
    }

    public override void OnJoinedRoom()
    {
        Debug.Log($"Joined Room. coun {PhotonNetwork.CurrentRoom.PlayerCount}");
        PlayerState.instance.SetId(PhotonNetwork.CurrentRoom.PlayerCount - 1);
        PlayerState.instance.SetPlayerTurnId(0);
        CheckIfGameCanStart();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log("Player entered room");
        CheckIfGameCanStart();
    }
    
    void CheckIfGameCanStart()
    {
        if (PhotonNetwork.PlayerList.Length == 2 && PhotonNetwork.IsMasterClient)
        {
            PlayerState.instance.SetCurrentPhase(GamePhase.Play);
            PhotonNetwork.CurrentRoom.IsOpen = false;
            PhotonNetwork.LoadLevel("Main");
        }
    }
}