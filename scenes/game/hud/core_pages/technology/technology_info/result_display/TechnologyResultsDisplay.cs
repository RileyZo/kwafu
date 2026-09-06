using Godot;
using SunriseSunset.Definitions;
using System;

namespace SunriseSunset
{
    public partial class TechnologyResultsDisplay : Control
    {
        [Export] private PackedScene BuildingInfoScene;
        [Export] private VBoxContainer ResultContainer;

        /// <summary>
        /// 显示科技解锁的建筑结果列表。
        /// </summary>
        public void DisplayResults(Technology technology)
        {
            // 清空现有结果
            foreach (Node child in ResultContainer.GetChildren())
            {
                child.QueueFree();
            }

            // 添加新的建筑信息
            foreach (Building building in technology.UnlockBuildings)
            {
                BuildingInfo infoPanel = BuildingInfoScene.Instantiate<BuildingInfo>();
                ResultContainer.AddChild(infoPanel);
                infoPanel.ShowBuildingInfo(building);
            }
        }
    }
}