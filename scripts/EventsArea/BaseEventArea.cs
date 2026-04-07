using System;
using Godot;

public abstract partial class BaseEventArea : Area2D
{
    public Color Color { get; protected set; }
    public String ZoneName { get; protected set; }
    public virtual void OnBodyEntered(Node2D body)
    {
        if (body is PlayerObject player)
        {
            player.ChangeCurrentZone(ZoneName);
        }

    }
    public virtual void OnBodyExited(Node2D body)
    {


    }
}