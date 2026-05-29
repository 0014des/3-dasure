using Godot;

/// <summary>
/// ステージを動的に構築する。各ステージごとに色・配置が変わる。
/// </summary>
public partial class StageBuilder : Node3D
{
	public override void _Ready()
	{
		int stage = GameManager.Instance?.CurrentStage ?? 1;
		BuildStage(stage);
	}

	private void BuildStage(int stage)
	{
		bool isEndless = GameManager.Instance?.IsEndless ?? false;

		// ステージごとのテーマカラー
		Color platColor, spikeColor, wallColor, skyTop, skyHorizon, goalColor;
		string stageName;

		if (isEndless)
		{
			int endlessSeed = stage;
			var rng = new RandomNumberGenerator();
			rng.Seed = (ulong)endlessSeed;

			platColor = new Color(rng.RandfRange(0.2f, 0.8f), rng.RandfRange(0.2f, 0.8f), rng.RandfRange(0.2f, 0.8f));
			spikeColor = new Color(1.0f, 0.1f, 0.1f);
			wallColor = new Color(0, 0, 0, 0); // 壁はなし
			skyTop = new Color(rng.RandfRange(0.0f, 0.2f), rng.RandfRange(0.0f, 0.2f), rng.RandfRange(0.0f, 0.3f));
			skyHorizon = new Color(rng.RandfRange(0.1f, 0.3f), rng.RandfRange(0.1f, 0.3f), rng.RandfRange(0.3f, 0.5f));
			goalColor = new Color(1.0f, 0.9f, 0.0f);
			stageName = $"ランダムエリア {stage}";
		}
		else
		{
			switch (stage)
			{
				case 1:
					platColor = new Color(0.1f, 0.8f, 0.2f); // 鮮やかな緑
					spikeColor = new Color(1.0f, 0.0f, 0.0f); // 真っ赤
					wallColor = new Color(0.1f, 1.0f, 0.1f, 0.3f); 
					skyTop = new Color(0.4f, 0.7f, 1.0f);
					skyHorizon = new Color(0.8f, 0.9f, 1.0f);
					goalColor = new Color(1.0f, 1.0f, 0.0f);
					stageName = "はじまりの草原";
					break;
				case 2:
					platColor = new Color(0.0f, 0.5f, 1.0f); // 鮮やかな青
					spikeColor = new Color(0.8f, 0.8f, 1.0f); // 白っぽいトゲ
					wallColor = new Color(0.5f, 0.8f, 1.0f, 0.2f); 
					skyTop = new Color(0.0f, 0.2f, 0.5f);
					skyHorizon = new Color(0.4f, 0.6f, 0.8f);
					goalColor = new Color(0.0f, 1.0f, 1.0f);
					stageName = "氷の谷";
					break;
				case 3:
					platColor = new Color(1.0f, 0.0f, 1.0f); // マゼンタ
					spikeColor = new Color(0.5f, 0.0f, 0.5f);
					wallColor = new Color(1.0f, 0.5f, 1.0f, 0.15f); 
					skyTop = new Color(0.2f, 0.0f, 0.2f);
					skyHorizon = new Color(0.5f, 0.2f, 0.5f);
					goalColor = new Color(1.0f, 0.8f, 1.0f);
					stageName = "魔法の迷宮";
					break;
				case 4:
					platColor = new Color(1.0f, 0.3f, 0.0f); // オレンジ
					spikeColor = new Color(0.3f, 0.0f, 0.0f);
					wallColor = new Color(0, 0, 0, 0); // 完全透明（見えない壁！）
					skyTop = new Color(0.2f, 0.05f, 0.0f);
					skyHorizon = new Color(0.6f, 0.2f, 0.0f);
					goalColor = new Color(1.0f, 0.5f, 0.0f);
					stageName = "灼熱の試練（見えない壁）";
					break;
				default: // case 5
					platColor = new Color(1.0f, 0.9f, 0.0f); // ゴールド
					spikeColor = new Color(0.1f, 0.1f, 0.1f);
					wallColor = new Color(1, 1, 1, 0); // 完全透明
					skyTop = new Color(0, 0, 0);
					skyHorizon = new Color(0.2f, 0.1f, 0.3f);
					goalColor = new Color(1.0f, 1.0f, 1.0f);
					stageName = "ラスト・アトラクション";
					break;
			}
		}

		// 環境を更新
		UpdateEnvironment(skyTop, skyHorizon);

		// ステージラベルを更新
		var label = GetTree().CurrentScene.GetNodeOrNull<Label>("StageLabel");
		if (label != null)
		{
			if (isEndless)
				label.Text = $"Endless - {stageName}";
			else
				label.Text = "Stage " + stage + " - " + stageName;
		}

		// プレイヤー位置をリセット
		var player = GetTree().CurrentScene.GetNodeOrNull<CharacterBody3D>("Player");
		if (player != null)
			player.Position = new Vector3(0, 2, 0);

		// コンテナ取得
		var platforms = GetNode<Node3D>("Platforms");
		var walls = GetNode<Node3D>("Walls");
		var spikeVisuals = GetNode<Node3D>("SpikeVisuals");

		// 古い動的生成オブジェクトをクリア
		foreach (Node child in platforms.GetChildren())
		{
			child.QueueFree();
		}
		foreach (Node child in walls.GetChildren())
		{
			child.QueueFree();
		}
		foreach (Node child in spikeVisuals.GetChildren())
		{
			child.QueueFree();
		}

		// ステージ構築
		if (isEndless)
		{
			BuildEndlessStage(platforms, walls, spikeVisuals, platColor, spikeColor, wallColor, goalColor, stage);
		}
		else
		{
			switch (stage)
			{
				case 1: BuildStage1(platforms, walls, spikeVisuals, platColor, spikeColor, wallColor, goalColor); break;
				case 2: BuildStage2(platforms, walls, spikeVisuals, platColor, spikeColor, wallColor, goalColor); break;
				case 3: BuildStage3(platforms, walls, spikeVisuals, platColor, spikeColor, wallColor, goalColor); break;
				case 4: BuildStage4(platforms, walls, spikeVisuals, platColor, spikeColor, wallColor, goalColor); break;
				case 5: BuildStage5(platforms, walls, spikeVisuals, platColor, spikeColor, wallColor, goalColor); break;
			}
		}
	}

