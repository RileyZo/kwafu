using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildPool : Control
	{
		//[Signal]public delegate void GiveBuildEventHandler(Build build);EmitSignal(SignalName.GiveBuild,NewBuild);
		private Godot.Collections.Array<Build> ChildBuild=[];
		private int _BuildNodeNumb = 0;
		private PackedScene _BuildScene = GD.Load<PackedScene>("res://scenes/game/hud/building_system/Build.tscn");

		public Build AddBuildNode(Vector2 _Vec,int x,int y)
		{
			_BuildNodeNumb++;
			Build NewBuild = _BuildScene.Instantiate<Build>();
			AddChild(NewBuild);
			NewBuild.Position = _Vec;
			
			ChildBuild.Add(NewBuild);
			return NewBuild;
		}
		public Godot.Collections.Array<Build> GiveChildBuild()
		{
			return ChildBuild;
		}
	}
}
