using Godot;
using System;

public partial class EnemySpawner : Node2D
{
	private ZombieBuilder zombieBuilder = new ZombieBuilder();
	private DragonBuilder dragonBuilder = new DragonBuilder();
	private Timer timer = new Timer();
	private RandomNumberGenerator random = new RandomNumberGenerator();
	[Export]
	private Godot.Collections.Array<EnemyBuilder> builders = new Godot.Collections.Array<EnemyBuilder>();
	private PackedScene enemyScene = GD.Load<PackedScene>("res://Scenes/enemy.tscn");

	public override void _Ready()
	{
		random.Randomize();
		timer.Autostart = true;
		timer.WaitTime = 2;
		timer.Timeout += onTimerTimeout;
		AddChild(timer);
		timer.Start();

		builders.Add(zombieBuilder);
		builders.Add(dragonBuilder);
	}

	private void onTimerTimeout()
	{
		SpawnRandomEnemy();
	}

	private void SpawnRandomEnemy()
	{
		GD.Print("Spawn");
		int RandomIndex = random.RandiRange(0, builders.Count-1);
		EnemyBuilder builder = builders[RandomIndex];
		builder.BuildDamage();
		builder.BuildHP();
		builder.BuildSprite();
		builder.BuildSpeed();
		EnemyData enemyData = builder.GetResult();

		Enemy enemy = (Enemy)enemyScene.Instantiate();
		enemy.setEnemyData(enemyData);
		enemy.applyData();
		AddChild(enemy);
	}
}
