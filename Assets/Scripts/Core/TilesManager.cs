using System.Collections.Generic;
using UnityEngine;

public class TilesManager : MonoBehaviour
{
    [SerializeField] private Tile tilePrefab;
    [SerializeField] private List<Sprite> tileSprites;

    private Vector2[] tilesPositions = new Vector2[9]
    {
        new Vector2(0,0),
        new Vector2(0,1),
        new Vector2(0,-1),
        new Vector2(1,0),
        new Vector2(1,1),
        new Vector2(1,-1),
        new Vector2(-1,0),
        new Vector2(-1,1),
        new Vector2(-1,-1),
    };

    private float tileSize = 300f;
    private List<ITile> tiles = new List<ITile>();
    
    public void GenerateTiles()
    {
        for (int i = 0; i < 9; i++)
        {
            var tile = Instantiate(tilePrefab, transform);
            tile.GetComponent<RectTransform>().anchoredPosition = tilesPositions[i] * tileSize;
            tile.SetImageTransparency(0);
            tile.OnClick += OnTileClicked;
            tiles.Add(tile);
        }
    }

    private void OnTileClicked(ITile tile)
    {
        tile.SetSprite(tileSprites[0]);
        tile.SetImageTransparency(1);
    }

    void OnDestroy()
    {
        foreach (var tile in tiles)
        {
            tile.OnClick -= OnTileClicked;
        }
    }
}