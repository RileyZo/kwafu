using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class RoadPool : Control
	{
		//[Signal]public delegate void GiveBuildEventHandler(Build build);EmitSignal(SignalName.GiveBuild,NewBuild);
		private Godot.Collections.Array<Road> ChildRoad=[];
		private int _RoadNodeNumb = 0;
		private PackedScene _RoadScene = GD.Load<PackedScene>("res://scenes/game/hud/building_system/build_road_scenes/Road.tscn");

		public Road AddRoadNode(Build Build_1,Build Build_2)
		{
			_RoadNodeNumb++;
			Road NewRoad = _RoadScene.Instantiate<Road>();
			AddChild(NewRoad);
            NewRoad.CallDeferred(nameof(NewRoad.GetNeighbor),Build_1, Build_2);

			ChildRoad.Add(NewRoad);
			return NewRoad;
		}
		public Godot.Collections.Array<Road> GiveChildRoad()
		{
			return ChildRoad;
		}
	}
}
