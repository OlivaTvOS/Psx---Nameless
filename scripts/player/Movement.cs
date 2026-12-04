 	using Godot;
using System;
using System.Numerics;
public partial class Movement : CharacterBody3D
{
	[Export]
	public float Speed = 5.0f;

	private readonly string[] _acoes = {"strafe_left", "strafe_right", "strafe_back", "strafe_forward"};

	public float Gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

	public override void _PhysicsProcess(double delta)
	{
		Godot.Vector3 direction = Godot.Vector3.Zero;

		Godot.Vector3 velocity = Velocity;

		if (!IsOnFloor())
		{
			velocity.Y -= Gravity * (float)delta;
		}

		foreach(string acao in _acoes)
		{
			if (Input.IsActionPressed(acao))
			{
				switch (acao)
				{
					case "strafe_left":	
						direction.X -= 1;			
						break;
					case "strafe_right":
					 	direction.X += 1;
						break;
					case "strafe_back":
						direction.Z += 1;
						break;
					case "strafe_forward":
						direction.Z -= 1;
						break;
				}
			}
		}

		if (direction != Godot.Vector3.Zero)
		{
			direction = Transform.Basis * direction;			
			direction = direction.Normalized();
		}

		velocity.X = direction.X * Speed;
		velocity.Z = direction.Z * Speed;

		Velocity = velocity;

		MoveAndSlide();
	}
}
