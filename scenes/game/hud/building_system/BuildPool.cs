using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildPool : Control
	{
		//[Signal]public delegate void GiveBuildEventHandler(Build build);EmitSignal(SignalName.GiveBuild,NewBuild);
		private PackedScene _BuildScene = GD.Load<PackedScene>("res://scenes/game/hud/building_system/build_road_scenes/Build.tscn");
		private readonly Dictionary<int, Build> IDToBuild = [];
		public Build AddBuildNode(Data.GraphNode graphNode)
		{
			Build NewBuild = _BuildScene.Instantiate<Build>(); // 实例化
			AddChild(NewBuild); // 入树
			NewBuild.Position = graphNode.Position; // 设置位置
			CallDeferred(nameof(SetInformation),NewBuild, graphNode.BearWeight,graphNode.Unlock);

			IDToBuild.Add(graphNode.Id,NewBuild);
			return NewBuild;
		}
		public void SetInformation(Build NewBuild,int BearWeight,bool Unlock)
		{
			NewBuild.GetBearWeight(BearWeight);
			NewBuild.Unlock = Unlock;
		}
		
	}
}
