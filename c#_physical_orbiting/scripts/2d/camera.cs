using Godot;

public partial class camera : Camera2D {
	private bool dragging = false;
	private Vector2 grab_point;
	[Export] private int camera_speed = 1500;
	[Export] private int rotation_speed = 2;
	//var background = GetNode("");

	public override void _Ready() {
		Zoom = new Vector2(50, 50);
	}
	public override void _Process(double delta) {
		Vector2 dir = Input.GetVector("A", "D", "W", "S");
		float rotate = Input.GetAxis("Q", "E");
		Vector2 direction = dir.Rotated(Rotation);
		Position = new Vector2(Position.X + (direction.X * camera_speed / Zoom.X * (float)delta),
			Position.Y + (direction.Y * camera_speed / Zoom.Y * (float)delta));
		Rotation += rotate * rotation_speed * (float)delta;
	}
	public override void _UnhandledInput(InputEvent @event) {
		if (@event is InputEventMouseButton btn && btn.ButtonIndex == MouseButton.Right) {
			dragging = btn.Pressed;
			if (btn.Pressed) {
				grab_point = GetGlobalMousePosition();
				GetViewport().SetInputAsHandled();
			}
		}
		else if (@event is InputEventMouseMotion motion && dragging) {
			Position -= GetGlobalMousePosition() - grab_point;
			Position -= motion.Relative / Zoom;
			GetViewport().SetInputAsHandled();
		}
		else if (@event is InputEventMouseButton{Pressed: true}mouse) {
			if (mouse.ButtonIndex == MouseButton.WheelUp)
				Zoom *= 1.1f;
			else if (mouse.ButtonIndex == MouseButton.WheelDown)
				Zoom /= 1.1f;
			Zoom = new Vector2(
				Mathf.Clamp(Zoom.X, 0.5f, 400f),
				Mathf.Clamp(Zoom.Y, 0.5f, 400f));
		} else if (@event is InputEventKey key && key.Pressed && key.Keycode == Key.R) {
			Rotation = 0;
			Position = new Vector2(0, 0);
		}
	}
}
