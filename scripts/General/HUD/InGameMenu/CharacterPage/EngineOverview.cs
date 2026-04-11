using Godot;
using System;

public partial class EngineOverview : VBoxContainer
{

	[Export]
	public EngineData EngineData;
	Label EngineName, SpeedValue, FrictionValue, BoostMultiplierValue, RotationValue, AccelerationValue, DepletionRateValue, RechargeValue, RechargeRateValue;
	TextureRect Icon;
	public override void _Ready()
	{
		string CorePath = "EngineDetails/MarginContainer/EngineStats/";
		EngineName = GetNode<Label>("EngineName");
		Icon = GetNode<TextureRect>("EngineTexture/TextureRect");
		SpeedValue = GetNode<Label>($"{CorePath}/Speed/PropValue");
		FrictionValue = GetNode<Label>($"{CorePath}/Friction/PropValue");
		RotationValue = GetNode<Label>($"{CorePath}/Rotation/PropValue");
		AccelerationValue = GetNode<Label>($"{CorePath}/Acceleration/PropValue");
		DepletionRateValue = GetNode<Label>($"{CorePath}/DepletionRate/PropValue");
		BoostMultiplierValue = GetNode<Label>($"{CorePath}/BoostMultiplier/PropValue");
		RechargeValue = GetNode<Label>($"{CorePath}/RechargeDelay/PropValue");
		RechargeRateValue = GetNode<Label>($"{CorePath}/RechargeRate/PropValue");
		PlayerEventBus.Instance.EngineChanged += OnEngineChanged;

	}


	public void OnEngineChanged(EngineData EngineData)
	{
		this.EngineData = EngineData;

		// 🧾 Basic info
		EngineName.Text = EngineData.Name;
		Icon.Texture = EngineData.Icon;

		// ⚙️ Stats
		SpeedValue.Text = EngineData.Speed.ToString("0.##");
		GD.Print(EngineData.Acceleration);
		AccelerationValue.Text = EngineData.Acceleration.ToString("0.##");
		FrictionValue.Text = EngineData.Friction.ToString("0.##");
		RotationValue.Text = EngineData.RotationSpeed.ToString("0.##");

		// ⚡ Boost
		BoostMultiplierValue.Text = EngineData.BoostMultiplier.ToString("0.##");
		DepletionRateValue.Text = EngineData.DepletionRate.ToString("0.##");

		// 🔋 Recharge
		RechargeValue.Text = EngineData.RechargeDelay.ToString("0.##");
		RechargeRateValue.Text = EngineData.RechargeRate.ToString("0.##");
	}
}
