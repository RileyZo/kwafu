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
        [Export] private Button LockingPormpt;
        [Export] private HBoxContainer ResearchButtonContainer;
        [Export] private Button CancelResearchButton;
        [Export] private Button ContinueResearchButton;
        [Export] private Button UnlockedPrompt;
        [Export] private ProgressBar ResearchProgress;

        private Build[] _researchBuildings;
        private Technology _currentTechnology;
        private bool _isResearching;

        /// <summary>
        /// 显示研究相关信息。
        /// </summary>
        public void DisplayResearchInfo(Technology technology)
        {
            _currentTechnology = technology;
            NecessaryStationIcon.Texture = technology.StationNeeded.Icon;
            NecessaryStationName.Text = technology.StationNeeded.Name;
            ResearchProgress.Value = technology.UnlockProgress;
            UpdateControlVisible();
        }

        // 更新UI元素的可见性
        private void UpdateControlVisible()
        {
            Technology.LockState state = _currentTechnology.State;
            ResearchProgress.Visible = state == Technology.LockState.Unlocking;
            switch (state)
            {
                case Technology.LockState.Locking:
                    LockingPormpt.Show();
                    break;
                case Technology.LockState.Unlockable:
                    ResearchButtonContainer.Show();
                    break;
                case Technology.LockState.Unlocking:
                    if (_isResearching) CancelResearchButton.Show();
                    else ContinueResearchButton.Show();
                    break;
                case Technology.LockState.Unlocked:
                    UnlockedPrompt.Show();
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
            if (_researchBuildings.Length == 0)
            {
                StationOption.AddItem("无可用研究站");
            }
            else
            {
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
            _isResearching = true;
            UpdateControlVisible();
        }

        private void OnCancelResearchButtonPressed()
        {
            EmitSignal(SignalName.CancelResearchButtonPressed);
            _isResearching = false;
            UpdateControlVisible();
        }
    }
}