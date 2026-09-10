using System;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class RegionInfo : PanelContainer
	{
		/// <summary>
        /// 显示当前区域最大人口的标签。
        /// </summary>
        [Export] private Label MaxPopulationLabel;

		/// <summary>
        /// 显示当前区域可使用人口的标签。
        /// </summary>
        [Export] private Label AvailablePopulationLabel;

        /// <summary>
        /// 区域管理服务的引用。
        /// </summary>
        private RegionsService _regionsService;

        /// <summary>
        /// 当前选中的区域实例。
        /// </summary>
        private MigrationRegion _currentRegion;

        public override void _Ready()
		{
			_regionsService = ServiceFinder.FindService<RegionsService>(this);
			_regionsService.CurrentRegionChanged += OnCurrentRegionChanged;
			UpdateSuppliesDisplay();

		}

        private void OnCurrentRegionChanged(MigrationRegion region)
		{
			_currentRegion = region;
			UpdateSuppliesDisplay();
			
		}

        private void UpdateSuppliesDisplay()
        {
            var region = _regionsService.CurrentRegion;
            _currentRegion = region;
			MaxPopulationLabel.Text = $"最大人口: {region.MaxPopulation}";
			AvailablePopulationLabel.Text = $"可用人口: {region.MaxPopulation - region.UsedPopulation}";
        }

    }
}
