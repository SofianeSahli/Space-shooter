using Godot;
using System;

public partial class LoadOutIndicator : VBoxContainer
{
	[Export] public Label CurrentAmmo;
	[Export] public Label TotalAmmo;
	[Export] public PanelContainer OverlayPanel;

	[Export] private bool IsPrimary;
	[Export] private float blinkDuration = 0.4f;

	private ShaderMaterial overlayMat;
	private AmmosRuntime runtime;

	// 🔥 Blink
	private Tween blinkTween;
	private StyleBoxFlat defaultStyle;
	private StyleBoxFlat blinkStyle;

	public override void _Ready()
	{
		if (OverlayPanel?.Material is ShaderMaterial mat)
		{
			overlayMat = (ShaderMaterial)mat.Duplicate();
			OverlayPanel.Material = overlayMat;
		}

		defaultStyle = GetThemeStylebox("panel") as StyleBoxFlat;
		if (defaultStyle != null)
			defaultStyle = (StyleBoxFlat)defaultStyle.Duplicate();

		blinkStyle = new StyleBoxFlat();
		if (PlayerEventBus.Instance != null)
		{
			if (IsPrimary)
				PlayerEventBus.Instance.PrimaryAmmoRuntimeChanged += Bind;
			else
				PlayerEventBus.Instance.SecondaryAmmoRuntimeChanged += Bind;
		}

		OverlayPanel.Visible = false;
	}


	public void Bind(AmmosRuntime ammoRuntime)
	{
		Unbind();
		runtime = ammoRuntime;
		if (runtime?.AmmoData != null)
			runtime.AmmoData.StillOnCharge += OnStillOnCharge;
	}

	private void Unbind()
	{
		if (runtime?.AmmoData != null)
			runtime.AmmoData.StillOnCharge -= OnStillOnCharge;
	}


	private void OnStillOnCharge()
	{
		StartBlink();
	}

	private void StartBlink()
	{
		blinkTween?.Kill();
		blinkTween = CreateTween();
		blinkTween.SetParallel(true);
		blinkTween.TweenProperty(
			this,
			"scale",
			Vector2.One * 1.1f,
			blinkDuration * 0.5f
		).SetTrans(Tween.TransitionType.Back)
		 .SetEase(Tween.EaseType.Out);

		blinkTween.TweenProperty(
			this,
			"scale",
			Vector2.One,
			blinkDuration * 0.5f
		);

		blinkTween.TweenMethod(
			Callable.From<float>(v =>
			{
				blinkStyle.BgColor = new Color(1f, 0f, 0f, v);
				AddThemeStyleboxOverride("panel", blinkStyle);
			}),
			0.35f,
			0f,
			blinkDuration
		);

		blinkTween.Finished += StopBlink;
	}

	private void StopBlink()
	{
		if (defaultStyle != null)
			AddThemeStyleboxOverride("panel", defaultStyle);

		Scale = Vector2.One;
	}

	public override void _Process(double delta)
	{
		if (runtime == null || runtime.AmmoData == null)
			return;

		UpdateLabels();
		UpdateReloadOverlay();
	}

	private void UpdateLabels()
	{
		if (IsInstanceValid(CurrentAmmo))
			CurrentAmmo.Text = $"{Mathf.Round(runtime.CurrentAmmo)}";

		if (IsInstanceValid(TotalAmmo))
			TotalAmmo.Text = $"{Mathf.Round(runtime.ReserveAmmo)}";
	}

	private void UpdateReloadOverlay()
	{
		if (overlayMat == null)
			return;

		if (runtime.IsReloading)
		{
			OverlayPanel.Visible = true;

			float t = 1f - (runtime.ReloadTimer / runtime.AmmoData.ReloadTime);
			t = Mathf.Clamp(t, 0f, 1f);

			overlayMat.SetShaderParameter("fill", t);
		}
		else
		{
			OverlayPanel.Visible = false;
			overlayMat.SetShaderParameter("fill", 1f);
		}
	}

	// ========================
	// 🧹 CLEANUP
	// ========================
	public override void _ExitTree()
	{
		Unbind();

		if (PlayerEventBus.Instance != null)
		{
			if (IsPrimary)
				PlayerEventBus.Instance.PrimaryAmmoRuntimeChanged -= Bind;
			else
				PlayerEventBus.Instance.SecondaryAmmoRuntimeChanged -= Bind;
		}

		blinkTween?.Kill();
	}
}