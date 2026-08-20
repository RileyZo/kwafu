using System;
using Godot;
using Godot.NativeInterop;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildingSingletonManage : ScrollContainer
	{
		[Signal]public delegate void ButtonBuildingEventHandler(SunriseSunset.Building.Building Res);
		[Export] private PackedScene _BuildSingletonScene;
        [Export] private VBoxContainer _List;
		private readonly string BuildingsString = "res://resources/buildings/";
        private string[] BuildingsTableOfContents = ResourceLoader.ListDirectory("res://resources/buildings/");
		public override void _Ready()
		{
			foreach (string BuildingString in BuildingsTableOfContents)
			{
				string _Building = BuildingsString + BuildingString;
				var res = ResourceLoader.Load(_Building);

			    BuildingListSingleton BuildSingletonScene = _BuildSingletonScene.Instantiate<BuildingListSingleton>(); // 实例化
				_List.AddChild(BuildSingletonScene); // 入树

				BuildSingletonScene.GetResource((Building.Building)res);
				CallDeferred(nameof(ConnectionBuildingSignal));
			}
		}
		public void ConnectionBuildingSignal() // 订阅建造建筑信号
		{
			foreach (BuildingListSingleton child in _List.GetChildren())
            {
                child.ButtonBuilding += BuildingSignal;
			}
		}
		public void BuildingSignal(SunriseSunset.Building.Building Res) // 建造建筑信号发往上级
		{
			EmitSignal(SignalName.ButtonBuilding,Res);
		}
    }
}
