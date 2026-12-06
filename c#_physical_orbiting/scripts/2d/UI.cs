using Godot;
using System;

public partial class UI : CanvasLayer {
	public Node2D main;
	public override void _Ready() {
		var scene = this.GetParent()?.GetParent();
		main = scene as planet_manager;
	}
	public override void _Process(double delta) {}
	private void _exit() {
		GetTree().Quit();
	}
}
