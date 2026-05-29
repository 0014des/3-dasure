using Godot;

/// <summary>
/// 針トラップ：プレイヤーが触れると死亡する
/// </summary>
public partial class SpikeTrap : Area3D
{
	public override void _Ready()
	{
		// ボディが入ったときのシグナルを接続
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is Player player)
		{
			GD.Print("針トラップに触れた！");
			player.Die();
		}
	}
}
