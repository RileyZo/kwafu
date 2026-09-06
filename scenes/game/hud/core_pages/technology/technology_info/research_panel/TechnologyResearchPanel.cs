using Godot;
using SunriseSunset.Definitions;
using System;
using System.Linq;

namespace SunriseSunset
{
    public partial class TechnologyResearchPanel : Control
    {
        [Signal] public delegate void ResearchButtonPressedEventHandler();
        [Signal] public delegate void CancelResearchButtonPressedEventHandler();

        [Export] private TextureRect NecessaryStationIcon;
        [Export] private Label NecessaryStationName;
        [Export] private OptionButton StationOption;
        [Export] private Button ResearchButton;
        [Export] private Button CancelResearchButton;
        [Export] private ProgressBar ResearchProgress;

        private Build[] _researchBuildings;
        private Technology _currentTechnology;

        /// <summary>
        /// 显示研究相关信息。
        /// </summary>
        public void DisplayResearchInfo(Technology technology)
        {
            _currentTechnology = technology;
            NecessaryStationIcon.Texture = technology.StationNeeded.Icon;
            NecessaryStationName.Text = technology.StationNeeded.Name;

            // 更新UI元素可见性
            var state = technology.State;

            StationOption.Visible = state == Technology.LockState.Unlockable;
            ResearchProgress.Visible = state == Technology.LockState.Unlocking;
            ResearchProgress.Value = technology.UnlockProgress;
            ResearchButton.Visible = state != Technology.LockState.Unlocking;
            CancelResearchButton.Visible = state == Technology.LockState.Unlocking;

            // 更新研究按钮状态
            UpdateResearchButton(state);
        }

        /// <summary>
        /// 更新研究按钮的状态。
        /// </summary>
        private void UpdateResearchButton(Technology.LockState state)
        {
            switch (state)
            {
                case Technology.LockState.Locking:
                    ResearchButton.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                    ResearchButton.Disabled = true;
                    ResearchButton.Text = "未解锁前置科技";
                    break;
                case Technology.LockState.Unlockable:
                    ResearchButton.SizeFlagsHorizontal = SizeFlags.Fill;
                    ResearchButton.Disabled = false;
                    ResearchButton.Text = "开始研究";
                    break;
                case Technology.LockState.Unlocked:
                    ResearchButton.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                    ResearchButton.Disabled = true;
                    ResearchButton.Text = "已研究";
                    break;
            }
        }

        /// <summary>
        /// 更新科技建筑选项列表。
        /// </summary>
        public void UpdateStationOptions(Build[] buildings, Technology currentTechnology)
        {
            _currentTechnology = currentTechnology;

            // 按照是否符合条件进行排序
            _researchBuildings = buildings
                .OrderByDescending(building =>
                    currentTechnology != null &&
                    building.DefinitionsBuilding == currentTechnology.StationNeeded)
                .ToArray();

            // 清空当前选项并添加新的建筑选项
            StationOption.Clear();
            for (int index = 0; index < _researchBuildings.Length; index++)
            {
                Build build = _researchBuildings[index];
                Building building = build.DefinitionsBuilding;

                StationOption.AddIconItem(
                    texture: building.Icon,
                    label: $"{building.Name}-区域{build._region.Id}",
                    id: index
                );

                // 若建筑不符合当前科技的研究站要求，则禁用该选项
                if (currentTechnology != null && building != currentTechnology.StationNeeded)
                {
                    StationOption.SetItemDisabled(index, true);
                }
            }
        }

        /// <summary>
        /// 获取当前选中的建筑。
        /// </summary>
        public Build GetSelectedBuilding()
        {
            if (_researchBuildings == null) return null;

            int buildIndex = StationOption.GetIndex();
            if (buildIndex < 0 || buildIndex >= _researchBuildings.Length) return null;

            return _researchBuildings[buildIndex];
        }

        private void OnResearchButtonPressed()
        {
            EmitSignal(SignalName.ResearchButtonPressed);
        }

        private void OnCancelResearchButtonPressed()
        {
            EmitSignal(SignalName.CancelResearchButtonPressed);
        }
    }
}