using Godot;

public partial class Player : CharacterBody3D
{
	[Export] public float MoveSpeed = 5.0f;
	[Export] public float JumpVelocity = 6.0f;    // 6.0に変更
	[Export] public float MouseSensitivity = 0.002f;

	private float _gravity;
	private Node3D _cameraPivot;
	private Camera3D _camera;
	private bool _isDead = false;
	private bool _isCreative = false;

	public override void _Ready()
	{
		_gravity = (float)ProjectSettings.GetSetting("physics/3d/default_gravity"); // 1.0倍（標準）
		_cameraPivot = GetNode<Node3D>("CameraPivot");
		_camera = GetNode<Camera3D>("CameraPivot/Camera3D");
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _Input(InputEvent @event)
	{
		if (_isDead) return;
		if (@event is InputEventMouseMotion mouseMotion)
		{
			RotateY(-mouseMotion.Relative.X * MouseSensitivity);
			_cameraPivot.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
			Vector3 rot = _cameraPivot.Rotation;
			rot.X = Mathf.Clamp(rot.X, Mathf.DegToRad(-80), Mathf.DegToRad(80));
			_cameraPivot.Rotation = rot;
		}
		
		// クリエイティブモードのトグル (Cキー)
		if (@event is InputEventKey key && key.Pressed && key.Keycode == Key.C)
		{
			_isCreative = !_isCreative;
			GD.Print(_isCreative ? "クリエイティブモード: ON" : "クリエイティブモード: OFF");
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isDead) return;
		Vector3 velocity = Velocity;

		if (_isCreative)
		{
			// クリエイティブモード: 飛行
			float speed = MoveSpeed * 2.5f;
			Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
			Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
			
			// 上下移動
			float upDown = 0;
			if (Input.IsActionPressed("ui_accept")) upDown += 1.0f;
			if (Input.IsKeyPressed(Key.Shift)) upDown -= 1.0f;

			velocity = direction * speed;
			velocity.Y = upDown * speed;
		}
		else
		{
			// 通常モード
			if (!IsOnFloor())
				velocity.Y -= _gravity * (float)delta;

			if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
				velocity.Y = JumpVelocity;

			Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
			Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

			if (direction != Vector3.Zero)
			{
				velocity.X = direction.X * MoveSpeed;
				velocity.Z = direction.Z * MoveSpeed;
			}
			else
			{
				velocity.X = Mathf.MoveToward(velocity.X, 0, MoveSpeed * (float)delta * 10.0f);
				velocity.Z = Mathf.MoveToward(velocity.Z, 0, MoveSpeed * (float)delta * 10.0f);
			}
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	public void Die()
	{
		if (_isDead || _isCreative) return; // クリエイティブ中は死なない
		_isDead = true;
		var deathUI = GetTree().CurrentScene.GetNodeOrNull<Control>("DeathUI");
		if (deathUI != null)
		{
			deathUI.Visible = true;
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
		else
		{
			GetTree().ReloadCurrentScene();
		}
	}
}
