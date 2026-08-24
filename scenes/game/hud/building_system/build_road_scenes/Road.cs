using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Road : Control
	{
		[Signal]public delegate void FocusChangeToRoadEventHandler(Road road);
		[Export] public Texture2D Texture;
		private Button _Button;
		private bool _Focus = false;
		private Build NeighborBuildStart; // 无先后
		private Build NeighborBuildEnd;
		public Vector2 BuildCoordinatesStart = Vector2.Zero; // 此处代表绝对坐标，用于绘线（也代表节点间路程的绝对长度）
		public Vector2 BuildCoordinatesEnd = Vector2.Zero;
		public override void _Ready()
		{
			_Button = GetNode<Button>("Button");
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

			Rotation = (BuildCoordinatesEnd-BuildCoordinatesStart).Angle()+ Mathf.Pi/2;
		}
		public Vector2 SearchCoordinates(int k) // 提供两端坐标查询  0 -> 1
		{
			if(k==0)return BuildCoordinatesStart;
			return BuildCoordinatesEnd;
		}
	}
}