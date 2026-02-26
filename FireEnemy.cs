using Godot;
using System;

public partial class FireEnemy : CharacterBody2D
{
	[Export] public float Speed = 200.0f;
	private Node2D _player;

	public override void _Ready()
	{
		_player = GetTree().GetFirstNodeInGroup("Player") as Node2D;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_player == null) return;

		//Vector2 direction = GlobalPosition.DirectionTo(_player.GlobalPosition);
		//Velocity = direction * Speed;
		//
		//MoveAndSlide();
		//UpdateSpriteDirection(direction);
		
		Vector2 targetPositon = _player.GlobalPosition;
		Vector2 currentPosition = GlobalPosition;
		
		Vector2 direction = (targetPositon - currentPosition).Normalized();
		Velocity = direction * Speed;
		MoveAndSlide();
		UpdateSpriteDirection(direction);
	}

	private void UpdateSpriteDirection(Vector2 direction)
	{
		if (direction.X != 0)
		{
			var sprite = GetNode<Sprite2D>("Sprite2D");
			sprite.FlipH = direction.X < 0;
		}
	}
}
