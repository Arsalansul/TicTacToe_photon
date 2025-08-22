using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Tile : MonoBehaviour, ITile, IPointerClickHandler
{
    [SerializeField] private Image image;
    
    public Vector2Int Position => position;
    private Vector2Int position;
    public int PlayerId => playerId;
    private int playerId = -1;
    
    public void SetSprite(Sprite sprite)
    {
        image.sprite = sprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        GameEvents.InvokeOnTileClick(this);
    }
    
    public void SetImageTransparency(float alphaValue)
    {
        Color currentColor = image.color;
        currentColor.a = alphaValue;
        image.color = currentColor;
    }

    public void SetInteractable(bool value)
    {
        image.raycastTarget = value;
    }

    public void SetPosition(Vector2Int position)
    {
        this.position = position;
    }

    public void SetPlayerId(int playerId)
    {
        this.playerId = playerId;
    }
}