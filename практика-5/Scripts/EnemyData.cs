using Godot;
using System;

public partial class EnemyData : Resource
{
	[Export]
	public float hp;
	[Export]
	public float damage;
	[Export]
	public float speed;
	[Export]
	public Texture2D sprite;
}
