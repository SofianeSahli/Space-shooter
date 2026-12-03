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
        var result = CastBeam(start, endRay);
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
                    Type = DamageType.Laser,
                    CritMultiplier = 1f,
                    // Continuous ticks must not be floored to 1 by armor
                    IgnoreArmor = true
                });

            }
        }

        Visible = currentLength > 1f;
    }

    // Ray that also hits damageable Areas (asteroids), but ignores other Areas
    // (pickups, event zones, shots) and the firing ship itself.
    private Godot.Collections.Dictionary CastBeam(Vector2 start, Vector2 end)
    {
        var space = GetWorld2D().DirectSpaceState;
        var exclude = new Godot.Collections.Array<Rid>();
        if (firingSource?.GetParent() is CollisionObject2D owner)
            exclude.Add(owner.GetRid());

        for (int i = 0; i < 8; i++)
        {
            var query = PhysicsRayQueryParameters2D.Create(start, end);
            query.CollideWithAreas = true;
            query.Exclude = exclude;
            var result = space.IntersectRay(query);

            if (result.Count == 0)
                return result;

            var collider = result["collider"].As<GodotObject>();
            if (collider is IDamageable || collider is not CollisionObject2D co)
                return result;
            if (collider is not Area2D)
                return result; // solid body: the beam stops here

            exclude.Add(co.GetRid());
        }

        return new Godot.Collections.Dictionary();
    }
}