	// ===== ステージ1: 草原（基本）=====
	private void BuildStage1(Node3D p, Node3D w, Node3D s, Color pc, Color sc, Color wc, Color gc)
	{
		AddPlatform(p, new Vector3(0, -0.5f, 0), new Vector3(6, 1, 6), pc);       
		AddPlatform(p, new Vector3(0, -0.25f, -4), new Vector3(4, 1, 4), pc);
		AddPlatform(p, new Vector3(2, 0f, -8), new Vector3(3, 1, 3), pc);
		AddPlatform(p, new Vector3(-2, 0.5f, -12), new Vector3(3, 1, 3), pc);
		AddPlatform(p, new Vector3(0, 1f, -17), new Vector3(6, 1, 6), gc);         

		AddSpikes(s, new Vector3(0, -4, -10), 8, sc);
		SetGoal(new Vector3(0, 2.5f, -17));
		SetSpikeTrap(new Vector3(0, -3.5f, -10), new Vector3(15, 2, 25));
		SetKillZone(new Vector3(0, -10, -10), new Vector3(50, 2, 50));
	}

	// ===== ステージ2: 氷（透明壁）=====
	private void BuildStage2(Node3D p, Node3D w, Node3D s, Color pc, Color sc, Color wc, Color gc)
	{
		AddPlatform(p, new Vector3(0, -0.5f, 0), new Vector3(5, 1, 5), pc);
		AddPlatform(p, new Vector3(-3, 0f, -5), new Vector3(3, 1, 3), pc);
		AddTransparentWall(w, new Vector3(-1, 1, -5), new Vector3(1, 3, 2), wc); 
		AddPlatform(p, new Vector3(3, 0.5f, -9), new Vector3(3, 1, 3), pc);
		AddPlatform(p, new Vector3(0, 1f, -14), new Vector3(3, 1, 3), pc);
		AddPlatform(p, new Vector3(0, 1.5f, -19), new Vector3(6, 1, 6), gc);

		AddSpikes(s, new Vector3(0, -4, -10), 10, sc);
		SetGoal(new Vector3(0, 3f, -19));
		SetSpikeTrap(new Vector3(0, -3.5f, -10), new Vector3(15, 2, 30));
		SetKillZone(new Vector3(0, -10, -10), new Vector3(50, 2, 50));
	}

