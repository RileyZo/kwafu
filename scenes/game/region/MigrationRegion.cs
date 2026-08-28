using Godot;
using SunriseSunset;
using SunriseSunset.Data;
using SunriseSunset.Definitions;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class MigrationRegion : Node, IComparable<MigrationRegion>
	{
		[Signal] public delegate void AliveTimeEndedEventHandler();
		[Signal] public delegate void GoodsChangedEventHandler();

		[Export] private Timer AliveTimer;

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
		public int MaxAliveTime { get; set; } = 3600;

		/// <summary>
		/// 区域的当前人口。
		/// </summary>
		public int Population { get; private set; }

		/// <summary>
		/// 区域的当前生命时长。
		/// </summary>
		public int CurrentAliveTime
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
		public Dictionary<Good, int> _goods = [];

		private int _currentAliveTime = 0;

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
			Population = data.Population;
		}

		/// <summary>
		/// 状态更新。由区域自带的更新计时器触发。
		/// </summary>
		public void UpdateState()
		{
			CurrentAliveTime++;
		}

		/// <summary>
		/// 增加区域物资。
		/// </summary>
		public void AddGood(Good good, int amount = 1)
		{
			if (good == null || amount <= 0)
			{
				return;
			}

			if (_goods.TryGetValue(good, out int currentAmount))
			{
				_goods[good] = currentAmount + amount;
			}
			else
			{
				_goods.Add(good, amount);
			}

			EmitSignal(SignalName.GoodsChanged);
		}


        /// <summary>
        /// 尝试减少区域物资。
        /// </summary>
        public bool TryRemoveGood(Good good, int amount = 1)
		{
			if (good == null || amount <= 0)
			{
				return false;
			}

			if (!_goods.TryGetValue(good, out int currentAmount))
			{
				return false;
			}

			if (currentAmount < amount)
			{
				return false;
			}

			int remainingAmount = currentAmount - amount;

			if (remainingAmount == 0)
			{
				_goods.Remove(good);
			}
			else
			{
				_goods[good] = remainingAmount;
			}

			EmitSignal(SignalName.GoodsChanged);
			return true;
		}
    }
}
