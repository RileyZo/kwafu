using Godot;
using System;

namespace SunriseSunset
{
    public partial class RegionOption : Control
    {
        [Export] private OptionButton OptionButton;

        private RegionsService _regionsService;

        public override void _EnterTree()
        {
            _regionsService = ServiceFinder.FindService<RegionsService>(this);
            _regionsService.RegionsListUpdated += UpdateRegionList;
            _regionsService.CurrentRegionIndexChanged += OptionButton.Select;

            OptionButton.ItemSelected += (index) => _regionsService.CurrentRegionIndex = (int)index;
        }

        /// <summary>
        /// 更新区域列表并调整当前索引
        /// </summary>
        public void UpdateRegionList()
        {
            var regionList = _regionsService.Regions;
            var currentRegionIndex = _regionsService.CurrentRegionIndex;

            OptionButton.Clear();

            foreach (var region in regionList)
                OptionButton.AddItem($"区域{region.Id}");

            OptionButton.Select(currentRegionIndex);
        }
    }
}