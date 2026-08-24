using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Data;

namespace SunriseSunset
{
	public partial class BuildPool : Control
	{
		[Signal]public delegate void FocusChangeToBuildEventHandler(Build build);
		private PackedScene _BuildScene = GD.Load<PackedScene>("res://scenes/game/hud/building_system/build_road_scenes/Build.tscn");
		private readonly Dictionary<int, Build> IDToBuild = [];
		public void _FocusChangeToBuild(Build build)
		{
			EmitSignal(SignalName.FocusChangeToBuild,build);
		}
		public Build AddBuildNode(Data.GraphNode graphNode)
		{
			Build NewBuild = _BuildScene.Instantiate<Build>(); // 实例化
			AddChild(NewBuild); // 入树
			NewBuild.Position = graphNode.Position; // 设置位置
			CallDeferred(nameof(SetInformation),NewBuild, graphNode.BearWeight,graphNode.Unlock,graphNode.Building);

			IDToBuild.Add(graphNode.Id,NewBuild);
			return NewBuild;
		}
		public void SetInformation(Build NewBuild,int BearWeight,bool Unlock,Building building)
		{
			NewBuild.GetBearWeight(BearWeight);
			NewBuild.Unlock = Unlock;
			NewBuild.building = building;
		}
		public void SubscribeChildSignal()
		{
			foreach (var kv in IDToBuild)
			{
				Build _Build = kv.Value;
				_Build.FocusChangeToBuild += _FocusChangeToBuild;
			}
		}
		public override void _ExitTree()
		{
		    foreach (var kv in IDToBuild)
			{
				Build _Build = kv.Value;
				_Build.FocusChangeToBuild -= _FocusChangeToBuild;
			}
		}
	}
}
