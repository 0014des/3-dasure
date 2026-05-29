using Godot;

/// <summary>
/// キルゾーン：ステージ外に落下したプレイヤーを検知して死亡処理を行う
/// ステージの下に広い範囲で設置する
/// </summary>
public partial class KillZone : Area3D
{
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is Player player)
		{
			GD.Print("ステージ外に落下！");
			player.Die();
		}
	}
}
