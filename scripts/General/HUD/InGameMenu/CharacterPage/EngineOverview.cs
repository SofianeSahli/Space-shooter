using Godot;
using System;

public partial class EngineOverview : VBoxContainer
{
	[Export]
	public EngineData EngineData;

	Label EngineName, EngineDescription,
		SpeedValue, FrictionValue,
		BoostMultiplierValue, RotationValue, AccelerationValue,
		DepletionRateValue, RechargeValue, RechargeRateValue;

	TextureRect Icon;

	public override void _Ready()
	{
		string CorePath = "EngineDetails/MarginContainer/EngineStats/";

		EngineName = GetNode<Label>("EngineName");
		EngineDescription = GetNode<Label>("EngineDescription");
		Icon = GetNode<TextureRect>("EngineTexture/TextureRect");
		SpeedValue = GetNode<Label>($"{CorePath}/Speed/PropValue");
		FrictionValue = GetNode<Label>($"{CorePath}/Friction/PropValue");
		RotationValue = GetNode<Label>($"{CorePath}/Rotation/PropValue");
		AccelerationValue = GetNode<Label>($"{CorePath}/Acceleration/PropValue");
		DepletionRateValue = GetNode<Label>($"{CorePath}/DepletionRate/PropValue");
		BoostMultiplierValue = GetNode<Label>($"{CorePath}/BoostMultiplier/PropValue");
		RechargeValue = GetNode<Label>($"{CorePath}/RechargeDelay/PropValue");
		RechargeRateValue = GetNode<Label>($"{CorePath}/RechargeRate/PropValue");

		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.EngineChanged += OnEngineChanged;
		}
	}

	public void OnEngineChanged(EngineData engineData)
	{
		// 🔥 safety (prevents crash if node is freed mid-signal)
		if (!IsInstanceValid(this)) return;
		if (!IsInstanceValid(EngineName)) return;

		this.EngineData = engineData;

		EngineDescription.Text = engineData.Description;
		EngineName.Text = engineData.Name;
		Icon.Texture = engineData.Icon;

		SpeedValue.Text = engineData.Speed.ToString("0.##");
		AccelerationValue.Text = engineData.Acceleration.ToString("0.##");
		FrictionValue.Text = engineData.Friction.ToString("0.##");
		RotationValue.Text = engineData.RotationSpeed.ToString("0.##");
		BoostMultiplierValue.Text = engineData.BoostMultiplier.ToString("0.##");
		DepletionRateValue.Text = engineData.DepletionRate.ToString("0.##");
		RechargeValue.Text = engineData.RechargeDelay.ToString("0.##");
		RechargeRateValue.Text = engineData.RechargeRate.ToString("0.##");
	}

	public override void _ExitTree()
	{
		// 🔥 CRITICAL FIX
		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.EngineChanged -= OnEngineChanged;
		}
	}
}