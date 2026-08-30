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
            _regionsService.CurrentRegionChanged += OnCurrentRegionChanged;
				
            OptionButton.ItemSelected += (index) => _regionsService.CurrentRegionIndex = (int)index;
        }

        private void OnCurrentRegionChanged(MigrationRegion region)
		{
			int index = _regionsService.CurrentRegionIndex;

			if (index >= 0 && index < OptionButton.ItemCount)
			{
				OptionButton.Select(index);
			}
		}


        /// <summary>
        /// 更新区域列表并调整当前索引
        /// </summary>
        public void UpdateRegionList()
        {
            var idList = _regionsService.GetRegionsIds();
            var currentRegionIndex = _regionsService.CurrentRegionIndex;

            OptionButton.Clear();

            foreach (var id in idList)
                OptionButton.AddItem($"区域{id}");

            OptionButton.Select(currentRegionIndex);
        }
    }
}