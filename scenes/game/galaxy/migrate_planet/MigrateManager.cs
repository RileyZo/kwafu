using Godot;
using SunriseSunset;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class MigrateManager : Node2D
	{
		[Export] public PackedScene MigrateTreeScene;
		[Export] public float SurfaceHeight;
		[Export] public int AutoGenerateCount;

		private List<MigrateTree> _migrateTrees = [];

		public void SpawnMigrateTree()
		{
			var tree = MigrateTreeScene.Instantiate<MigrateTree>();
			AddChild(tree);
			tree.ApplySurfaceHeight(SurfaceHeight);
		}
    }
}