	// ===== ステージ3: 魔法（複雑な配置）=====
	private void BuildStage3(Node3D p, Node3D w, Node3D s, Color pc, Color sc, Color wc, Color gc)
	{
		AddPlatform(p, new Vector3(0, -0.5f, 0), new Vector3(5, 1, 5), pc);
		AddPlatform(p, new Vector3(3, 0f, -4), new Vector3(2, 1, 2), pc);
		AddPlatform(p, new Vector3(0, 0.5f, -8), new Vector3(2, 1, 2), pc);
		AddTransparentWall(w, new Vector3(0, 2, -6), new Vector3(6, 3, 0.5f), wc); 
		AddPlatform(p, new Vector3(-3, 1f, -12), new Vector3(2, 1, 2), pc);
		AddPlatform(p, new Vector3(0, 1.5f, -16), new Vector3(2, 1, 2), pc);
		AddPlatform(p, new Vector3(0, 2f, -21), new Vector3(6, 1, 6), gc);

		AddSpikes(s, new Vector3(0, -4, -12), 12, sc);
		SetGoal(new Vector3(0, 3.5f, -21));
		SetSpikeTrap(new Vector3(0, -3.5f, -12), new Vector3(20, 2, 35));
		SetKillZone(new Vector3(0, -10, -12), new Vector3(50, 2, 60));
	}

	// ===== ステージ4: 灼熱（見えない壁！）=====
	private void BuildStage4(Node3D p, Node3D w, Node3D s, Color pc, Color sc, Color wc, Color gc)
	{
		AddPlatform(p, new Vector3(0, -0.5f, 0), new Vector3(4, 1, 4), pc);
		AddPlatform(p, new Vector3(-3, 0.5f, -5), new Vector3(2.5f, 1, 2.5f), pc);
		AddTransparentWall(w, new Vector3(-3, 2, -5), new Vector3(2.5f, 3, 0.5f), wc); 
		AddPlatform(p, new Vector3(3, 1f, -10), new Vector3(2.5f, 1, 2.5f), pc);
		AddTransparentWall(w, new Vector3(0, 2, -10), new Vector3(1.5f, 4, 2), wc); 
		AddPlatform(p, new Vector3(0, 1.5f, -15), new Vector3(2.5f, 1, 2.5f), pc);
		AddPlatform(p, new Vector3(0, 2f, -20), new Vector3(6, 1, 6), gc);

		AddSpikes(s, new Vector3(0, -4, -10), 14, sc);
		SetGoal(new Vector3(0, 3.5f, -20));
		SetSpikeTrap(new Vector3(0, -3.5f, -10), new Vector3(20, 2, 35));
		SetKillZone(new Vector3(0, -10, -10), new Vector3(50, 2, 50));
	}

