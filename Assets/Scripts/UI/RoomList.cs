using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
public class RoomList : MonoBehaviourPunCallbacks
{
    [SerializeField] private UiRoomPanel panelPrefab;
    [SerializeField] private Transform content;

    private List<UiRoomPanel> roomPanels = new List<UiRoomPanel>();

    private Dictionary<string, RoomInfo> cachedRoomList = new Dictionary<string, RoomInfo>();
    
    private void UpdateRoomPanels()
    {
        foreach (var panel in roomPanels)
        {
            panel.Hide();
        }

        foreach (var roomInfo in cachedRoomList)
        {
            var panel = GetFreePanel();
            panel.SetRoomText(roomInfo.Key);
            panel.Show();
        }
    }
    
    private void UpdateCachedRoomList(List<RoomInfo> roomList)
    {
        for(int i=0; i<roomList.Count; i++)
        {
            RoomInfo info = roomList[i];
            if (info.RemovedFromList)
            {
                cachedRoomList.Remove(info.Name);
            }
            else
            {
                cachedRoomList[info.Name] = info;
            }
        }

        UpdateRoomPanels();
    }
    
    public override void OnJoinedLobby()
    {
        cachedRoomList.Clear();
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        UpdateCachedRoomList(roomList);
    }

    public override void OnLeftLobby()
    {
        cachedRoomList.Clear();
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        cachedRoomList.Clear();
    }

    private UiRoomPanel GetFreePanel()
    {
        var panel = roomPanels.FirstOrDefault(p => !p.gameObject.activeSelf);
        
        if (panel == null)
        {
            panel = Instantiate(panelPrefab, content);
            roomPanels.Add(panel);
        }
        return panel;
    }
}