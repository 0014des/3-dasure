using Godot;

public partial class TitleUI : Control
{
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Visible;
		GetNode<Button>("CenterContainer/VBoxContainer/StartButton").Pressed += OnStartPressed;
		GetNode<Button>("CenterContainer/VBoxContainer/QuitButton").Pressed += OnQuitPressed;
	}

	private void OnStartPressed()
	{
		// 最初のステージへ移動
		if (GameManager.Instance != null)
		{
			GameManager.Instance.CurrentStage = 1;
			GameManager.Instance.IsEndless = false;
		}
		GetTree().ChangeSceneToFile("res://scenes/game.tscn");
	}

	private void OnQuitPressed()
	{
		GetTree().Quit();
	}
}
