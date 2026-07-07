using Godot;
using Godot.Collections;
using System.Collections.Generic;

public partial class GameManager : Node
{

	[Export] public SkillDatabase SkillDatabase;
	[Export] public ItemsDatabaseData ItemsDatabase;
	public int Score  {get; private set;} = 0;
	public int Cash  {get; private set;} = 100000000;
	public Rect2 WorldBounds = new Rect2(-5000, -5000, 10000, 10000);

	public static GameManager Instance { get; private set; }

	[Signal]
	public delegate void ScoreChangedEventHandler(int newScore);

	public override void _Ready()
	{
		Instance = this;
		SkillDatabase?.Build();
		ItemsDatabase?.Build();
	}

	public void AddScore(int amount)
	{
		Score += amount;
		EmitSignal(SignalName.ScoreChanged, Score);
	}

	public void UpdateCash(int amount)
	{
		Cash += amount;
		PlayerEventBus.Instance.EmitCashUpdated();
	}

	public void ChangeScene(string ScenePath)
	{

		if (ScenePath == ScenaPathConst.GameOver)
		{
			Score = 0;
		}
		CallDeferred(nameof(_ChangeSceneDeferred), ScenePath);

	}

	private void _ChangeSceneDeferred(string sceneKey)
	{
		GetTree().ChangeSceneToFile(sceneKey);
	}
}
