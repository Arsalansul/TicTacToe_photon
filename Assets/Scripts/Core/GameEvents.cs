using System;

public static class GameEvents
{
    public static event Action<ITile> OnTileClick;
    public static event Action<ITile, int> OnTileChange;
    public static event Action<UiRoomPanel> OnRoomPanelClick;
    public static event Action<int> OnGameOver;
    public static event Action OnReturnToLobby;

    public static void InvokeOnTileClick(ITile tile)
    {
        OnTileClick?.Invoke(tile);
    }

    public static void InvokeOnTileChange(ITile tile, int id)
    {
        OnTileChange?.Invoke(tile, id);
    }
    
    public static void InvokeOnRoomPanelClick(UiRoomPanel roomPanel)
    {
        OnRoomPanelClick?.Invoke(roomPanel);
    }
    
    public static void InvokeOnGameOver(int playerId)
    {
        OnGameOver?.Invoke(playerId);
    }
    
    public static void InvokeOnReturnToLobby()
    {
        OnReturnToLobby?.Invoke();
    }
}