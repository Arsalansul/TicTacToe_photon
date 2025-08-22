using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

public class UiNewRoom : MonoBehaviourPunCallbacks
{
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private InputField inputRoomName;
    [SerializeField] private Transform content;
    [SerializeField] private UiWaitOpponent waitOpponent;

    void Start()
    {
        confirmButton.onClick.AddListener(OnConfirmButtonClick);
        closeButton.onClick.AddListener(Hide);
    }
    
    public void Show()
    {
        content.gameObject.SetActive(true);
        waitOpponent.Hide();
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnConfirmButtonClick()
    {
        CreateRoom(inputRoomName.text);
        content.gameObject.SetActive(false);
    }
    
    private void CreateRoom(string roomName)
    {
        var roomOptions = new RoomOptions
        {
            IsVisible = true, 
            IsOpen = true, 
            MaxPlayers = 2
        };
        PhotonNetwork.CreateRoom(roomName, roomOptions);
    }

    public override void OnCreatedRoom()
    {
        waitOpponent.Show();
    }

    public override void OnLeftRoom()
    {
        Hide();
    }
}