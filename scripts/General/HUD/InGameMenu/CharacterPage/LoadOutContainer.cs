using Godot;
using System;

public partial class LoadOutContainer : PanelContainer
{
	[Export]
	public bool IsPrimaryLoadOut;

	private AmmoData ammoData;

	[Export]
	Label NameLabel, DescriptionLabel, SpeedLabel, DamageLabel, ScaleLabel, UsageLabel, Title;
	[Export]
	HoverablePanel ClickableArea;

	public override void _Ready()
	{
		if (PlayerEventBus.Instance != null)
		{
			if (IsPrimaryLoadOut)
			{
				PlayerEventBus.Instance.PrimaryLoadOutChanged += LoadOutChanged;
				Title.Text = "Primary Ammo Loadout";
			}
			else
			{
				PlayerEventBus.Instance.SecondaryLoadOutChanged += LoadOutChanged;
				Title.Text = "Secondary Ammo Loadout";
			}
		}

		var clickable = ClickableArea as HoverablePanel;

		if (clickable != null)
		{
			clickable.Clicked += OnClicked;
		}
	}
	private void OnClicked(HoverablePanel panel)
	{
		GD.Print("Clicked loadout panel");

		// 🔥 your logic here
		// open popup, change ammo, etc.
	}

	private void LoadOutChanged(AmmoData ammo)
	{
		if (!IsInstanceValid(this)) return;

		ammoData = ammo;

		if (ammoData == null) return;

		NameLabel.Text = ammoData.Name;
		DescriptionLabel.Text = ammoData.Description;
		ClickableArea.SetUpIcon(ammoData.Icon);
		if (ammoData is ChargedAmmoData charged)
		{
			DamageLabel.Text = $"{charged.MinDamage:0.#} - {charged.MaxDamage:0.#}";
			SpeedLabel.Text = $"{charged.MinSpeed:0.#} - {charged.MaxSpeed:0.#}";
			ScaleLabel.Text = $"{charged.MinScale:0.#} - {charged.MaxScale:0.#}";
			UsageLabel.Text = $"Charge (Max: {charged.MaxChargeTime:0.#}s)";
		}
		else if (ammoData is InstantAmmoData instant)
		{
			DamageLabel.Text = instant.Damage.ToString("0.#");
			SpeedLabel.Text = instant.Speed.ToString("0.#");
			ScaleLabel.Text = $"{instant.Scale.X:0.#}";
			UsageLabel.Text = "Instant Shot";
		}
		else
		{
			// fallback (future ammo types)
			DamageLabel.Text = "-";
			SpeedLabel.Text = "-";
			ScaleLabel.Text = "-";
			UsageLabel.Text = "Unknown";
		}
	}

	public override void _ExitTree()
	{
		if (PlayerEventBus.Instance != null)
		{
			if (IsPrimaryLoadOut)
				PlayerEventBus.Instance.PrimaryLoadOutChanged -= LoadOutChanged;
			else
				PlayerEventBus.Instance.SecondaryLoadOutChanged -= LoadOutChanged;
		}
	}
}
