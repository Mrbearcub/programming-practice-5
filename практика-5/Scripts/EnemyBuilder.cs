using Godot;
using System;

public abstract partial class EnemyBuilder : Node
{
	[Export]
	protected EnemyData _product = new EnemyData();
	public virtual void BuildHP() {}
	public virtual void BuildSpeed() {}
	public virtual void BuildDamage() {}
	public virtual void BuildSprite() {}
	public EnemyData GetResult()
	{
		return _product;
	}
}

[GlobalClass]
public partial class ZombieBuilder : EnemyBuilder
{
	private Texture2D texture2D = GD.Load<Texture2D>("res://Assets/Zombie.png");
	public override void BuildHP() {_product.hp = 50;}
	public override void BuildSpeed() {_product.speed = 10;}
    public override void BuildDamage() {_product.damage = 5;}
	public override void BuildSprite() {_product.sprite = texture2D;}
}

[GlobalClass]
public partial class DragonBuilder : EnemyBuilder
{
	private Texture2D texture2D = GD.Load<Texture2D>("res://Assets/Dragon_Battle_Sprite.png");
	public override void BuildHP() {_product.hp = 100;}
	public override void BuildSpeed() {_product.speed = 10;}
    public override void BuildDamage() {_product.damage = 10;}
	public override void BuildSprite() {_product.sprite = texture2D;}
}
