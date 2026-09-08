using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Data;
using System;
using System.Linq;

namespace SunriseSunset.Definitions
{
	[GlobalClass]
	public partial class Technology : Resource
	{
		[Export] public string Name;
		[Export] public Texture2D Icon;
		[Export] public Technology FrontierTechnology;
		[Export] public Dictionary<Good, int> ResearchMaterials;
		[Export] public Array<Building> UnlockBuildings;
		[Export] public ResearchBuilding StationNeeded;

		/// <summary>
		/// 科技的锁定、可解锁、解锁中、已解锁状态。
		/// </summary>
		public enum LockState
		{
			Locking,
			Unlockable,
			Unlocked,
			Unlocking
		};

		/// <summary>
		/// 科技的状态发生改变时触发。
		/// </summary>
		public event Action OnStateChanged;

        /// <summary>
        /// 当科技解锁材料交付成功时触发的委托。
        /// </summary>
        public event Action OnDeliverySuccessed;

        /// <summary>
        /// 当科技解锁时触发的委托。
        /// </summary>
        public event Action OnUnlocked;

        /// <summary>
        /// 科技的当前状态。只有解锁中状态可以交付材料。
        /// </summary>
        public LockState State
		{
			get => _state;
			set
			{
				if (_state == value) return;

				LockState oldState = value;
				_state = value;

				OnStateChanged?.Invoke();
				if (_state == LockState.Unlocked)
					OnUnlocked?.Invoke();
			}
		}
		private LockState _state = LockState.Locking;

		/// <summary>
		/// 解锁进度。值域[0, 1]
		/// </summary>
		public float UnlockProgress { get; private set; } = 0;

		/// <summary>
		/// 未交付材料。未处于<see cref="LockState.Unlocking"/>状态时为空。
		/// </summary>
		public Dictionary<Good, int> UndeliveredMaterials { get; private set; }

		/// <summary>
		/// 下一个交付的材料。未处于<see cref="LockState.Unlocking"/>状态时为空。
		/// </summary>
		public Good NextDeliveryMaterial { get; private set; } = null;

		public bool IsPause { get; set; } = false;

		/// <summary>
		/// 开始解锁。更改状态并初始化交付相关属性。
		/// </summary>
		public void StartUnlock()
		{
			if (State == LockState.Unlockable)
			{
				UndeliveredMaterials = ResearchMaterials.Duplicate();
				NextDeliveryMaterial = UndeliveredMaterials.First().Key;
				State = LockState.Unlocking; 
			}
        }

		/// <summary>
		/// 交付材料。必须交付由<see cref="NextDeliveryMaterial"/>获取到的材料。
		/// </summary>
		/// <param name="material"></param>
		public void DeliveryMaterials(Good material)
		{
			if (UndeliveredMaterials.TryGetValue(material, out int count))
			{
				// 材料交付完毕时从未交付字典中移除键
				if (count - 1 <= 0)
					UndeliveredMaterials.Remove(material);
				else
					UndeliveredMaterials[material]--;

				// 字典键数为空时解锁成功
				if (UndeliveredMaterials.Count == 0)
				{
					NextDeliveryMaterial = null;
					NextDeliveryMaterial = null;
					UndeliveredMaterials = null;
					UnlockProgress = 1.0f;
                    State = LockState.Unlocked;
				}
				else
				{
                    NextDeliveryMaterial = UndeliveredMaterials.First().Key;
                    UpdateProgress();
                }

				OnDeliverySuccessed?.Invoke();
            }
		}

		/// <summary>
		/// 将状态设为可解锁状态
		/// </summary>
		public void SetStateToUnlockable() => State = LockState.Unlockable;

		/// <summary>
		/// 获取科技动态数据，用于存档。
		/// </summary>
		/// <returns>科技的动态数据</returns>
		public TechnologyData GetData()
		{
			return new TechnologyData
			{
				State = State,
				UndeliveredMaterials = UndeliveredMaterials.ToDictionary(kvp => kvp.Key.ResourcePath, kvp => kvp.Value)
			};
		}

		/// <summary>
		/// 应用存档数据
		/// </summary>
		/// <param name="state">科技的状态</param>
		/// <param name="undeliveredMaterials">未交付的材料</param>
		public void ApplyData(TechnologyData data)
		{
			if (data.State == LockState.Unlocking)
			{
				UndeliveredMaterials = [];
				foreach ((string path, int count) in data.UndeliveredMaterials)
				{
					UndeliveredMaterials.Add(ResourceLoader.Load<Good>(path), count);
				}
				NextDeliveryMaterial = UndeliveredMaterials.First().Key;
				UpdateProgress();
				State = data.State;
			}
			else
			{
				UnlockProgress = data.State == LockState.Unlocked ? 1.0f : 0;
				State = data.State;
			}
        }

		/// <summary>
		/// 清空资源所有事件的所有订阅。
		/// </summary>
		public void ClearAllSubscriptions()
		{
			OnStateChanged = null;
			OnDeliverySuccessed = null;
			OnUnlocked = null;
		}

		// 更新解锁进度
        private void UpdateProgress()
        {
            int totalCount = 0;
            int deliveredCount = 0;

            foreach (var (material, count) in ResearchMaterials)
            {
                totalCount += count;
                if (UndeliveredMaterials.TryGetValue(material, out int remaining))
                {
                    deliveredCount += count - remaining;
                }
                else
                {
                    deliveredCount += count;
                }
            }

            UnlockProgress = totalCount > 0 ? (float)deliveredCount / totalCount : 1f;
        }
    }
}
