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

		public event Action<double, Vector2> UpdateMigrateTreeEvent;

		private List<MigrateTree> _migrateTrees = [];

		public void SpawnMigrateTree()
		{
			var tree = MigrateTreeScene.Instantiate<MigrateTree>();
			UpdateMigrateTreeEvent += tree.UpdateState;
			AddChild(tree);
			tree.ApplySurfaceHeight(SurfaceHeight);
		}

        public void TriggerUpdate(double delta, Vector2 lightDirection)
        {
            UpdateMigrateTreeEvent?.Invoke(delta, lightDirection);
        }
    }
}
