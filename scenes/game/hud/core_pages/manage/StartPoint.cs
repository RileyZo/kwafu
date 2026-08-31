using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class StartPoint : VBoxContainer
	{
		[Signal]public delegate void BuildAStartPointEventHandler(Build _build);
		[Export] public Label TheTitle;
		[Export] public RichTextLabel TextBasics;
		[Export] public Button Selected;
		private string _StartPointScenePath = "res://resources/buildings/special/接入点.tres";
		public Build Build;
		public void SetBuild(Build _build)
		{
			Build = _build;
		}
		public void BuildStartPoint()
		{
			Definitions.Building building = GD.Load<Definitions.Building>(_StartPointScenePath);
			Build.SetBuildStartPoint(building);
			Build.Unlock = true;
			EmitSignal(SignalName.BuildAStartPoint,Build);
		}
	}
}
