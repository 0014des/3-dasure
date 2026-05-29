using Godot;

/// <summary>
/// ゲーム全体の管理（オートロード）。ステージ進行を管理する。
/// </summary>
public partial class GameManager : Node
{
	public static GameManager Instance { get; private set; }
	public int CurrentStage { get; set; } = 1;
	public const int MaxStage = 5;
	public bool IsEndless { get; set; } = false;

	public override void _EnterTree()
	{
		Instance = this;
	}

	public void NextStage()
	{
		if (IsEndless)
		{
			CurrentStage++;
			string path = "res://scenes/game.tscn";
			GD.Print($"[GameManager] 次のエンドレスステージへ移動: {path} (Stage {CurrentStage})");
			GetTree().ChangeSceneToFile(path);
		}
		else if (CurrentStage < MaxStage)
		{
			CurrentStage++;
			string path = "res://scenes/game.tscn";
			GD.Print($"[GameManager] 次のステージへ移動: {path} (Stage {CurrentStage})");
			GetTree().ChangeSceneToFile(path);
		}
	}

	public void RestartGame()
	{
		CurrentStage = 1;
		IsEndless = false;
		string path = "res://scenes/game.tscn";
		GD.Print($"[GameManager] ゲーム再起動: {path}");
		GetTree().ChangeSceneToFile(path);
	}

	public bool IsLastStage()
	{
		return !IsEndless && CurrentStage >= MaxStage;
	}
}

