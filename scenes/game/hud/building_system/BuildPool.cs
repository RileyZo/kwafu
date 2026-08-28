using System;
using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Data;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class BuildPool : Control
	{
		[Signal]public delegate void FocusChangeToBuildEventHandler(Build build);
		[Signal]public delegate void UpdateInfoEventHandler();
		[Signal]public delegate void ReDrawEventHandler();
		[Signal]public delegate void DiscoverStartingPointEventHandler();
		private PackedScene _BuildScene = GD.Load<PackedScene>("res://scenes/game/hud/building_system/build_road_scenes/Build.tscn");
		private readonly Dictionary<int, Build> IDToBuild = [];
		public void _FocusChangeToBuild(Build build)
		{
			EmitSignal(SignalName.FocusChangeToBuild,build);
		}
		public void _UpdateInfo()
		{
			EmitSignal(SignalName.UpdateInfo);
		}
		public Build AddBuildNode(Data.GraphNode graphNode)
		{
			Build NewBuild = _BuildScene.Instantiate<Build>(); // 实例化
			AddChild(NewBuild); // 入树
			NewBuild.Position = graphNode.Position; // 设置位置
			CallDeferred(nameof(SetInformation),NewBuild, graphNode.BearWeight);
			NewBuild.Unlock = graphNode.Unlock;
			if(graphNode.Building != null)
			{
				NewBuild.DataBuilding = (Data.Building)graphNode.Building;
				Definitions.Building building = GD.Load<Definitions.Building>(graphNode.Building.ResourcePath);
				if(building is AccessPoint){EmitSignal(SignalName.DiscoverStartingPoint);}
			}
			IDToBuild.Add(graphNode.Id,NewBuild);
			return NewBuild;
		}
		public void SetInformation(Build NewBuild,int BearWeight)
		{
			NewBuild.GetBearWeight(BearWeight);
		}
		public void _ReDraw()
		{
			EmitSignal(SignalName.ReDraw);
		}
		public void SubscribeChildSignal()
		{
			foreach (var kv in IDToBuild)
			{
				Build _Build = kv.Value;
				_Build.FocusChangeToBuild += _FocusChangeToBuild;
				_Build.UpdateInfo += _UpdateInfo;
				_Build.ReDraw += _ReDraw;
			}
		}
		public override void _ExitTree()
		{
		    foreach (var kv in IDToBuild)
			{
				Build _Build = kv.Value;
				_Build.FocusChangeToBuild -= _FocusChangeToBuild;
				_Build.UpdateInfo -= _UpdateInfo;
				_Build.ReDraw -= _ReDraw;
			}
		}
	}
}
