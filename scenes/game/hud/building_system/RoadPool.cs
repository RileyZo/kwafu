using System.Collections.Generic;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class RoadPool : Control
	{
		[Signal]public delegate void FocusChangeToRoadEventHandler(Road road);
		private readonly List<Road> _RoadGroup = [];
		private PackedScene _RoadScene = GD.Load<PackedScene>("res://scenes/game/hud/building_system/build_road_scenes/Road.tscn");
		public void _FocusChangeToRoad(Road road)
		{
			GD.Print("1234");
			EmitSignal(SignalName.FocusChangeToRoad,road);
		}
		public Road AddRoadNode(Data.GraphEdge graphEdge)
		{
			Road NewRoad = _RoadScene.Instantiate<Road>();
			AddChild(NewRoad);

			_RoadGroup.Add(NewRoad);
			return NewRoad;
		}
		public void SubscribeChildSignal()
		{
			foreach (Road _Road in _RoadGroup)
			{
				_Road.FocusChangeToRoad += _FocusChangeToRoad;
			}
		}
		public override void _ExitTree()
		{
		    foreach (Road _Road in _RoadGroup)
			{
				_Road.FocusChangeToRoad -= _FocusChangeToRoad;
			}
		}
	}
}
