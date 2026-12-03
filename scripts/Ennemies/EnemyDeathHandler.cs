using Godot;
using System.Threading.Tasks;

public static class EnemyDeathHandler
{
	public static async Task HandleDeath(
		BaseEnnemy enemy,
		AnimatedSprite2D animator,
		float timeScale
	)
	{

		if (animator == null)
		{
			enemy.QueueFree();
			return;
		}

		animator.Visible = true;
		animator.Play("Death");
		var mat = PrepareMaterial(animator);
		ResetVisuals(animator);
		await DoHitStop(enemy, timeScale);
		await RunTween(enemy, animator, mat);
		Cleanup(mat);
		enemy.QueueFree();
	}

	private static ShaderMaterial PrepareMaterial(AnimatedSprite2D animator)
	{
		var mat = animator.Material as ShaderMaterial;
		if (mat == null) return null;

		mat = (ShaderMaterial)mat.Duplicate();
		animator.Material = mat;

		mat.SetShaderParameter("progress", 0f);
		mat.SetShaderParameter("enabled", 0f);

		return mat;
	}

	private static void ResetVisuals(AnimatedSprite2D animator)
	{
		animator.Scale = Vector2.One;
		animator.Modulate = Colors.White;
	}

	private static async Task DoHitStop(Node node, float timeScale)
	{
		Godot.Engine.TimeScale = timeScale;

		await node.ToSignal(
			node.GetTree().CreateTimer(0.05f, true, false, true), // ignore time scale
			SceneTreeTimer.SignalName.Timeout
		);

		Godot.Engine.TimeScale = 1f;
	}

	private static async Task RunTween(Node node, AnimatedSprite2D animator, ShaderMaterial mat)
	{
		var tween = node.CreateTween();
		tween.SetParallel(true);

		if (mat != null)
		{
			tween.TweenMethod(
				Callable.From<float>(v => mat.SetShaderParameter("enabled", v)),
				0f, 1f, 0.08f
			);

			tween.TweenMethod(
				Callable.From<float>(v => mat.SetShaderParameter("progress", v)),
				0f, 1f, 0.35f
			).SetTrans(Tween.TransitionType.Cubic)
			 .SetEase(Tween.EaseType.Out);
		}

		tween.TweenProperty(animator, "scale", Vector2.One * 1.6f, 0.35f)
			.SetTrans(Tween.TransitionType.Back)
			.SetEase(Tween.EaseType.Out);

		tween.TweenProperty(animator, "modulate:a", 0f, 0.35f)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.In);

		await node.ToSignal(tween, Tween.SignalName.Finished);
	}

	private static void Cleanup(ShaderMaterial mat)
	{
		if (mat != null)
			mat.SetShaderParameter("enabled", 0f);
	}
}