using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

public class UIMainMenu : MonoBehaviour
{
    [SerializeField] private Button createRoomButton;
    [SerializeField] private Button joinRoomButton;
    [SerializeField] private UiNewRoom newRoom;
    
    private UiRoomPanel selectedRoomPanel;
    
    void Start()
    {
        createRoomButton.onClick.AddListener(() => newRoom.Show());
        joinRoomButton.onClick.AddListener(JoinRoom);
        GameEvents.OnRoomPanelClick += OnRoomPanelClick;
    }

    void OnDestroy()
    {
        GameEvents.OnRoomPanelClick -= OnRoomPanelClick;
    }
    
    public void Show()
    {
        newRoom.Hide();
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void JoinRoom()
    {
        if (selectedRoomPanel == null) return;
        
        PhotonNetwork.JoinRoom(selectedRoomPanel.RoomName);
    }

    private void OnRoomPanelClick(UiRoomPanel roomPanel)
    {
        selectedRoomPanel = roomPanel;
    }
}