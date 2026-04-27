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
    [Export] public float ExperienceReward = 150f;
    protected float shootTimer = 0f;
    protected bool TargetLocked = false;

    protected CharacterBody2D player;

    protected Marker2D Cannon;

    protected HealthIndicator HealthManager;
    protected AnimatedSprite2D Animator;

    protected bool IsDying = false;
    protected bool IsAttacking = false;

    public override void _Ready()
    {
        Cannon = GetNodeOrNull<Marker2D>("Cannon");
        Animator = GetNodeOrNull<AnimatedSprite2D>("Animator");
        Animator.AnimationFinished += OnAnimationFinished;
        HealthManager = DamageableHelper.Setup(this, OnShouldDie, OnTookDamage);

        var players = GetTree().GetNodesInGroup("PlayerObject");
        if (players.Count > 0)
            player = players[0] as CharacterBody2D;


    }

    public override void _PhysicsProcess(double delta)
    {
        if (player == null || IsDying) return;

        float dt = (float)delta;
        shootTimer -= dt;
        UpdateMovement(dt);
        TryShoot();
    }

    // 🔹 ABSTRACT → each enemy moves differently
    protected abstract void UpdateMovement(float dt);

    // 🔹 Shooting logic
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

    // 🔥 Start attack animation
    protected virtual void StartAttack()
    {
        if (IsDying) return;

        if (Animator == null)
        {
            Shoot(); // fallback
            return;
        }
        Animator.Play("Attack");
        IsAttacking = true;

    }

    // 🔥 Called when attack animation ends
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
    // 💀 Death logic
    public virtual void OnShouldDie()
    {
        if (IsDying) return;
        IsDying = true;
        GiveExperienceToPlayer();
        foreach (Node child in GetChildren())
        {
            if (child != Animator)
            {
                child.ProcessMode = ProcessModeEnum.Disabled;

                if (child is CanvasItem canvasItem)
                    canvasItem.Visible = false;
            }
        }

        if (Animator != null)
        {
            Animator.Visible = true;
            Animator.Play("Death");

        }
        else
        {
            QueueFree();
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
    public abstract void OnTookDamage(float current, float max);

    public void GiveExperienceToPlayer()
    {
        if (player == null)
            return;
        var ExperienceSytem = player.GetNodeOrNull<ExperienceSystem>("ExperienceSystem");
        if (ExperienceSytem == null)
            return;

        ExperienceSytem.AddExperience(ExperienceReward);
    }

    public void OnApplyDamage(float Damage)
    {
        HealthManager.ApplyDamage(-Damage);
    }
}