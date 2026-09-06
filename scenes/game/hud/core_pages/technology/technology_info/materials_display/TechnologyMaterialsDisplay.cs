using Godot;
using SunriseRunset;
using SunriseSunset.Definitions;
using System;

namespace SunriseSunset
{
    public partial class TechnologyMaterialsDisplay : Control
    {
        [Export] private GoodList MaterialsList;

        /// <summary>
        /// 显示科技所需材料列表。
        /// </summary>
        public void DisplayMaterials(Technology technology)
        {
            if (technology.State == Technology.LockState.Unlocking)
            {
                MaterialsList.ShowDeliveryProgresses(
                    technology.ResearchMaterials,
                    technology.UndeliveredMaterials
                );
            }
            else
            {
                MaterialsList.ShowGoodsAndCount(technology.ResearchMaterials);
            }
        }
    }
}