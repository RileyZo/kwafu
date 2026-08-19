using System;
using Godot;
using Godot.NativeInterop;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildingSingletonManage : ScrollContainer
	{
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

				BuildSingletonScene.GetText((Building.Building)res);
				//CallDeferred(nameof(BuildSingletonScene.GetText),res);
			}
		}

    }
}
