using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Godot.NativeInterop;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class BuildingSingletonManage : ScrollContainer
	{
		[Signal]public delegate void ButtonBuildingEventHandler(Building Resource);

		[Export] private PackedScene BuildSingletonScene;
        [Export] private VBoxContainer BuilingListContainer;

		private readonly List<BuildingListSingleton> _BuildingGraphGroup = [];

		[ExportGroup("Building Resource Paths")]
		[Export(PropertyHint.Dir)] private string LivingBuildingDirectory;
		[Export(PropertyHint.Dir)] private string WarehouseBuildingDirectory;
		[Export(PropertyHint.Dir)] private string ProductionBuildingDirectory;
		[Export(PropertyHint.Dir)] private string ResearchBuildingDirectory;

		public override void _Ready()
		{
            PopulateBuildingCategory(ResearchBuildingDirectory, "研究所");
            PopulateBuildingCategory(LivingBuildingDirectory, "居住单元");
			PopulateBuildingCategory(WarehouseBuildingDirectory, "物资仓库");
			PopulateBuildingCategory(ProductionBuildingDirectory, "生产设施");
		}

		/// <summary>
		/// 填充建筑列表。会添加自己的标签和垂直容器。
		/// </summary>
		/// <param name="path">只包含建筑资源的路径</param>
		/// <param name="labelText">显示在建筑资源列表最前方的标签文本</param>
		private void PopulateBuildingCategory(string path, string labelText)
		{
			// 添加容器和标签
			var container = new VBoxContainer();
			BuilingListContainer.AddChild(container);
			container.AddChild(new Label { Text = labelText });

			// 根据文件列表加载建筑并排序
			string[] resourceNames = ResourceLoader.ListDirectory(path);
			var buildingList = new List<Building>();
			foreach (string name in resourceNames)
			{
				var building = GD.Load<Building>(path.PathJoin(name));
				buildingList.Add(building);
			}
			buildingList.Sort();

			// 根据建筑列表添加选项
			foreach (var building in buildingList)
			{
				var item = BuildSingletonScene.Instantiate<BuildingListSingleton>();
				container.AddChild(item);
				_BuildingGraphGroup.Add(item);
				item.GetResource(building);
				// 转发建筑按钮信号
				item.ButtonBuilding += (building) => EmitSignal(SignalName.ButtonBuilding, building);
			}
		}
		public void UpdateInfo(Build _build)
		{
			foreach (BuildingListSingleton _buildingListSingleton in _BuildingGraphGroup)
			{
				_buildingListSingleton.TextSynthesize(_build);
			}
		}
    }
}
