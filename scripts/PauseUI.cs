using Godot;

public partial class PauseUI : Control
{
	public override void _Ready()
	{
		Visible = false;
		ProcessMode = ProcessModeEnum.Always;

		GetNode<Button>("CenterContainer/VBoxContainer/ResumeButton").Pressed += OnResumePressed;
		GetNode<Button>("CenterContainer/VBoxContainer/SkipButton").Pressed += OnSkipPressed;
		GetNode<Button>("CenterContainer/VBoxContainer/TitleButton").Pressed += OnTitlePressed;

		// ステージ選択UIを動的生成
		CreateStageSelectionUI();
	}

	private void CreateStageSelectionUI()
	{
		var vbox = GetNodeOrNull<VBoxContainer>("CenterContainer/VBoxContainer");
		if (vbox == null) return;

		// スペーサー（余白）
		var spacer = new Control();
		spacer.CustomMinimumSize = new Vector2(0, 10);
		vbox.AddChild(spacer);

		// 「ステージ選択」ラベル
		var selectLabel = new Label();
		selectLabel.Text = "ステージ選択";
		selectLabel.HorizontalAlignment = HorizontalAlignment.Center;
		selectLabel.AddThemeConstantOverride("outline_size", 4);
		vbox.AddChild(selectLabel);

		// グリッドコンテナ
		var grid = new GridContainer();
		grid.Columns = 3;
		grid.AddThemeConstantOverride("h_separation", 10);
		grid.AddThemeConstantOverride("v_separation", 10);
		vbox.AddChild(grid);

		// ステージ1〜5ボタン
		for (int i = 1; i <= 5; i++)
		{
			int stageNum = i;
			var btn = new Button();
			btn.Text = $"ステージ {stageNum}";
			btn.CustomMinimumSize = new Vector2(90, 40);
			btn.Pressed += () => JumpToStage(stageNum, false);
			grid.AddChild(btn);
		}

		// エンドレスボタン
		var endlessBtn = new Button();
		endlessBtn.Text = "エンドレス";
		endlessBtn.CustomMinimumSize = new Vector2(90, 40);
		endlessBtn.Pressed += () => JumpToStage(1, true); // エンドレスはStage1から
		grid.AddChild(endlessBtn);
	}

	private void JumpToStage(int stageNum, bool endless)
	{
		TogglePause(); // ポーズ解除
		if (GameManager.Instance != null)
		{
			GameManager.Instance.CurrentStage = stageNum;
			GameManager.Instance.IsEndless = endless;
			GD.Print($"[PauseUI] ステージ選択ジャンプ: Stage {stageNum}, Endless: {endless}");
		}
		GetTree().ChangeSceneToFile("res://scenes/game.tscn");
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("ui_cancel"))
		{
			TogglePause();
		}
	}

	public void TogglePause()
	{
		bool newPaused = !GetTree().Paused;
		GetTree().Paused = newPaused;
		Visible = newPaused;

		if (newPaused)
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
		else
		{
			Input.MouseMode = Input.MouseModeEnum.Captured;
		}
	}

	// ボタン: 再開
	private void OnResumePressed()
	{
		TogglePause();
	}

	// ボタン: ステージスキップ
	private void OnSkipPressed()
	{
		TogglePause(); // ポーズ解除
		if (GameManager.Instance != null)
		{
			GameManager.Instance.NextStage();
		}
	}

	// ボタン: タイトルへ
	private void OnTitlePressed()
	{
		TogglePause();
		GetTree().ChangeSceneToFile("res://scenes/title.tscn");
	}
}

