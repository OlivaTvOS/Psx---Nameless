using Godot;
using System;

// Muda para Node, já que ele será um filho do CharacterBody3D
public partial class NewDay : Node
{
	[Export]
	public CharacterBody3D Player;

	[Export]
	public StaticBody3D Object;

	[Export]
	public float DistanciaMinima = 3.0f;

	private Node3D _pai;

	public override void _Ready()
	{
		// Pega a referência do CharacterBody3D (o nó pai)
		_pai = GetParent<Node3D>();
	}

	public override void _Process(double delta)
	{
		// Corrigido: sai da função se o objeto NÃO estiver atribuído
		if (Object == null || _pai == null)
		{
			return;
		}

		// Usa a GlobalPosition do pai (o personagem)
		float distancia = _pai.GlobalPosition.DistanceTo(Object.GlobalPosition);

		if (distancia <= DistanciaMinima && Input.IsKeyPressed(Key.E))
		{
			GetTree().ReloadCurrentScene();
		}
	}
}
