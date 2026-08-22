using System.Collections.Generic;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class RoadPool : Control
	{
		//[Signal]public delegate void GiveBuildEventHandler(Build build);EmitSignal(SignalName.GiveBuild,NewBuild);
		private readonly List<Road> _RoadGroup = [];
		private PackedScene _RoadScene = GD.Load<PackedScene>("res://scenes/game/hud/building_system/build_road_scenes/Road.tscn");

		public Road AddRoadNode(Data.GraphEdge graphEdge)
		{
			Road NewRoad = _RoadScene.Instantiate<Road>();
			AddChild(NewRoad);

			_RoadGroup.Add(NewRoad);
			return NewRoad;
		}
	}
}
