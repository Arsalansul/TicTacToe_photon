using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class GameManager : MonoBehaviourPunCallbacks
{
    [SerializeField] private TilesManager tilesManager;
    
    void Start()
    {
        tilesManager.GenerateTiles();
        GameEvents.OnTileClick += OnTileClicked;
        GameEvents.OnGameOver += OnGameOver;
    }

    private void OnTileClicked(ITile tile)
    {
        if (PlayerState.instance.IsMyTurn())
        {
            var nextPlayerId = (PlayerState.instance.Id + 1) % 2;
            PlayerState.instance.SetPlayerTurnId(nextPlayerId);

            var customProperties = new Hashtable();
            customProperties.Add("playerId", PlayerState.instance.Id);
            customProperties.Add("tileClickedId", (Vector2)tile.Position);
            customProperties.Add("playerTurn", nextPlayerId);
            PhotonNetwork.SetPlayerCustomProperties(customProperties);
        }
    }

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        var pos = changedProps["tileClickedId"];
        var id = changedProps["playerId"];
        var nextPlayerId = changedProps["playerTurn"];
        
        if (pos == null || id == null || nextPlayerId == null) return;
        
        PlayerState.instance.SetPlayerTurnId((int)nextPlayerId);
        GameEvents.InvokeOnTileChange(tilesManager.GetTile((Vector2)pos), (int)id);
    }

    private void OnGameOver(int playerId)
    {
        Debug.Log($"Game Over {playerId}");
    }

    private void OnDestroy()
    {
        GameEvents.OnTileClick -= OnTileClicked;
        GameEvents.OnGameOver -= OnGameOver;
    }
}
