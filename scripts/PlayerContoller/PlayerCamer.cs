using Godot;

//视角旋转
public partial class PlayerCamer : PlayerBase
{
    [Export]
    public float TILT_UPWER_LIMIT = 90f;
    [Export]
    public float TILT_LOWER_LIMIT = -74f;
    [Export]
    public Camera3D Camera3D;

    public float JOY_DEADZONE = 0.2f;
    // 摇杆死区处理
    private float _ApplyDeadzone(float value)
    {
        if (Mathf.Abs(value) < JOY_DEADZONE)
            return 0f;
        return value;
    }

    public Vector3 _MouseRotation = Vector3.Zero;
    public float _RotationInput = 0f;
    public float _TileInput = 0f;
    private void _UpdateCamera(double delta)
    {
        _MouseRotation.Y += (float)(_RotationInput * delta);
        _MouseRotation.X += (float)(_TileInput * delta);
        _MouseRotation.X = Mathf.Clamp(_MouseRotation.X, TILT_LOWER_LIMIT, TILT_UPWER_LIMIT);

        var trfm = Camera3D.Transform;
        trfm.Basis = Basis.FromEuler(new(Mathf.DegToRad(_MouseRotation.X), 0f, 0f));
        Camera3D.Transform = trfm;

        Transform = Transform.RotatedLocal(Vector3.Up, (float)Mathf.DegToRad(_RotationInput * delta));

        _TileInput = 0f;
        _RotationInput = 0f;
    }
    // public bool _MouseInput = false;
    public override void _UnhandledInput(InputEvent @event)
    {
        base._UnhandledKeyInput(@event);
        // GD.Print($"Event type: {@event.GetType().Name}");  // 打印事件类型
        // _MouseInput = @event is InputEventMouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured;
        if (@event is InputEventMouseMotion mousMotion) //⌨️
        {
            _RotationInput = -mousMotion.Relative.X;
            _TileInput = -mousMotion.Relative.Y;
            GD.Print(new Vector2(_RotationInput, _TileInput));
        }

        if (@event is InputEventJoypadMotion) //🎮
        {
            float joyX = _ApplyDeadzone(Input.GetJoyAxis(0, JoyAxis.RightX));
            float joyY = _ApplyDeadzone(Input.GetJoyAxis(0, JoyAxis.RightY));
            _RotationInput = joyX * -200f;
            _TileInput = joyY * -200f;
        }
    }

    public override void _Ready()
    {
        base._Ready();
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }
    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        _UpdateCamera(delta);
    }
}