using Godot;
using Godot.Collections;
using SunriseSunset.Definitions;
using System;

namespace SunriseRunset
{
    public partial class MaterialsList : VBoxContainer
    {
        [Export] private PackedScene MaterialItemScene;

        public void ShowGoodsAndCount(Dictionary<Good, int> goods)
        {
            ClearChildren();
            foreach ((Good good, int count) in goods)
            {
                MaterialItem item = InstantiateMaterialItem();
                item.ShowGoodAndCount(good, count);
            }
        }

        public void ShowDeliveryProgresses(Dictionary<Good, int> totalGoods, Dictionary<Good, int> undeliveredGoods)
        {
            ClearChildren();
            foreach ((Good good, int totalCount) in totalGoods)
            {
                MaterialItem item = InstantiateMaterialItem();

                int deliveredCount;

                if (undeliveredGoods.TryGetValue(good, out int undeliveredCount))
                    deliveredCount = totalCount - undeliveredCount;
                else
                    deliveredCount = totalCount;

                item.ShowDeliveryProgress(good, totalCount, deliveredCount);
            }
        }

        private void ClearChildren()
        {
            foreach (Node child in GetChildren()) child.QueueFree();
        }

        private MaterialItem InstantiateMaterialItem()
        {
            MaterialItem item = MaterialItemScene.Instantiate<MaterialItem>();
            AddChild(item);
            return item;
        }
    }
}