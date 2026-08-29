using System.Data;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Build : Control
	{
		[Signal]public delegate void FocusChangeToBuildEventHandler(Build build);
		[Signal]public delegate void UpdateInfoEventHandler();
		[Signal]public delegate void ReDrawEventHandler();
		[Export] public Texture2D Texture;
		public Godot.Collections.Array<Build> NeighborBuild = [];
		public Godot.Collections.Array<Road> NeighborLoad = [];
		private bool _Focus = false;
		public int ID = -1;
		public int BearWeight = 100;
		public int Level = 0;
		public bool Unlock = false; // 解锁，即连接迁徙点
		public bool Function = false; // 建筑功能可以启用
		public bool Upgrade = false; // 正在升级(建造)
		public int ToLevel = 0; // 预存升级
		private TextureRect _Icon;
		private Panel _Panel;
		private TextureRect _TopRightIcon;
		private Timer _Timer;
		private float _BuildRadius = 0f; // 对外半径
		public Vector2I Coordinates = Vector2I.Zero;
        public Data.Building DataBuilding;
		public Definitions.Building DefinitionsBuilding;
		public override void _Ready()
		{
			_Icon = GetNode<TextureRect>("Icon");
			_Panel = GetNode<Panel>("Panel");
			_TopRightIcon = GetNode<TextureRect>("TopRightIcon");
			_Timer = GetNode<Timer>("Timer");

			if(Texture!=null)_Icon.Texture = Texture;
			_Icon.Size = new Vector2(32,32);
			_Icon.Position = _Icon.Size * -0.5f;
			_Panel.Visible = false;
			_Panel.Size = _Icon.Size * 1.41f;
			_Panel.Position = _Panel.Size * -0.5f;

			_BuildRadius = _Icon.Size.X * 0.5f * 1.41f;

			_TopRightIcon.Visible = false;
		}
		public void SetBuildStartPoint(Definitions.Building building) // 新建迁入点
		{
			DefinitionsBuilding = building;
			_Icon.Texture = DefinitionsBuilding.Texture;
			_Icon.SelfModulate = new Color(1,1,1,1f);
			Function = true;
			Level = 1;
			EmitSignal(SignalName.ReDraw);
			EmitSignal(SignalName.UpdateInfo);
			foreach (Road _road in NeighborLoad)
			{
				_road.OnTimerTimeout();
			}
		}
		public void SetBuildBuilding(Definitions.Building building) // 新建建筑
		{
			DefinitionsBuilding = building;
			_Icon.Texture = DefinitionsBuilding.Texture;
			StartUpgrade(1);
			EmitSignal(SignalName.UpdateInfo);
		}
		public void UpgradeBuildBuilding() // 升级建筑
		{
			StartUpgrade(Level+1);
			EmitSignal(SignalName.UpdateInfo);
		}
		public void StartUpgrade(int Tolevel) // 升级核心逻辑
		{
			ToLevel = Tolevel;
			_Timer.WaitTime = DefinitionsBuilding.BuildTime;
			Upgrade = true;
			_TopRightIcon.Visible = true;
			_Icon.SelfModulate = new Color(1,1,1,0.5f);
			_Timer.Start();
			
		}
		public void OnTimerTimeout()
		{
			_TopRightIcon.Visible = false;
			_Icon.SelfModulate = new Color(1,1,1,1f);
			Function = true;
			Upgrade = false;
			Level = ToLevel;
			EmitSignal(SignalName.UpdateInfo);
			EmitSignal(SignalName.ReDraw);
		}
		public void DemolishBuildBuilding() // 销毁建筑
		{
			Level=0;
			Unlock = false;
			Function = false;
			Upgrade = false;
			DefinitionsBuilding = null;
			_Icon.Texture = null;
			EmitSignal(SignalName.UpdateInfo);
			EmitSignal(SignalName.ReDraw);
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
	}
}
