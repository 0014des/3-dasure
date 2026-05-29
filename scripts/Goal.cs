using Godot;

/// <summary>
/// ゴール到達時：次のステージへ進む or 全クリア表示
/// </summary>
public partial class Goal : Area3D
{
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node3D body)
	{
		if (body is Player)
		{
			var clearUI = GetTree().CurrentScene.GetNodeOrNull<Control>("ClearUI");
			if (clearUI != null)
			{
				// ClearUIのラベルを更新
				var label = clearUI.GetNode<Label>("CenterContainer/VBoxContainer/ClearLabel");
				var button = clearUI.GetNode<Button>("CenterContainer/VBoxContainer/RetryButton");

				if (GameManager.Instance != null)
				{
					if (GameManager.Instance.IsEndless)
					{
						label.Text = $"🎉 ランダムエリア {GameManager.Instance.CurrentStage} クリア！ 🎉";
						button.Text = "次のランダムエリアへ";
					}
					else if (GameManager.Instance.IsLastStage())
					{
						label.Text = "🎉 全ステージクリア！ 🎉";
						button.Text = "最初からプレイ";
					}
					else
					{
						label.Text = $"ステージ {GameManager.Instance.CurrentStage} クリア！";
						button.Text = "次のステージへ";
					}
				}
				else
				{
					label.Text = "クリア！";
					button.Text = "リスタート";
				}

				clearUI.Visible = true;
				Input.MouseMode = Input.MouseModeEnum.Visible;
			}
		}
	}
}
