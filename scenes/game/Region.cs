using Godot;
using SunriseSunset;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class Region : Node, IComparable<Region>
	{
		[Signal] public delegate void AliveTimeEndedEventHandler();

		/// <summary>
		/// 区域的ID号。在整个存档中唯一。
		/// </summary>
		public int Id { get; set; }

		/// <summary>
		/// 区域的最大生命时长。
		/// </summary>
		public int MaxAliveTime { get; set; } = 3600;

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
					_aliveTimer.Stop();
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

		private int _currentAliveTime = 0;
		private Timer _aliveTimer;

		/// <summary>
		/// 实现比较接口方法，用于支持按照生命时长进行排序。
		/// </summary>
		/// <param name="other">用于比较的另一个区域</param>
		/// <returns>比较的结果</returns>
		public int CompareTo(Region other)
        {
            return CurrentAliveTime.CompareTo(other.CurrentAliveTime);
        }

        // 初始化
        public override void _EnterTree()
        {
			// 初始化并启动存活时间计时器
            _aliveTimer = new Timer();
            AddChild(_aliveTimer);
            _aliveTimer.WaitTime = 1.0f;
            _aliveTimer.Timeout += () => CurrentAliveTime++;
			_aliveTimer.Start();
        }
    }
}
