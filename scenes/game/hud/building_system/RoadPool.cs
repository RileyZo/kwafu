using System.Collections.Generic;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class RoadPool : Control
	{
		[Signal]public delegate void FocusChangeToRoadEventHandler(Road road);
		[Signal]public delegate void UpdateInfoEventHandler();
		[Signal]public delegate void ReDrawEventHandler();
		private readonly List<Road> _RoadGroup = [];
		private PackedScene _RoadScene = GD.Load<PackedScene>("res://scenes/game/hud/building_system/build_road_scenes/Road.tscn");
		public void _FocusChangeToRoad(Road road)
		{
			EmitSignal(SignalName.FocusChangeToRoad,road);
		}
		public Road AddRoadNode(Data.GraphEdge graphEdge)
		{
			Road NewRoad = _RoadScene.Instantiate<Road>();
			AddChild(NewRoad);
			NewRoad.AlreadyBuild = graphEdge.AlreadyBuild;
			_RoadGroup.Add(NewRoad);
			return NewRoad;
		}
		public void _UpdateInfo()
		{
			EmitSignal(SignalName.UpdateInfo);
		}
		public void _ReDraw()
		{
			EmitSignal(SignalName.ReDraw);
		}
		public void SubscribeChildSignal()
		{
			foreach (Road _Road in _RoadGroup)
			{
				_Road.FocusChangeToRoad += _FocusChangeToRoad;
				_Road.UpdateInfo += _UpdateInfo;
				_Road.ReDraw += _ReDraw;
			}
		}
		public override void _ExitTree()
		{
		    foreach (Road _Road in _RoadGroup)
			{
				_Road.FocusChangeToRoad -= _FocusChangeToRoad;
				_Road.UpdateInfo -= _UpdateInfo;
				_Road.ReDraw -= _ReDraw;
			}
		}
	}
}
