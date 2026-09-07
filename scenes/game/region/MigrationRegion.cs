using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Data;
using SunriseSunset.Definitions;
using System;

namespace SunriseSunset
{
	public partial class MigrationRegion : Node, IComparable<MigrationRegion>
	{
		[Signal] public delegate void AliveTimeEndedEventHandler();
		[Signal] public delegate void GoodsChangedEventHandler();

		[Export] private Timer AliveTimer;
        [Export] public int BasePopulation;
        [Export] public int BaseCapacity;

		/// <summary>
		/// 建造节点图。
		/// </summary>
		public BuildingGraph BuildingGraph;

		/// <summary>
		/// 区域的ID号。在整个存档中唯一。
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// 区域的名字。
		/// </summary>
		public string RegionName { get; set; }

		/// <summary>
		/// 区域的最大生命时长。
		/// </summary>
		public float MaxAliveTime { get; set; } = 3600.0f;

        /// <summary>
		/// 区域的当前已使用人口。
		/// </summary>
		public int UsedPopulation { get; set; } = 0;
		/// <summary>
		/// 区域的当前最大人口。
		/// </summary>
		public int MaxPopulation { get; set; } = 3;

        /// <summary>
		/// 区域的资源上限。
		/// </summary>
        public int MaxCapacity { get; set; } = 100;

		/// <summary>
		/// 区域的当前生命时长。
		/// </summary>
		public float CurrentAliveTime
		{
			get => _currentAliveTime;
			set
			{
				_currentAliveTime = value;
				if (_currentAliveTime >= MaxAliveTime)
				{
					AliveTimer.Stop();
					EmitSignal(SignalName.AliveTimeEnded);
				}
			}
		}

		/// <summary>
		/// 区域是否存活。
		/// </summary>
		public bool IsAlive { get => _currentAliveTime < MaxAliveTime; }

		/// <summary>
		/// 区域的稳定窗口。当<see cref="CurrentAliveTime"/>超过这个值时将发出<see cref="StabilityWindowEnded"/>信号。
		/// </summary>
		public int StabilityWindow { get; set; }

		/// <summary>
		/// 物资字典。存储当前区域持有的物资及其数量。
		/// </summary>
		[Export] public Dictionary<Good, int> Goods = [];

		private float _currentAliveTime = 0;

        public override void _Ready()
		{
            AliveTimer.Start();
		}

		/// <summary>
		/// 实现比较接口方法，用于支持按照生命时长进行排序。
		/// </summary>
		/// <param name="other">用于比较的另一个区域</param>
		/// <returns>比较的结果</returns>
		public int CompareTo(MigrationRegion other)
        {
            return CurrentAliveTime.CompareTo(other.CurrentAliveTime);
        }

		public void ApplyData(Region data)
		{
			RegionName = data.Name;
			Id = data.Id;
		}

		/// <summary>
		/// 状态更新。由区域自带的更新计时器触发。
		/// </summary>
		public void UpdateState()
		{
			CurrentAliveTime++;
		}

        /// <summary>
        /// 更新区域信息。
        /// </summary>
        public void UpdateAreaInformation()
        {
            BuildingGraph.UpdateAreaInformation();
        }

        /// <summary>
        /// 检查是否有足够数量的特定物资。
        /// </summary>
        public bool HasEnoughGood(Good good, int amount = 1)
        {
            if (good == null || amount <= 0)
            {
                return false;
            }

            return Goods.TryGetValue(good, out int currentAmount) && currentAmount >= amount;
        }

        /// <summary>
        /// 检查是否有足够数量的多种物资。
        /// </summary>
        public bool HasEnoughGoods(Dictionary<Good, int> goods)
        {
            if (goods == null || goods.Count == 0)
            {
                return false;
            }

            foreach ((Good good, int count) in goods)
            {
                if (!HasEnoughGood(good, count))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 增加区域物资。
        /// </summary>
        public bool AddGood(Good good, int amount = 1)
        {
            bool isOverflow;
            if (good == null || amount <= 0)
            {
                return false;
            }
            if (Goods.TryGetValue(good, out int currentAmount))
            {
                if(currentAmount + amount <= MaxCapacity)
                {
                    Goods[good] = currentAmount + amount;
                    isOverflow = true;
                }
                else
                {
                    Goods[good] = MaxCapacity;
                    isOverflow = false;
                }
            }
            else
            {
                if(amount <= MaxCapacity)
                {
                    Goods.Add(good, amount);
                    isOverflow = true;
                }
                else
                {
                    Goods.Add(good, MaxCapacity);
                    isOverflow = false;
                }
                
            }
            EmitSignal(SignalName.GoodsChanged);
            return isOverflow;
        }

        /// <summary>
        /// 尝试减少区域物资。
        /// </summary>
        public bool TryRemoveGood(Good good, int amount = 1)
        {
            if (!HasEnoughGood(good, amount))
            {
                return false;
            }

            int remainingAmount = Goods[good] - amount;

            if (remainingAmount == 0)
            {
                Goods.Remove(good);
            }
            else
            {
                Goods[good] = remainingAmount;
            }

            EmitSignal(SignalName.GoodsChanged);
            return true;
        }

        /// <summary>
        /// 批量增加区域物资。
        /// </summary>
        public bool AddGoods(Dictionary<Good, int> good)
        {
            bool isOverflow = true;
            if (good == null || good.Count == 0)
            {
                return false;
            }

            foreach (var kvp in good)
            {
                if (kvp.Key == null || kvp.Value <= 0)
                {
                    continue;
                }
                if (Goods.TryGetValue(kvp.Key, out int currentAmount))
                {
                    
                    if(currentAmount + kvp.Value <= MaxCapacity)
                    {
                        Goods[kvp.Key] = currentAmount + kvp.Value;
                    }
                    else
                    {
                        Goods[kvp.Key] = MaxCapacity;
                        isOverflow = false;
                    }
                }
                else
                {
                    if(kvp.Value <= MaxCapacity)
                    {
                        Goods.Add(kvp.Key, kvp.Value);
                    }
                    else
                    {
                        Goods.Add(kvp.Key, MaxCapacity);
                        isOverflow = false;
                    }
                }
            }
            EmitSignal(SignalName.GoodsChanged);
            return isOverflow;
        }

        /// <summary>
        /// 尝试批量扣除区域物资。只有所有物资都足够时才执行扣除。
        /// </summary>
        public bool TryRemoveGoods(Dictionary<Good, int> goods)
        {
            if (!HasEnoughGoods(goods))
            {
                return false;
            }

            // 所有物资都足够，执行扣除
            foreach ((Good good, int count) in goods)
            {
                int remainingAmount = Goods[good] - count;

                if (remainingAmount == 0)
                {
                    Goods.Remove(good);
                }
                else
                {
                    Goods[good] = remainingAmount;
                }
            }

            EmitSignal(SignalName.GoodsChanged);
            return true;
        }
    }
}