	// ===== ステージ5: 最終（カラフル＆カオス）=====
	private void BuildStage5(Node3D p, Node3D w, Node3D s, Color pc, Color sc, Color wc, Color gc)
	{
		AddPlatform(p, new Vector3(0, -0.5f, 0), new Vector3(4, 1, 4), pc);
		
		AddPlatform(p, new Vector3(3, 0.5f, -4), new Vector3(2, 1, 2), new Color(1, 0, 0));
		AddPlatform(p, new Vector3(-3, 1f, -8), new Vector3(2, 1, 2), new Color(1, 0.5f, 0));
		AddPlatform(p, new Vector3(3, 1.5f, -12), new Vector3(2, 1, 2), new Color(1, 1, 0));
		AddPlatform(p, new Vector3(-3, 2f, -16), new Vector3(2, 1, 2), new Color(0, 1, 0));
		AddPlatform(p, new Vector3(3, 2.5f, -20), new Vector3(2, 1, 2), new Color(0, 0, 1));
		
		AddTransparentWall(w, new Vector3(0, 3, -12), new Vector3(8, 5, 0.5f), wc); 
		
		AddPlatform(p, new Vector3(0, 3f, -26), new Vector3(6, 1, 6), gc);

		AddSpikes(s, new Vector3(0, -4, -15), 20, sc);
		SetGoal(new Vector3(0, 4.5f, -26));
		SetSpikeTrap(new Vector3(0, -3.5f, -15), new Vector3(25, 2, 45));
		SetKillZone(new Vector3(0, -10, -15), new Vector3(60, 2, 70));
	}

	// ===== ヘルパーメソッド =====

	private void AddPlatform(Node3D parent, Vector3 pos, Vector3 size, Color color)
	{
		var body = new StaticBody3D();
		body.Position = pos;

		var col = new CollisionShape3D();
		var shape = new BoxShape3D();
		shape.Size = size;
		col.Shape = shape;
		body.AddChild(col);

		var meshInst = new MeshInstance3D();
		var mesh = new BoxMesh();
		mesh.Size = size;
		meshInst.Mesh = mesh;
		var mat = new StandardMaterial3D();
		mat.AlbedoColor = color;
		meshInst.SetSurfaceOverrideMaterial(0, mat);
		body.AddChild(meshInst);

		parent.AddChild(body);
	}

	private void AddTransparentWall(Node3D parent, Vector3 pos, Vector3 size, Color color)
	{
		var body = new StaticBody3D();
		body.Position = pos;

		var col = new CollisionShape3D();
		var shape = new BoxShape3D();
		shape.Size = size;
		col.Shape = shape;
		body.AddChild(col);

		var meshInst = new MeshInstance3D();
		var mesh = new BoxMesh();
		mesh.Size = size;
		meshInst.Mesh = mesh;
		var mat = new StandardMaterial3D();
		mat.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
		mat.AlbedoColor = color;
		meshInst.SetSurfaceOverrideMaterial(0, mat);
		body.AddChild(meshInst);

		parent.AddChild(body);
	}

	private void AddSpikes(Node3D parent, Vector3 center, int count, Color color)
	{
		var mat = new StandardMaterial3D();
		mat.AlbedoColor = color;

		for (int i = 0; i < count; i++)
		{
			float x = center.X + (i % 4 - 1.5f) * 2.5f;
			float z = center.Z - (i / 4) * 3.0f;

			var meshInst = new MeshInstance3D();
			var mesh = new CylinderMesh();
			mesh.TopRadius = 0;
			mesh.BottomRadius = 0.35f;
			mesh.Height = 1.5f;
			meshInst.Mesh = mesh;
			meshInst.SetSurfaceOverrideMaterial(0, mat);
			meshInst.Position = new Vector3(x, center.Y, z);
			parent.AddChild(meshInst);
		}
	}

