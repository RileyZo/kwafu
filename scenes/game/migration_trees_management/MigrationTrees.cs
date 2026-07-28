using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class MigrationTrees : Node2D
	{	
		[Export] public CelestialBody CelestialBody;
		[Export] public Sprite2D Sun;
		private Sprite2D _Planet;
		private int Tree_ID = 1; // 编号
		private float _Radius; // 行星半径
		private float _SunAndPlanetDistance; // 日地距离
		private float _TreesQuantity;
		PackedScene TreeScene = ResourceLoader.Load<PackedScene>("res://scenes/game/migration_trees_management/tree.tscn");
		public override void _Ready()
		{
			_Planet = GetParent() as Sprite2D;
			_Radius = _Planet.Texture.GetWidth()*0.5f;
		} 
		private void ReadyAddTree() //本来该在_Ready()完成，但是CelestialBody初始化较慢，会导致CelestialBody._PlanetRotation取不到值
		{
			_SunAndPlanetDistance = Sun.GlobalPosition.DistanceTo(_Planet.GlobalPosition);
			_TreesQuantity = CelestialBody.TreesQuantity;  
			for(int i=0; i<_TreesQuantity; i++){AddTree(2 * Mathf.Pi/_TreesQuantity*i);}
		}
		private void AddTree(float TreeAngle) // 生成迁徙树
		{
			Tree Tree = TreeScene.Instantiate<Tree>();
            AddChild(Tree);
			Tree.Position = Vector2.Right.Rotated(TreeAngle) * _Radius; // 距离
			Tree.Rotation = Vector2.Right.Rotated(TreeAngle).Angle() + Mathf.Pi / 2f; // 方向
			Tree.SetTree(Tree_ID++,CelestialBody._PlanetRotation,_Radius,_SunAndPlanetDistance,Sun.GlobalPosition,TreeAngle); // 编号，行星速度，行星半径，日地距离，太阳坐标，起始角度
		}
        
	}
}
