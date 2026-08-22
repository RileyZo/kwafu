using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Road : Control
	{
		[Export] public Texture2D Texture;
		private Panel _Panel;
		private Build NeighborBuildStart; // 无先后
		private Build NeighborBuildEnd;
		public Vector2 BuildCoordinatesStart = Vector2.Zero; // 此处代表绝对坐标，用于绘线（也代表节点间路程的绝对长度）
		public Vector2 BuildCoordinatesEnd = Vector2.Zero;
		public override void _Ready()
		{
			_Panel = GetNode<Panel>("Panel");

			//_Panel.Visible = false;
			//_Panel.Size = _Icon.Size * 1.30f;
			//_Panel.Position = _Panel.Size * -0.5f;
		}
		public void GetNeighbor(Build Build_1,Build Build_2)
		{
			NeighborBuildStart = Build_1;
			NeighborBuildEnd = Build_2;
			//SetBuildCoordinates();
		}
		public void SetBuildCoordinates() // 提取绘线坐标
		{
			Vector2 _StartPos = NeighborBuildStart.Position;
			Vector2 _EndPos = NeighborBuildEnd.Position;
			Vector2 _RoadPos = _EndPos - _StartPos;
			BuildCoordinatesStart = _StartPos + NeighborBuildStart.SearchRadius() * _RoadPos.Normalized();
			BuildCoordinatesEnd = _EndPos - NeighborBuildEnd.SearchRadius() * _RoadPos.Normalized();
			Position = (BuildCoordinatesStart+BuildCoordinatesEnd)/2;
		}
		public Vector2 SearchCoordinates(int k) // 提供两端坐标查询  0 -> 1
		{
			if(k==0)return BuildCoordinatesStart;
			return BuildCoordinatesEnd;
		}
		//public new void MouseEntered() // 鼠标悬停
		//{
		//	_Panel.Visible = true;
		//}
		//public new void MouseExited() // 鼠标离开
		//{
		//	_Panel.Visible = false;
		//}
	}
}