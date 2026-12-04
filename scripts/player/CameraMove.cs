using Godot;
using System;

public partial class CameraMove : Node3D
{
	[Export]
	float Sensivity = 0.003f;

	[Export]
	public CharacterBody3D Player {get; set;}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Esconde o mouse na tela e centraliza-o
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Input(InputEvent @event)
	{
		// Permite deixar o mouse visível ao pressionar ESC
		if (@event.IsActionPressed("ui_cancel"))
		{
			if (Input.MouseMode == Input.MouseModeEnum.Captured)
			{
				Input.MouseMode = Input.MouseModeEnum.Visible;
			}
			else
			{
				Input.MouseMode = Input.MouseModeEnum.Captured;
			}
		}

		// Faz a movimentação do mouse com base no eixo
		if (@event is InputEventMouseMotion mouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {

            Player?.RotateY(-mouseMotion.Relative.X * Sensivity);

			RotateX(-mouseMotion.Relative.Y * Sensivity);

			Vector3 rotacaoAtual = Rotation;
			rotacaoAtual.X = Mathf.Clamp(rotacaoAtual.X, Mathf.DegToRad(-89), Mathf.DegToRad(89));
			Rotation = rotacaoAtual;

		}

	}
}
