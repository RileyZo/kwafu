using Godot;
using SunriseRunset;
using SunriseSunset.Definitions;
using System;

namespace SunriseSunset
{
    public partial class TechnologyInfo : PanelContainer
    {
        [Signal] public delegate void ResearchStartEventHandler(Technology technology, Build building);
        [Signal] public delegate void ResearchCancelEventHandler(Technology technology, Build building);

        [Export] private Label NameLabel;
        [Export] private TechnologyMaterialsDisplay MaterialsDisplay { get; set; }
        [Export] private TechnologyResultsDisplay ResultsDisplay { get; set; }
        [Export] private TechnologyResearchPanel ResearchPanel { get; set; }

        private TechnologyService _technologyService;
        private Technology _currentShowTechnolgy = null;

        public override void _EnterTree()
        {
            _technologyService = ServiceFinder.FindService<TechnologyService>(this);
            _technologyService.ResearchBuidlingListChanged += OnResearchBuildingListChanged;
        }

        /// <summary>
        /// 选中科技节点时显示信息面板并实时显示科技状态。
        /// </summary>
        /// <param name="technology">选中的科技</param>
        public void OnTechnologyNodeSelected(Technology technology)
        {
            _currentShowTechnolgy = technology;
            _currentShowTechnolgy.OnStateChanged += ShowTechnologyData;
            _currentShowTechnolgy.OnDeliverySuccessed += ShowTechnologyData;

            ShowTechnologyData();
            Show();
        }

        /// <summary>
        /// 取消选中科技节点时隐藏信息面板并停止实时显示科技状态。
        /// </summary>
        public void OnSelectCanceled()
        {
            if (_currentShowTechnolgy != null)
            {
                _currentShowTechnolgy.OnStateChanged -= ShowTechnologyData;
                _currentShowTechnolgy.OnDeliverySuccessed -= ShowTechnologyData;
                _currentShowTechnolgy = null;
            }

            Hide();
        }

        /// <summary>
        /// 显示当前选中科技的详细信息。
        /// </summary>
        private void ShowTechnologyData()
        {
            if (_currentShowTechnolgy == null) return;

            NameLabel.Text = _currentShowTechnolgy.Name;
            MaterialsDisplay.DisplayMaterials(_currentShowTechnolgy);
            ResultsDisplay.DisplayResults(_currentShowTechnolgy);
            ResearchPanel.DisplayResearchInfo(_currentShowTechnolgy);
        }

        /// <summary>
        /// 处理研究建筑列表变化事件。
        /// </summary>
        private void OnResearchBuildingListChanged(Build[] buildings)
        {
            ResearchPanel.UpdateStationOptions(buildings, _currentShowTechnolgy);
        }

        /// <summary>
        /// 处理研究按钮点击事件。
        /// </summary>
        private void OnResearchButtonPressed()
        {
            Build building = ResearchPanel.GetSelectedBuilding();
            if (building == null) return;

            if (building.CurrentTechnology != null)
            {
                NoticeService service = ServiceFinder.FindService<NoticeService>(this);
                NoticeWindow window = service.CreateNoticeWindow();
                window.ShowNotice("无法研究", "该建筑正在研究其他科技，请选择其他建筑。");
                return;
            }

            EmitSignal(SignalName.ResearchStart, _currentShowTechnolgy, building);
        }

        /// <summary>
        /// 处理取消研究按钮点击事件。
        /// </summary>
        private void OnCancelResearchButtonPressed()
        {
            Build building = ResearchPanel?.GetSelectedBuilding();
            if (building == null) return;

            EmitSignal(SignalName.ResearchCancel, _currentShowTechnolgy, building);
        }
    }
}