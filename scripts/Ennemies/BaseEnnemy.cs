using Godot;
using System;

public abstract partial class BaseEnnemy : CharacterBody2D, IDamageable
{
    [Export]
    public AmmoData PrimaryLoadOut;
    [Export] public float Speed = 1000f;
    [Export] public float Acceleration = 400f;
    [Export] public float DetectionRange = 800f;
    [Export] public float ShootRange = 500f;
    [Export] public float ShootCooldown = 1.5f;
    [Export] public float ExperienceReward = 0f;
    protected float shootTimer = 0f;
    protected bool TargetLocked = false;
    protected CharacterBody2D player;
    protected DamageProcessor DamageProcessor = new();
    protected Marker2D Cannon;

    protected HealthIndicator HealthManager;
    protected AnimatedSprite2D Animator;
    [Export(hintString: "A float to reduce time during death animation")]
    float timeScaleDeathAnimation;
    protected bool IsDying = false;
    protected bool IsAttacking = false;
    private float JamTimer = 0;
    public bool IsJammed => JamTimer > 0f;

    [Export]
    private PackedScene PickupScene;
    public override void _Ready()
    {
        Cannon = GetNodeOrNull<Marker2D>("Cannon");
        Animator = GetNodeOrNull<AnimatedSprite2D>("Animator");
        if (Animator != null)
            Animator.AnimationFinished += OnAnimationFinished;
        HealthManager = DamageableHelper.Setup(this, OnShouldDie, OnTookDamage);
        player = PlayerEventBus.Instance?.GetPlayerObject() as CharacterBody2D;
        var radar = GetTree().GetFirstNodeInGroup("Radar") as Radar;
        radar?.RegisterTarget(this);

    }

    public override void _PhysicsProcess(double delta)
    {
        DamageProcessor.Update((float)delta);

        if (JamTimer > 0f)
            JamTimer -= (float)delta;
        if (player == null || IsDying || IsJammed) return;

        float dt = (float)delta;
        shootTimer -= dt;
        UpdateMovement(dt);
        TryShoot();
    }

    protected abstract void UpdateMovement(float dt);

    protected virtual void TryShoot()
    {

        if (IsAttacking) return;
        float distance = GlobalPosition.DistanceTo(player.GlobalPosition);

        if (distance > ShootRange) return;

        if (shootTimer <= 0f)
        {
            StartAttack();
            shootTimer = ShootCooldown;
        }
    }

    protected virtual void StartAttack()
    {
        if (IsDying) return;

        if (Animator == null)
        {
            Shoot();
            return;
        }
        Animator.Play("Attack");
        IsAttacking = true;

    }

    protected virtual void OnAnimationFinished()
    {
        if (Animator.Animation == "Attack")
        {
            Shoot();
            IsAttacking = false;
        }
        else if (Animator.Animation == "Death")
            QueueFree();

    }

    protected virtual void Shoot()
    {
        if (PrimaryLoadOut == null ||
            PrimaryLoadOut.ProjectileScene == null ||
            Cannon == null || player == null)
            return;

        var shot = PrimaryLoadOut.ProjectileScene.Instantiate<BaseShot>();
        Vector2 direction = (player.GlobalPosition - Cannon.GlobalPosition).Normalized();
        shot.GlobalPosition = Cannon.GlobalPosition;
        shot.direction = direction;
        shot.Rotation = direction.Angle() + Mathf.Pi / 2f;
        if (PrimaryLoadOut is InstantAmmoData instant)
        {
            shot.Setup(instant);
        }

        GetTree().CurrentScene.AddChild(shot);
    }


    public virtual async void OnShouldDie()
    {
        if (IsDying) return;
        IsDying = true;

        GiveExperienceToPlayer();
        DisableChildrenExceptAnimator();
        CallDeferred(nameof(DropSomething));
        await EnemyDeathHandler.HandleDeath(
            this,
            Animator,
            timeScaleDeathAnimation
        );
    }

    private void DropSomething()
    {
        var itemDatabase = GameManager.Instance?.ItemsDatabase;

        if (itemDatabase == null ||
            itemDatabase.ConsumableItems == null ||
            itemDatabase.ConsumableItems.Length == 0)
        {
            return;
        }

        if (PickupScene == null)
        {
            GD.PrintErr("PickupScene is missing!");
            return;
        }
        int randomIndex = GD.RandRange(
            0,
            itemDatabase.ConsumableItems.Length - 1
        );
        ItemData item =
            itemDatabase.ConsumableItems[randomIndex];

        if (item == null)
            return;
        PickableItem pickup =
            PickupScene.Instantiate<PickableItem>();
        pickup.GlobalPosition = GlobalPosition;
        pickup.Initialize(item);
        GetTree()
            .CurrentScene
            .AddChild(pickup);
    }
    
    private void DisableChildrenExceptAnimator()
    {
        foreach (Node child in GetChildren())
        {
            if (child == Animator) continue;

            child.ProcessMode = ProcessModeEnum.Disabled;

            // ProcessMode does not remove shapes from the physics space
            if (child is CollisionShape2D shape)
                shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
            else if (child is CollisionPolygon2D poly)
                poly.SetDeferred(CollisionPolygon2D.PropertyName.Disabled, true);

            if (child is CanvasItem canvasItem)
                canvasItem.Visible = false;
        }
    }

    protected Vector2 GetSeparationForce()
    {
        Vector2 separation = Vector2.Zero;
        var enemies = GetTree().GetNodesInGroup("Hunntersa");

        foreach (Node node in enemies)
        {
            if (node == this) continue;

            if (node is BaseEnnemy other)
            {
                float dist = GlobalPosition.DistanceTo(other.GlobalPosition);

                if (dist < 120f && dist > 0f)
                {
                    Vector2 away = (GlobalPosition - other.GlobalPosition).Normalized();
                    separation += away / dist; // stronger when closer
                }
            }
        }

        return separation * 400f; // tweak this
    }

    public void GiveExperienceToPlayer()
    {
        if (player == null)
            return;
        var ExperienceSytem = player.GetNodeOrNull<ExperienceSystem>("ExperienceSystem");
        if (ExperienceSytem == null)
            return;

        ExperienceSytem.AddExperience(ExperienceReward);
    }

    public void ApplyRadarJam(float duration)
    {
        JamTimer = Mathf.Max(JamTimer, duration); // refresh if stronger
    }

    public void OnTookDamage(float CurrentHeal, float MaxHealth)
    {
    }

    public void OnApplyDamage(DamageData Damage)
    {
        float finalDamage = DamageProcessor.ProcessDamage(Damage);

        if (finalDamage <= 0f)
            return;

        HealthManager.ApplyDamage(-finalDamage);
    }
}