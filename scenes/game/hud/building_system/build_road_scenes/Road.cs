using System.Security.Cryptography.X509Certificates;
using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class Road : Control
	{
		[Signal]public delegate void FocusChangeToRoadEventHandler(Road road);
		[Signal]public delegate void UpdateInfoEventHandler();
		[Signal]public delegate void ReDrawEventHandler();
		[Export] public TextureRect TopRightIcon;
		[Export] private Timer _Timer;
		[Export] public Good RoadMaterial;
		private Button _Button;
		private bool _Focus = false;
		public bool AlreadyBuild = false; // 已建造
		public bool ISBuildIng = false; // 正在建造
		public int Cost = -1;
		public Build NeighborBuildStart; // 无先后
		public Build NeighborBuildEnd;
		public Vector2 BuildCoordinatesStart = Vector2.Zero; // 此处代表绝对坐标，用于绘线（也代表节点间路程的绝对长度）
		public Vector2 BuildCoordinatesEnd = Vector2.Zero;
		public override void _Ready()
		{
			_Button = GetNode<Button>("Button");

			TopRightIcon.Visible = false;
		}
		public void StartPointSetRoad() // 迁入点特殊建造
		{
			AlreadyBuild = true;
			EmitSignal(SignalName.UpdateInfo);
			EmitSignal(SignalName.ReDraw);
			UnlockToNeighborBuild();
		}
		public void BuildRoad() // 开始建造
		{
			_Timer.WaitTime = Cost;
			TopRightIcon.Visible = true;
			ISBuildIng = true;
			_Timer.Start();
			EmitSignal(SignalName.UpdateInfo);
		}
		public void OnTimerTimeout() // 建造结束
		{
			TopRightIcon.Visible = false;
			AlreadyBuild = true;
			ISBuildIng = false;
			EmitSignal(SignalName.UpdateInfo);
			EmitSignal(SignalName.ReDraw);
			UnlockToNeighborBuild();
		}
		public void OnGuiInput(InputEvent evt)
		{
			if (evt is InputEventMouseButton mb)
		    {
		        if (mb.Pressed && mb.ButtonIndex == MouseButton.Left)
		        {
		            if (!_Focus)
					{
						EmitSignal(SignalName.FocusChangeToRoad,this);
					}
		        }
		    }
		}
		public void SetFocus(bool _Fc) // 设置伪焦点
		{
			_Focus = _Fc;
		}
		public void GetNeighbor(Build Build_1,Build Build_2)
		{
			NeighborBuildStart = Build_1;
			NeighborBuildEnd = Build_2;
			//SetBuildCoordinates();
		}
		public void SetBuildCoordinates() // 提取坐标
		{
			Vector2 _StartPos = NeighborBuildStart.Position;
			Vector2 _EndPos = NeighborBuildEnd.Position;
			Vector2 _RoadPos = _EndPos - _StartPos;
			BuildCoordinatesStart = _StartPos + NeighborBuildStart.SearchRadius() * _RoadPos.Normalized();
			BuildCoordinatesEnd = _EndPos - NeighborBuildEnd.SearchRadius() * _RoadPos.Normalized();
			Position = (BuildCoordinatesStart+BuildCoordinatesEnd)/2;

			_Button.Size = new Vector2( 24 , BuildCoordinatesStart.DistanceTo(BuildCoordinatesEnd));
			_Button.Position = -_Button.Size/2;
			TopRightIcon.Size = new Vector2(24, 24);
			TopRightIcon.Position = -TopRightIcon.Size/2;
			TopRightIcon.PivotOffset = TopRightIcon.Size/2;

			Rotation = (BuildCoordinatesEnd-BuildCoordinatesStart).Angle()+ Mathf.Pi/2;
			TopRightIcon.Rotation = -Rotation;

			Cost = 5 + (int)(BuildCoordinatesStart-BuildCoordinatesEnd).Length()/50;
		}
		public void UnlockToNeighborBuild()
		{
			NeighborBuildStart.Unlock = true;
			NeighborBuildEnd.Unlock = true;
			EmitSignal(SignalName.UpdateInfo);
		}
		public bool SearchUnlock() // 提供连结查询
		{
			if(!NeighborBuildStart.Unlock && !NeighborBuildEnd.Unlock){return false;}
			return true;
		}
		public Vector2 SearchCoordinates(int k) // 提供两端坐标查询  0 -> 1
		{
			if(k==0)return BuildCoordinatesStart;
			return BuildCoordinatesEnd;
		}
	}
}