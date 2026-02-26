using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[ExportGroup("Movement Physics")]
	[Export] public float MaxSpeed = 300.0f;
	[Export] public float Acceleration = 1500.0f;
	[Export] public float Friction = 1200.0f;

	public override void _PhysicsProcess(double delta)
	{
		float fDelta = (float)delta;

		Vector2 inputDirection = Input.GetVector("move_left", "move_right", "move_up", "move_down");

		if (inputDirection != Vector2.Zero)
		{
			Velocity = Velocity.MoveToward(inputDirection * MaxSpeed, Acceleration * fDelta);
		}
		else
		{
			Velocity = Velocity.MoveToward(Vector2.Zero, Friction * fDelta);
		}

		MoveAndSlide();

		UpdateSpriteDirection(inputDirection);
	}

	private void UpdateSpriteDirection(Vector2 direction)
	{
		if (direction.X != 0)
		{
			var sprite = GetNode<Sprite2D>("Sprite2D");
			sprite.FlipH = direction.X > 0;
		}
	}
}
