using Godot;
using SunriseSunset;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class MigrateManager : Node2D
	{
		[Export] public PackedScene MigrateTreeScene;
		[Export] public float SurfaceHeight;

		public float SunriseLineAngle
		{
			get => _sunriseLineAngle;
			set
			{
				_sunriseLineAngle = value;
				_sunsetLineAngle = value - Mathf.Pi;
			}
		}
		private float _sunriseLineAngle;
		private float _sunsetLineAngle;

		private List<MigrateTree> _migrateTrees = [];

		// 生长计时器超时时增加所有树的年龄
		public void UpdateAllTreesAge()
		{
			foreach (var tree in _migrateTrees)
			{
				tree.Grow();
			}
		}

		// 检查树是否进入死亡状态
		public void CheckTreesDeath()
		{
			foreach (var tree in _migrateTrees)
			{
				if (tree.Longitude >= _sunriseLineAngle && tree.Longitude <= _sunsetLineAngle)
				{
					tree.Die();
				}
			}
		}

		// 生成树
		public void GenerateTrees(int count)
		{
			for (int i = 0; i < count; i++)
			{
				var tree = MigrateTreeScene.Instantiate<MigrateTree>();
                //tree.Longitude = GD.Randf() * Mathf.Pi * 2;
				tree.ApplySurfaceHeight(SurfaceHeight);
                AddChild(tree);
                _migrateTrees.Add(tree);
            }
        }

        public override void _Ready()
        {
			GenerateTrees(1);
        }

        public override void _PhysicsProcess(double delta)
        {
			CheckTreesDeath();
        }
	}
}
