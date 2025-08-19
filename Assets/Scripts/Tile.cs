using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Tile : MonoBehaviour, ITile, IPointerClickHandler
{
    [SerializeField] private Image image;
    
    public Vector2 Position { get; }
    public event Action<ITile> OnClick;
    
    public void SetSprite(Sprite sprite)
    {
        image.sprite = sprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"clicked {transform.position}");
        image.raycastTarget = false;
        OnClick?.Invoke(this);
    }
    
    public void SetImageTransparency(float alphaValue)
    {
        Color currentColor = image.color;
        currentColor.a = alphaValue;
        image.color = currentColor;
    }
}