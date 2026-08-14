using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Build : Control
	{
		[Export] public Texture2D Texture;
		[Export] public Godot.Collections.Array<Build> NeighborBuild = [];
		[Export] public Godot.Collections.Array<Road> NeighborLoad = [];

		public float Weight = -1;
		private TextureRect _Icon;
		private Panel _Panel;
		private TextureRect _TopRightIcon;
		public float IconRadius = 0f;
		private Vector2I Coordinates = Vector2I.Zero;
		public override void _Ready()
		{
			_Icon = GetNode<TextureRect>("Icon");
			_Panel = GetNode<Panel>("Panel");
			_TopRightIcon = GetNode<TextureRect>("TopRightIcon");

			_Icon.Texture = Texture;
			IconRadius = _Icon.Size.X * 0.5f;
			_Panel.Visible = false;
			_Panel.Size = _Icon.Size * 1.30f;
			_Panel.Position = _Panel.Size * -0.5f;
		}
		public void AddRoadToBuild(Road _Road,Build _Build) // 新增路径
		{
			NeighborLoad.Add(_Road);
			NeighborBuild.Add(_Build);
		}
		public void GetCoordinates(Vector2I _Vec) // 设置坐标（总体）
		{
			Coordinates = _Vec;
		}
		public Vector2I SearchCoordinates() // 提供坐标查询
		{
			return Coordinates;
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
