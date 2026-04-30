using Godot;

public partial class RadarJam : Node2D
{
	[Export] public float Duration = 0.5f;
	[Export] public float MaxRadius = 500f;
	[Export]
	private Sprite2D sprite;

	public override void _Ready()
	{
		Scale = new Vector2(0.01f, 0.01f);
		sprite.Modulate = new Color(1, 1, 1, 0.8f);

	}

	public void Play()
	{
		GD.Print(Duration);
		var tween = CreateTween();
		tween.SetParallel(true);
		tween.TweenProperty(
			this,
			"scale",
			new Vector2(MaxRadius / 32f, MaxRadius / 32f),
			Duration
		).SetTrans(Tween.TransitionType.Expo)
		 .SetEase(Tween.EaseType.Out);
		tween.TweenProperty(sprite, "modulate:a", 0.6f, Duration);
		tween.TweenProperty(sprite, "modulate:a", 0f, Duration);
		tween.TweenProperty(
			sprite,
			"modulate:a",
			0f,
			Duration
		);
		tween.Finished += OnFinished;
	}

	private void OnFinished()
	{
		QueueFree();
	}
}