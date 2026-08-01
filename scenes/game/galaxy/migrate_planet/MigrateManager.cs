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

        /// <summary>
        /// 更新树的光照状态
        /// </summary>
        /// <param name="lightDirection">光照角度</param>
        /// <param name="rotationAngle">自转角度</param>
        public void UpdateTreesLightState(Vector2 lightDirection, float rotationAngle)
		{
			foreach (var tree in _migrateTrees)
			{
				var dotProduct = Vector2.FromAngle((float)tree.Longitude + rotationAngle).Dot(lightDirection);
				tree.IsAlive = dotProduct < 0; // 如果点积小于0，说明树不在光照面上
            }
		}

		/// <summary>
		/// 随机生成迁徙树。
		/// </summary>
		/// <param name="count">生成数量</param>
		public void GenerateTrees(int count)
		{
			var random = new Random();
			for (int i = 0; i < count; i++)
			{
				var tree = MigrateTreeScene.Instantiate<MigrateTree>();
				tree.Longitude = random.NextSingle() * float.Pi + float.Pi / 2;
				tree.ApplySurfaceHeight(SurfaceHeight);
				_migrateTrees.Add(tree);
				AddChild(tree);
			}
        }

		// 初始时自动生成树
        public override void _Ready()
        {
			GenerateTrees(AutoGenerateCount);
        }
	}
}
