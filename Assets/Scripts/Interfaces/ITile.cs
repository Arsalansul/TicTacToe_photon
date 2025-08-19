using System;
using UnityEngine;

public interface ITile
{
    Vector2 Position { get; }
    event Action<ITile> OnClick;
    void SetSprite(Sprite sprite);
    void SetImageTransparency(float alphaValue);
}