using Godot;
using System;

public partial class LoadOutContainer : VBoxContainer
{
	[Export]
	public bool IsPrimaryLoadOut;

	private AmmoData ammoData;

	Label NameLabel, DescriptionLabel, SpeedLabel, DamageLabel, ScaleLabel, UsageLabel;
	TextureRect Icon;

	public override void _Ready()
	{
		string CorePath = "Panel/MarginContainer/LoadOutStats/";

		SpeedLabel = GetNode<Label>($"{CorePath}/Speed/PropValue");
		DamageLabel = GetNode<Label>($"{CorePath}/Damage/PropValue");
		ScaleLabel = GetNode<Label>($"{CorePath}/Scale/PropValue");
		UsageLabel = GetNode<Label>($"{CorePath}/Usage/PropValue");
		NameLabel = GetNode<Label>("Name");
		DescriptionLabel = GetNode<Label>("Description");
		Icon = GetNode<TextureRect>("Texture/TextureRect");

		if (PlayerEventBus.Instance != null)
		{
			if (IsPrimaryLoadOut)
				PlayerEventBus.Instance.PrimaryLoadOutChanged += LoadOutChanged;
			else
				PlayerEventBus.Instance.SecondaryLoadOutChanged += LoadOutChanged;
		}
	}

	private void LoadOutChanged(AmmoData ammo)
	{
		if (!IsInstanceValid(this)) return;

		ammoData = ammo;

		if (ammoData == null) return;

		// 🔹 Common fields (BaseItemData)
		NameLabel.Text = ammoData.Name;
		DescriptionLabel.Text = ammoData.Description;
		Icon.Texture = ammoData.Icon;

		// 🔥 TYPE-BASED UI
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