using Godot;
using System;

public partial class LaserBeam : Node2D
{
    [Export] private Line2D beamLine;
    [Export] private Node2D impact;

    [Export] public float Width = 6f;
    [Export] public float MaxLength = 600f;
    [Export] public float GrowSpeed = 2000f;
    [Export] public float ShrinkSpeed = 3000f;
    [Export] public float DamagePerSecond = 20f;

    public float AmmoConsumptionPerSecond = 10f;
    public bool IsFiring = false;

    private float currentLength = 0f;
    private Node2D firingSource;

    public override void _Ready()
    {
        beamLine.Width = Width;
        impact.Visible = false;
    }

    public void SetFiringSource(Node2D source)
    {
        firingSource = source;
        GlobalPosition = source.GlobalPosition;
    }

    public override void _Process(double deltaD)
    {
        float delta = (float)deltaD;

        if (firingSource == null || !GodotObject.IsInstanceValid(firingSource))
        {
            QueueFree();
            return;
        }

        Vector2 dir = Vector2.Up.Rotated(firingSource.GlobalRotation);
        Vector2 start = firingSource.GlobalPosition;
        GlobalPosition = start;
        Vector2 endRay = start + dir * MaxLength;
        var space = GetWorld2D().DirectSpaceState;
        var result = space.IntersectRay(
            PhysicsRayQueryParameters2D.Create(start, endRay)
        );
        float targetLength = result.Count > 0
            ? start.DistanceTo((Vector2)result["position"])
            : MaxLength;

        if (IsFiring)
        {
            currentLength = Mathf.MoveToward(currentLength, targetLength, GrowSpeed * delta);
        }
        else
        {
            currentLength = Mathf.MoveToward(currentLength, 0f, ShrinkSpeed * delta);
        }

        Vector2 end = dir * currentLength;
        beamLine.Points = new Vector2[]
        {
        Vector2.Zero,
        end
        };

        if (impact != null)
        {
            impact.GlobalPosition = start + end;
            impact.Visible = currentLength > 5f;

            impact.Visible = true;
            impact.Rotation = dir.Angle() + Mathf.Pi / 2f;
        }


        if (IsFiring && result.Count > 0)
        {
            Node collider = result["collider"].As<Node>();

            if (collider is IDamageable dmg)
            {
                dmg.OnApplyDamage(new DamageData
                {
                    Amount = DamagePerSecond * delta,
                    Source = this,
                    Type = DamageType.Laser
                });

            }
        }

        Visible = currentLength > 1f;
    }
}