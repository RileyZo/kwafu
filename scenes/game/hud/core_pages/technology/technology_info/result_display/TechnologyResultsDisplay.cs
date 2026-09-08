using Godot;
using SunriseSunset.Definitions;
using System;

namespace SunriseSunset
{
    public partial class TechnologyResultsDisplay : Control
    {
        [Export] private PackedScene BuildingInfoScene;
        [Export] private VBoxContainer ResultContainer;
        [Export] private Technology FinalTechnology;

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
            if (technology == FinalTechnology)
            {
                ResultContainer.AddChild(new Label { Text = "完成游戏。"});
            }
            else
            {
                foreach (Building building in technology.UnlockBuildings)
                {
                    BuildingInfo infoPanel = BuildingInfoScene.Instantiate<BuildingInfo>();
                    ResultContainer.AddChild(infoPanel);
                    infoPanel.ShowBuildingInfo(building);
                }
            }
        }
    }
}