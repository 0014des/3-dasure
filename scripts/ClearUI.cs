using Godot;

/// <summary>
/// クリア時のUI：次のステージ or 最初からプレイ
/// </summary>
public partial class ClearUI : Control
{
	public override void _Ready()
	{
		Visible = false;
		var retryButton = GetNode<Button>("CenterContainer/VBoxContainer/RetryButton");
		retryButton.Pressed += OnRetryPressed;
	}

	private void OnRetryPressed()
	{
		Visible = false;
		Input.MouseMode = Input.MouseModeEnum.Captured;

		if (GameManager.Instance != null)
		{
			if (GameManager.Instance.IsLastStage())
			{
				GameManager.Instance.RestartGame();
			}
			else
			{
				GameManager.Instance.NextStage();
			}
		}
		else
		{
			GetTree().ReloadCurrentScene();
		}
	}
}