	// ===== エンドレスモード: ランダムステージ生成 =====
	private void BuildEndlessStage(Node3D p, Node3D w, Node3D s, Color pc, Color sc, Color wc, Color gc, int seedValue)
	{
		var rng = new RandomNumberGenerator();
		rng.Seed = (ulong)seedValue;

		// スタート地点
		AddPlatform(p, new Vector3(0, -0.5f, 0), new Vector3(6, 1, 6), pc);

		// プラットフォームをランダムに配置
		int platCount = 12 + seedValue; // ステージが進むほど足場が増える
		if (platCount > 25) platCount = 25; // 最大25個

		Vector3 currentPos = new Vector3(0, -0.5f, 0);

		for (int i = 0; i < platCount; i++)
		{
			// 次のプラットフォームのサイズ (ステージが進むほど劇的に小さくなる)
			// seedValue = 1: 1.8f 〜 3.2f, seedValue = 10: 0.8f 〜 1.8f のように減少
			float reduction = (seedValue - 1) * 0.15f;
			float sizeW = rng.RandfRange(1.8f, 3.2f) - reduction;
			float sizeD = rng.RandfRange(1.8f, 3.2f) - reduction;
			
			// 最小サイズの限界値は 0.8f
			if (sizeW < 0.8f) sizeW = 0.8f;
			if (sizeD < 0.8f) sizeD = 0.8f;
			Vector3 size = new Vector3(sizeW, 1, sizeD);

			// 次のプラットフォームの位置をジャンプ可能な範囲で計算
			// 足場が狭くなるにつれて、難易度を上げるために間隔も少し広くする
			float difficultyOffset = Mathf.Clamp((seedValue - 1) * 0.05f, 0, 0.8f);
			float offsetZ = rng.RandfRange(-4.5f, -3.2f) - difficultyOffset;
			float offsetX = rng.RandfRange(-2.5f, 2.5f);
			float offsetY = rng.RandfRange(-0.8f, 1.2f); // 登り下りの高低差

			Vector3 nextPos = currentPos + new Vector3(offsetX, offsetY, offsetZ);

			// 足場を配置
			Color platColor = new Color(
				pc.R * rng.RandfRange(0.7f, 1.3f),
				pc.G * rng.RandfRange(0.7f, 1.3f),
				pc.B * rng.RandfRange(0.7f, 1.3f)
			);
			AddPlatform(p, nextPos, size, platColor);

			// 妨害壁（見えない透明な壁）の配置
			// ステージ数が進むほど発生確率が上昇 (最大50%)
			float wallChance = Mathf.Clamp((seedValue - 1) * 0.06f + 0.08f, 0.0f, 0.5f);
			if (i > 1 && i < platCount - 1 && rng.Randf() < wallChance)
			{
				// 足場の中間地点
				Vector3 midPos = (currentPos + nextPos) / 2.0f;
				midPos.Y += rng.RandfRange(0.8f, 1.8f); // 少し高めの位置

				// 壁のタイプ（縦長、横長）をランダムに決定
				if (rng.Randf() < 0.5f)
				{
					// 縦長の壁：横をすり抜ける必要がある
					Vector3 wallSize = new Vector3(rng.RandfRange(1.5f, 2.5f), 3.0f, 0.3f);
					midPos.X += rng.RandfRange(-1.0f, 1.0f);
					
					// わずかに薄っすら見える透明度 (Alpha 0.03) で配置
					AddTransparentWall(w, midPos, wallSize, new Color(1.0f, 1.0f, 1.0f, 0.03f));
				}
				else
				{
					// 低い横長の壁：飛び越える必要がある
					Vector3 wallSize = new Vector3(rng.RandfRange(3.0f, 5.0f), 1.2f, 0.3f);
					midPos.Y = Mathf.Max(currentPos.Y, nextPos.Y) + 0.6f;
					
					AddTransparentWall(w, midPos, wallSize, new Color(1.0f, 1.0f, 1.0f, 0.03f));
				}
			}

			currentPos = nextPos;
		}

		// ゴールプラットフォーム
		Vector3 goalPlatPos = currentPos + new Vector3(rng.RandfRange(-1.5f, 1.5f), rng.RandfRange(0.0f, 0.5f), -4.5f);
		AddPlatform(p, goalPlatPos, new Vector3(5, 1, 5), gc);

		// ゴール判定、トゲ、キルゾーンなどを設定
		SetGoal(goalPlatPos + new Vector3(0, 1.5f, 0));

		// キルゾーンを設定 (全体を覆う大きさ)
		float totalLength = Mathf.Abs(goalPlatPos.Z) + 20.0f;
		SetKillZone(new Vector3(0, -10, goalPlatPos.Z / 2.0f), new Vector3(80, 2, totalLength));

		// トゲトラップとトゲの装飾
		AddSpikes(s, new Vector3(0, -4, goalPlatPos.Z / 2.0f), 24, sc);
		SetSpikeTrap(new Vector3(0, -3.5f, goalPlatPos.Z / 2.0f), new Vector3(60, 2, totalLength));
	}

