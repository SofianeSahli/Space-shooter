using Godot;

public partial class SkillSlot : PanelContainer
{
    private TextureRect Icon;
    [Export]
    private Texture2D defaultIcon;
    private TextureRect CooldownOverlay;
    private Label CooldownLabel;

    public CounterMeasureState Skill;

    private StyleBoxFlat defaultStyle;

    // Blink state
    private float blinkTime = 0f;
    private float blinkDuration = 0.6f;
    private bool IsUsingAbility = false;

    private CounterMeasureState previousSkill;

    public override void _Ready()
    {
        Icon = GetNode<TextureRect>("Icon");
        CooldownOverlay = GetNode<TextureRect>("CoolDownOverlay");
        CooldownLabel = GetNode<Label>("CooldownLabel");
        defaultStyle = GetThemeStylebox("panel") as StyleBoxFlat;
        CooldownOverlay.Material = (Material)CooldownOverlay.Material.Duplicate(true);
    }

    public override void _Process(double delta)
    {

        if (Skill == null)
            return;
        UpdateUI((float)delta);
    }

    public void SetSkill(CounterMeasureState State)
    {
        if (Skill == State)
            return;

        if (State == null)
        {
            Icon.Texture = defaultIcon;
            Skill.SkillsData.Ability.StillOnCooldown -= TriggerAbilityCooldown;
            Skill = null; 
            GD.Print("deativating");
            return;
        }
        if (previousSkill != null)
            previousSkill.SkillsData.Ability.StillOnCooldown -= TriggerAbilityCooldown;

        Skill = State;
        previousSkill = State;
        Icon.Texture = State.SkillsData.Icon;

        Skill.SkillsData.Ability.StillOnCooldown += TriggerAbilityCooldown;
    }

    private void UpdateUI(float delta)
    {
        float cooldown = Skill.SkillsData.Ability.Cooldown;
        float ratio = cooldown > 0f ? Skill.CooldownRemaining / cooldown : 0f;
        var mat = CooldownOverlay.Material as ShaderMaterial;
        if (mat != null)
        {
            mat.SetShaderParameter("fill", ratio);
        }

        UpdateCooldownText();
        HandleBlink(delta);
    }

    private void UpdateCooldownText()
    {
        if (Skill.IsReady)
        {
            CooldownLabel.Visible = false;
            return;
        }

        CooldownLabel.Visible = true;

        float time = Skill.CooldownRemaining;

        if (time > 1f)
            CooldownLabel.Text = Mathf.CeilToInt(time).ToString();
        else
            CooldownLabel.Text = time.ToString("0.0");
    }

    public void TriggerAbilityCooldown()
    {
        if (Skill == null || Skill.IsReady)
            return;

        IsUsingAbility = true;
        blinkTime = 0f;
    }

    private void HandleBlink(float delta)
    {
        if (!IsUsingAbility)
            return;

        blinkTime += delta;
        float pulse = Mathf.Abs(Mathf.Sin(Time.GetTicksMsec() * 0.02f));
        float scale = 1f + pulse * 0.15f;
        Scale = new Vector2(scale, scale);
        var style = new StyleBoxFlat();
        style.BgColor = new Color(1f, 0f, 0f, 0.2f * pulse);
        AddThemeStyleboxOverride("panel", style);

        if (blinkTime >= blinkDuration)
        {
            IsUsingAbility = false;

            Scale = Vector2.One;
            AddThemeStyleboxOverride("panel", defaultStyle);
        }
    }

    public override void _ExitTree()
    {
        base._ExitTree();
        if (Skill != null)
            Skill.SkillsData.Ability.StillOnCooldown -= TriggerAbilityCooldown;
    }
}