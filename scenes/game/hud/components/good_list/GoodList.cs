using Godot;
using Godot.Collections;
using SunriseSunset.Definitions;
using System;

namespace SunriseRunset
{
    public partial class GoodList : VBoxContainer
    {
        [Export] private PackedScene MaterialItemScene;

        /// <summary>
        /// 显示物品图标、名称和数量。
        /// </summary>
        /// <param name="goods"></param>
        public void ShowGoodsAndCount(Dictionary<Good, int> goods)
        {
            if (goods == null) return;
            ClearChildren();
            foreach ((Good good, int count) in goods)
            {
                GoodItem item = InstantiateMaterialItem();
                item.ShowGoodAndCount(good, count);
            }
        }
        /// <summary>
        /// 显示物品图标、名称和数量。
        /// </summary>
        /// <param name="goods"></param>
        public void ShowGoodsAndCountMax(Dictionary<Good, int> goods,int MaxCapacity)
        {
            if (goods == null) return;
            ClearChildren();
            foreach ((Good good, int count) in goods)
            {
                GoodItem item = InstantiateMaterialItem();
                item.ShowGoodAndCountMax(good, count,MaxCapacity);
            }
        }

        /// <summary>
        /// 显示物品的提交情况。未提交字典或其键为空时视为提交完成。
        /// </summary>
        /// <param name="totalGoods">需要提交的总物资</param>
        /// <param name="undeliveredGoods">未提交的物资</param>
        public void ShowDeliveryProgresses(Dictionary<Good, int> totalGoods, Dictionary<Good, int> undeliveredGoods)
        {
            if (totalGoods == null) return;

            ClearChildren();
            foreach ((Good good, int totalCount) in totalGoods)
            {
                GoodItem item = InstantiateMaterialItem();

                int deliveredCount;

                if (undeliveredGoods != null)
                {
                    if (undeliveredGoods.TryGetValue(good, out int undeliveredCount))
                        deliveredCount = totalCount - undeliveredCount;
                    else
                        deliveredCount = totalCount;
                }
                else
                {
                    deliveredCount = totalCount;
                }

                item.ShowDeliveryProgress(good, totalCount, deliveredCount);
            }
        }

        private void ClearChildren()
        {
            foreach (Node child in GetChildren()) child.QueueFree();
        }

        private GoodItem InstantiateMaterialItem()
        {
            GoodItem item = MaterialItemScene.Instantiate<GoodItem>();
            AddChild(item);
            return item;
        }
    }
}