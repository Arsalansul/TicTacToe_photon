using System;
using UnityEngine;

public interface ITile
{
    Vector2Int Position { get; }
    int PlayerId { get; }
    void SetSprite(Sprite sprite);
    void SetImageTransparency(float alphaValue);
    void SetInteractable (bool value);
    void SetPlayerId(int playerId);
}