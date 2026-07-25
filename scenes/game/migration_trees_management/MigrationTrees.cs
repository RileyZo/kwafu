using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class MigrationTrees : Node2D
	{	
		private bool TreeSpeedRandom = true; //树的速度是否拥有区间
		private bool TreeSpeedFixed = true;//树重生后是否在区间内拥有一个新的速度
		private float TreeSpeed = 100f;//树的标准初始速度
		private float TreeSpeedrange = 5f;//树的速度区间幅度(如果TreeSpeed = 100，TreeSpeedrange = 5，则区间为 95-105 )
		[Export] public Sprite2D Sun;
		private Sprite2D _Planet;
		private float Radius;
		PackedScene TreeScene = ResourceLoader.Load<PackedScene>("res://scenes/game/migration_trees_management/tree.tscn");
		public override void _Ready()
		{
			_Planet = GetParent() as Sprite2D;
			Radius = _Planet.Texture.GetWidth()*0.5f;
			
            _treee();
		} 
		public void _treee()
		{
			Node2D Tree = (Node2D)TreeScene.Instantiate();
			
            AddChild(Tree);
            Tree.Position += new Vector2(Radius, 0);
		}
        
	}
}
