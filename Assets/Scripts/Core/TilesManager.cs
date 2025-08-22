using System.Collections.Generic;
using UnityEngine;

public class TilesManager : MonoBehaviour
{
    [SerializeField] private Tile tilePrefab;
    [SerializeField] private List<Sprite> tileSprites;

    private float tileSize = 300f;
    private ITile[,] tiles = new ITile[3,3];

    void Start()
    {
        GameEvents.OnTileChange += OnTileChange;
    }
    
    public void GenerateTiles()
    {
        for (int i = -1; i < 2; i++)
        {
            for (int j = -1; j < 2; j++)
            {
                var tile = Instantiate(tilePrefab, transform);
                var pos = new Vector2Int(i, j);
                tile.GetComponent<RectTransform>().anchoredPosition = (Vector2) pos * tileSize;
                tile.SetImageTransparency(0);
                tile.SetPosition(pos);
                tile.SetInteractable(true);
                tiles[i + 1, j + 1] = tile;
            }
        }
    }
    
    public ITile GetTile(int x, int y) => tiles[x, y];
    public ITile GetTile(Vector2Int position) => GetTile(position.x + 1, position.y + 1);
    public ITile GetTile(Vector2 position) => GetTile((int)position.x + 1, (int)position.y + 1);

    private void OnTileChange(ITile tile, int spriteId)
    {
        tile.SetSprite(tileSprites[spriteId]);
        tile.SetImageTransparency(1);
        tile.SetInteractable(false);
        tile.SetPlayerId(spriteId);
        
        var result = CheckWinAfterMove(tile.Position.x + 1, tile.Position.y + 1);
        if (result == -1 && !CheckDraw()) return;
        
        GameEvents.InvokeOnGameOver(result);
    }
    
    private int CheckWinAfterMove(int lastRow, int lastCol)
    {
        var player = tiles[lastRow, lastCol].PlayerId;
        
        if (CheckRow(lastRow, player))
            return player;
        if (CheckColumn(lastCol, player))
            return player;
        if (CheckDiagonals(lastRow, lastCol, player))
            return player;
        return -1;
    }
    
    private bool CheckRow(int row, int playerId)
    {
        return tiles[row, 0].PlayerId == playerId && 
               tiles[row, 1].PlayerId == playerId && 
               tiles[row, 2].PlayerId == playerId;
    }
    
    private bool CheckColumn(int col, int player)
    {
        return tiles[0, col].PlayerId == player && 
               tiles[1, col].PlayerId == player && 
               tiles[2, col].PlayerId == player;
    }
    
    private bool CheckDiagonals(int row, int col, int player)
    {
        if (row == col)
        {
            if (tiles[0, 0].PlayerId == player && 
                tiles[1, 1].PlayerId == player && 
                tiles[2, 2].PlayerId == player)
                return true;
        }
        
        if (row + col == 2)
        {
            if (tiles[0, 2].PlayerId == player && 
                tiles[1, 1].PlayerId == player && 
                tiles[2, 0].PlayerId == player)
                return true;
        }
        
        return false;
    }
    
    private bool CheckDraw()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (tiles[i, j].PlayerId == -1)
                    return false;
            }
        }
        return true;
    }

    void OnDestroy()
    {
        GameEvents.OnTileChange -= OnTileChange;
    }
}