	private void SetGoal(Vector3 pos)
	{
		var goal = GetTree().CurrentScene.GetNodeOrNull<Area3D>("GoalArea");
		if (goal != null)
		{
			goal.Position = pos;
			var col = goal.GetNodeOrNull<CollisionShape3D>("GoalCollision");
			if (col != null && col.Shape == null)
			{
				var shape = new BoxShape3D();
				shape.Size = new Vector3(4, 4, 4); // ゴールの当たり判定サイズ
				col.Shape = shape;
			}

			// ゴールマーカー（見た目のシリンダー）を追加
			var marker = goal.GetNodeOrNull<MeshInstance3D>("GoalMarker");
			if (marker == null)
			{
				marker = new MeshInstance3D();
				marker.Name = "GoalMarker";
				var mesh = new CylinderMesh();
				mesh.TopRadius = 0.8f;
				mesh.BottomRadius = 0.8f;
				mesh.Height = 3.0f;
				marker.Mesh = mesh;

				var mat = new StandardMaterial3D();
				mat.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
				mat.AlbedoColor = new Color(1.0f, 0.9f, 0.0f, 0.6f); // 光る半透明の黄色
				mat.EmissionEnabled = true;
				mat.Emission = new Color(1.0f, 0.9f, 0.0f);
				mat.EmissionEnergyMultiplier = 1.5f; // 目立たせる
				marker.SetSurfaceOverrideMaterial(0, mat);

				goal.AddChild(marker);
			}
		}
	}

	private void SetSpikeTrap(Vector3 pos, Vector3 size)
	{
		var trap = GetTree().CurrentScene.GetNodeOrNull<Area3D>("SpikeTrap");
		if (trap != null)
		{
			trap.Position = pos;
			var col = trap.GetNodeOrNull<CollisionShape3D>("CollisionShape3D");
			if (col != null)
			{
				var shape = new BoxShape3D();
				shape.Size = size;
				col.Shape = shape;
			}
		}
	}

	private void SetKillZone(Vector3 pos, Vector3 size)
	{
		var kz = GetTree().CurrentScene.GetNodeOrNull<Area3D>("KillZone");
		if (kz != null)
		{
			kz.Position = pos;
			var col = kz.GetNodeOrNull<CollisionShape3D>("KillCollision");
			if (col != null)
			{
				var shape = new BoxShape3D();
				shape.Size = size;
				col.Shape = shape;
			}
		}
	}

	private void UpdateEnvironment(Color skyTop, Color skyHorizon)
	{
		var worldEnv = GetTree().CurrentScene.GetNodeOrNull<WorldEnvironment>("WorldEnvironment");
		if (worldEnv?.Environment != null)
		{
			var env = worldEnv.Environment;
			if (env.Sky?.SkyMaterial is ProceduralSkyMaterial skyMat)
			{
				skyMat.SkyTopColor = skyTop;
				skyMat.SkyHorizonColor = skyHorizon;
			}
		}
	}
}
