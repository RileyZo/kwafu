using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class MigrateManager : Node2D
	{
		[Export] public PackedScene MigrateTreeScene;

		public float SurfaceHeight;

		public void SpawnTree()
		{
			var tree = MigrateTreeScene.Instantiate<MigrateTree>();
			AddChild(tree);
			tree.CurrentState = MigrateTree.State.Alive;
			tree.Init(SurfaceHeight);
		}
	}
}
