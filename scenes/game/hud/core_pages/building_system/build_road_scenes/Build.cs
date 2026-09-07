using System.Data;
using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class Build : Control
	{
		[Signal]public delegate void FocusChangeToBuildEventHandler(Build build);
		[Signal]public delegate void UpdateInfoEventHandler();
		[Signal]public delegate void ReDrawEventHandler();
		[Signal]public delegate void DiscoverStartingPointEventHandler();
		[Export] public Texture2D Texture;
		public Godot.Collections.Array<Build> NeighborBuild = [];
		public Godot.Collections.Array<Road> NeighborLoad = [];
		private bool _Focus = false;
		public int ID = -1;
		public int BearWeight = 100;
		public bool Unlock = false; // 解锁，即连接迁徙点
		public bool Function = false; // 建筑功能可以启用
		public bool TryWork = false; // 尝试生产（如果可以生产）
		public bool Working = false; // 是否正在生产或研究（如果可以生产或研究）
		public bool NeedSingleSettlement = false; // 是否需要进行结算
		private TextureRect _Icon;
		private Panel _Panel;
		private TextureRect _TopRightIcon;
		private Timer _Timer;
		public Timer _ProductionTimer;
		private float _BuildRadius = 0f; // 对外半径
		public Vector2I Coordinates = Vector2I.Zero;
		private RegionsService _regionService;
		private MigrationRegion _region;
        public Data.Building DataBuilding;
		public Definitions.Building DefinitionsBuilding;
		public Technology CurrentTechnology;
		public override void _EnterTree()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
        }
		public override void _Ready()
		{
			_Icon = GetNode<TextureRect>("Icon");
			_Panel = GetNode<Panel>("Panel");
			_TopRightIcon = GetNode<TextureRect>("TopRightIcon");
			_Timer = GetNode<Timer>("Timer");
			_ProductionTimer = GetNode<Timer>("ProductionTimer");
			Initialize();

		}
		public override void _Process(double delta)
        {
            base._Process(delta);
			if (TryWork && !Working)
			{
				TryToWork();
			}
        }
		public void ChangedWorking() // 更改工作状态
		{
			TryWork = !TryWork;
			if (TryWork)
			{
				if (DefinitionsBuilding is ProductionBuilding productionBuilding)
				{
					_ProductionTimer.WaitTime = productionBuilding.BaseTimeConsuming;
					_ProductionTimer.OneShot = true;
				}
				else if(DefinitionsBuilding is AccessPoint accessPoint)
				{
					_ProductionTimer.WaitTime = accessPoint.BaseTimeConsuming;
					_ProductionTimer.OneShot = true;
				}
			}
			else
			{
				if(Working){GiveUpToWork();}
			}
			EmitSignal(SignalName.UpdateInfo);
		}
		public void TryToWork() // 尝试本次生产
		{
			if (DefinitionsBuilding is ProductionBuilding productionBuilding)
			{
				if (_regionService.CurrentRegion.TryRemoveGoods(productionBuilding.InputMatters))
				{
					Working = true;
					_ProductionTimer.Start();
				}
			}
			else
			{
				Working = true;
				_ProductionTimer.Start();
			}
		}
		public void GiveUpToWork() // 放弃本次生产
		{
			if (DefinitionsBuilding is ProductionBuilding productionBuilding)
			{
				_region.AddGoods(productionBuilding.InputMatters);
			}
			Working = false;
			_ProductionTimer.Stop();
		}
		public void OnProductionTimerTimeout() // 单次生产结算
		{
			NeedSingleSettlement = true; // 资源是否需要结算
			if (DefinitionsBuilding is ProductionBuilding productionBuilding)
			{
				if (!_region.AddGoods(productionBuilding.OutputMatters))
				{
					TryWork = false;
					EmitSignal(SignalName.UpdateInfo);
				}
			}
			else if(DefinitionsBuilding is AccessPoint accessPoint)
			{
				_region.AddGoods(accessPoint.OutputMatters);
				TryWork = false;
			}
			Working = false;
		}
		public double GetProductionTime() // 生产进度百分比
		{
			if (_ProductionTimer.IsStopped())
			{
				return 0;
			}
			return (_ProductionTimer.WaitTime-_ProductionTimer.TimeLeft)/_ProductionTimer.WaitTime;
		}
		public bool ResearchDeduct(Technology technology)
		{
			CurrentTechnology = technology;
			return _region.TryRemoveGood(technology.NextDeliveryMaterial);
		}
		public void SetBuildStartPoint(Definitions.Building building) // 新建迁入点
		{
			DefinitionsBuilding = building;
			_Icon.Texture = DefinitionsBuilding.Texture;
			_Icon.SelfModulate = new Color(1,1,1,1f);
			Function = true;
			_region = _regionService.CurrentRegion;
			EmitSignal(SignalName.DiscoverStartingPoint);
			EmitSignal(SignalName.ReDraw);
			EmitSignal(SignalName.UpdateInfo);
			foreach (Road _road in NeighborLoad)
			{
				_road.OnTimerTimeout();
			}
			_region.UpdateAreaInformation();
		}
		public void SetBuildBuilding(Definitions.Building building) // 新建建筑
		{
			DefinitionsBuilding = building;
			_Icon.Texture = DefinitionsBuilding.Texture;
			_Timer.WaitTime = DefinitionsBuilding.BuildTime;
			_region = _regionService.CurrentRegion;
			Function = false;
			_TopRightIcon.Visible = true;
			_Icon.SelfModulate = new Color(1,1,1,0.5f);
			_Timer.Start();
			EmitSignal(SignalName.UpdateInfo);
			_region.UpdateAreaInformation();
		}
		public void OnTimerTimeout()
		{
			_TopRightIcon.Visible = false;
			_Icon.SelfModulate = new Color(1,1,1,1f);
			Function = true;
			ChangedWorking();
			EmitSignal(SignalName.UpdateInfo);
			EmitSignal(SignalName.ReDraw);
			_region.UpdateAreaInformation();
		}
		public void DemolishBuildBuilding() // 销毁建筑
		{
			TryWork = false;
			if (Working)
			{
				GiveUpToWork();
			}
			Function = false;
			DefinitionsBuilding = null;
			_Icon.Texture = null;
			EmitSignal(SignalName.UpdateInfo);
			EmitSignal(SignalName.ReDraw);
			_region.UpdateAreaInformation();
		}
		public void OnGuiInput(InputEvent evt)
		{
			if (evt is InputEventMouseButton mb)
		    {
		        if (mb.Pressed && mb.ButtonIndex == MouseButton.Left)
		        {
		            if (!_Focus)
					{
						EmitSignal(SignalName.FocusChangeToBuild,this);
					}
		        }
		    }
		}
		public void FocusRe()
		{
			EmitSignal(SignalName.FocusChangeToBuild,this);
		}
		public void SetFocus(bool _Fc) // 设置伪焦点
		{
			_Focus = _Fc;
		}
		public void AddRoadToBuild(Road _Road,Build _Build) // 新增路径
		{
			NeighborLoad.Add(_Road);
			NeighborBuild.Add(_Build);
		}
		public float SearchRadius() // 提供外圈半径查询
		{
			return _BuildRadius;
		}
		public void GetBearWeight(int k) // 设置承重
		{
			BearWeight += k;
			_BuildRadius *= 1+((float)k/100f)*0.5f;
			_Icon.Size *= 1+((float)k/100f)*0.5f;
			_Icon.Position = _Icon.Size * -0.5f;
			_Panel.Size *= 1+((float)k/100f)*0.5f;
			_Panel.Position = _Panel.Size * -0.5f;
		}
		public new void MouseEntered() // 鼠标悬停
		{
			_Panel.Visible = true;
		}
		public new void MouseExited() // 鼠标离开
		{
			_Panel.Visible = false;
		}
		public void Initialize()
		{
			if(Texture!=null)_Icon.Texture = Texture;
			_Icon.Size = new Vector2(32,32);
			_Icon.Position = _Icon.Size * -0.5f;
			_Panel.Visible = false;
			_Panel.Size = _Icon.Size * 1.41f;
			_Panel.Position = _Panel.Size * -0.5f;

			_BuildRadius = _Icon.Size.X * 0.5f * 1.41f;

			_TopRightIcon.Visible = false;
		}
	}
}
