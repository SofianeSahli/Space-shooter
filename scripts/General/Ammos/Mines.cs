using Godot;

public partial class Mines : Area2D
{
    public float ExplosionDelay = 2f;
    public float ExplosionRadius = 120f;
    public DamageData DamageData;
    public bool ExplodeOnContact = true;
    public PackedScene ExplosionFXScene;

    private bool exploded = false;

    public override void _Ready()
    {
        Monitoring = true;

        if (ExplodeOnContact)
            BodyEntered += OnBodyEntered;

        if (ExplosionDelay > 0f)
            StartTimer();
    }

    private async void StartTimer()
    {
        await ToSignal(
            GetTree().CreateTimer(ExplosionDelay),
            SceneTreeTimer.SignalName.Timeout
        );

        Explode();
    }

    private void OnBodyEntered(Node body)
    {
        if (exploded) return;

        if (body is Node2D)
            Explode();
    }

    private void Explode()
    {
        if (exploded) return;
        exploded = true;

        DealDamage();
        PlayExplosionFX();

        QueueFree();
    }

    private void DealDamage()
    {
        var space = GetWorld2D().DirectSpaceState;

        var shape = new CircleShape2D { Radius = ExplosionRadius };

        var query = new PhysicsShapeQueryParameters2D
        {
            Shape = shape,
            Transform = new Transform2D(0, GlobalPosition),
            CollideWithBodies = true,
            CollideWithAreas = true, // asteroids are Area2D
            Exclude = new Godot.Collections.Array<Rid> { GetRid() }
        };

        var results = space.IntersectShape(query);

        foreach (var hit in results)
        {
            var collider = hit["collider"].AsGodotObject();
            if (collider is not Node2D body) continue;

            if (collider is IDamageable dmg)
            {
                float dist = GlobalPosition.DistanceTo(body.GlobalPosition);
                float t = Mathf.Clamp(1f - (dist / ExplosionRadius), 0f, 1f);
                t *= t;
                float minFactor = 0.2f;
                float factor = Mathf.Lerp(minFactor, 1f, t);
                var finalDamage = DamageData;
                finalDamage.Amount *= factor;
                finalDamage.Amount = Mathf.Round(finalDamage.Amount);
                dmg.OnApplyDamage(finalDamage);
            }
        }
    }

    private void PlayExplosionFX()
    {
        if (ExplosionFXScene == null)
            return;

        var fx = ExplosionFXScene.Instantiate<Node2D>();

        var parent = GetTree().CurrentScene as Node2D;
        if (parent == null)
            return;

        parent.AddChild(fx);
        fx.GlobalPosition = GlobalPosition;
    }
}