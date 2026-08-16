using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildPool : Control
	{
		//[Signal]public delegate void GiveBuildEventHandler(Build build);EmitSignal(SignalName.GiveBuild,NewBuild);
		private Godot.Collections.Array<Build> ChildBuild=[];
		private int _BuildNodeNumb = 0;
		private PackedScene _BuildScene = GD.Load<PackedScene>("res://scenes/game/hud/building_system/build_road_scenes/Build.tscn");

		public Build AddBuildNode(Vector2 _Vec,int x,int y)
		{
			_BuildNodeNumb++;
			Build NewBuild = _BuildScene.Instantiate<Build>(); // 实例化
			AddChild(NewBuild); // 入树
			NewBuild.Position = _Vec; // 设置位置
			
			ChildBuild.Add(NewBuild);
			return NewBuild;
		}
		public void AddRoadToBuild(Build _Build_My,Road _Road,Build _Build_There)
		{
			_Build_My.AddRoadToBuild(_Road,_Build_There);
		}
		
		public Godot.Collections.Array<Build> GiveChildBuild()
		{
			return ChildBuild;
		}
	}
}
