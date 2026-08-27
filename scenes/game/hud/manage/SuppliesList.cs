using Godot;
using System.Collections.Generic;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
    /// <summary>
    /// 物资列表面板，用于显示当前选中区域的物资信息。
    /// </summary>
    public partial class SuppliesList : VBoxContainer
    {
        /// <summary>
        /// 物资列表控件，用于显示物资名称和数量。
        /// </summary>
        [Export] private ItemList SuppliesItemList;

        /// <summary>
        /// 显示当前区域名称的标签。
        /// </summary>
        [Export] private Label RegionNameLabel;

        /// <summary>
        /// 显示当前区域人口的标签。
        /// </summary>
        [Export] private Label PopulationLabel;

        /// <summary>
        /// 区域管理服务的引用。
        /// </summary>
        private RegionsService _regionsService;

        /// <summary>
        /// 当前选中的区域实例。
        /// </summary>
        private MigrationRegion _currentRegion;

        public override void _EnterTree()
        {
            _regionsService = ServiceFinder.FindService<RegionsService>(this);
            _regionsService.CurrentRegionChanged += OnCurrentRegionChanged;
            _regionsService.RegionsListUpdated += OnRegionsListUpdated;
            UpdateSuppliesDisplay();
        }

        public override void _ExitTree()
        {
            if (_regionsService != null)
            {
                _regionsService.CurrentRegionChanged -= OnCurrentRegionChanged;
                _regionsService.RegionsListUpdated -= OnRegionsListUpdated;
            }
        }

        /// <summary>
        /// 当当前区域切换时调用，更新物资显示。
        /// </summary>
        /// <param name="region">切换后的区域实例</param>
        private void OnCurrentRegionChanged(MigrationRegion region)
        {
            _currentRegion = region;
            UpdateSuppliesDisplay();
        }

        /// <summary>
        /// 当区域列表更新时调用，刷新物资显示。
        /// </summary>
        private void OnRegionsListUpdated()
        {
            UpdateSuppliesDisplay();
        }

        /// <summary>
        /// 更新物资显示，包括区域名称、人口和物资列表。
        /// </summary>
        private void UpdateSuppliesDisplay()
        {
            var region = _regionsService.CurrentRegion;
            _currentRegion = region;

            RegionNameLabel.Text = $"区域 {region.Id}";
            PopulationLabel.Text = $"人口: {region.Population}";
            UpdateSuppliesList(region._goods);
        }

        /// <summary>
        /// 更新物资列表显示。
        /// </summary>
        /// <param name="goods">物资字典，键为物资定义，值为数量</param>
        private void UpdateSuppliesList(Dictionary<Good, int> goods)
        {
            SuppliesItemList.Clear();

            if (goods == null || goods.Count == 0)
            {
                SuppliesItemList.AddItem("物资为空");
                return;
            }

            foreach (var kvp in goods)
            {
                string goodName = kvp.Key.Name;
                string displayText = $"{goodName}: {kvp.Value}";
                SuppliesItemList.AddItem(displayText);
            }
        }

        /// <summary>
        /// 清空所有显示内容，显示"未选择区域"状态。
        /// </summary>
        private void ClearDisplay()
        {
            RegionNameLabel.Text = "未选择区域";
            PopulationLabel.Text = "人口: 0";
            SuppliesItemList.Clear();
            SuppliesItemList.AddItem("暂无区域");
        }
    }
}