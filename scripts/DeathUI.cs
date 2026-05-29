using Godot;

/// <summary>
/// 死亡時のUI
/// </summary>
public partial class DeathUI : Control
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
		GetTree().ReloadCurrentScene();
	}
}
