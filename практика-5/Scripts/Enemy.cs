using Godot;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

[GlobalClass]
public partial class Enemy : CharacterBody2D
{
[Export]
private EnemyData enemyData = new EnemyData();
[Export]
private Sprite2D sprite2D;
[Export]
private RandomNumberGenerator random = new RandomNumberGenerator();
private Vector2 direction;
private Timer timer = new Timer();
	public override void _Ready()
	{
		random.Randomize();
		AddChild(timer);
		timer.Autostart = true;
		timer.WaitTime = 10;
		timer.Timeout += onTimerTimeout;
		timer.Start();

		//sprite2D = GetNodeOrNull<Sprite2D>("Sprite2D");
	}


	public override void _PhysicsProcess(double delta)
	{
		if(direction!=Vector2.Zero)
		{
			Vector2 _v = Velocity;
			_v = enemyData.speed * direction;
			Velocity = _v;
			MoveAndSlide();
		}
	}

	public void setEnemyData (EnemyData _data) {enemyData = _data;}

	public void applyData()
	{
		if (sprite2D != null) {
			sprite2D.Texture = enemyData.sprite;
			sprite2D.Scale = new Vector2(0.2f, 0.2f);
		}
		float RandX = random.RandfRange(-1,1);
		float RandY = random.RandfRange(-1,1);
		direction = new Vector2(RandX, RandY);
		direction = direction.Normalized();

	}
	private void onTimerTimeout()
	{
		QueueFree();
	}
}
