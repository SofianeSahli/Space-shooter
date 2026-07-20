using Godot;
using System;

public enum BackgroundTheme
{
    DeepSpace,
    Nebula,
    RedNebula
}

public partial class BackgroundManager : Node
{
    [Export] private Texture2D deepSpace;
    [Export] private Texture2D nebula;
   // [Export] private Texture2D redNebula;

    [Export] private Sprite2D backgroundSprite;

    public void SetTheme(BackgroundTheme theme)
    {
        switch (theme)
        {
            case BackgroundTheme.DeepSpace:
                backgroundSprite.Texture = deepSpace;
                break;

            case BackgroundTheme.Nebula:
                backgroundSprite.Texture = nebula;
                break;
/*
            case BackgroundTheme.RedNebula:
                backgroundSprite.Texture = redNebula;
                break;*/
        }
    }
}