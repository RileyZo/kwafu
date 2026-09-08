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
                if (tree == null || !IsInstanceValid(tree)) continue;
                
                // 计算树相对于光照的角度
                float treeAngle = tree.Longitude + rotationAngle;
                var treeDirection = Vector2.FromAngle((float)treeAngle);
                var dotProduct = treeDirection.Normalized().Dot(lightDirection.Normalized());
                
                // 如果点积小于0，说明树在背光面（阴影侧），应该死亡
                tree.IsAlive = dotProduct > 0;
				tree.DotProduct = dotProduct;
				tree.IsAngle = treeDirection.AngleTo(lightDirection);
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
                if (tree == null) continue;
                
                tree.Longitude = random.NextSingle() * (float)(Math.PI * 2);
                tree.ApplySurfaceHeight(SurfaceHeight);
                tree.ResetState();
                
                _migrateTrees.Add(tree);
                AddChild(tree);
            }
        }

        /// <summary>
        /// 清除所有树
        /// </summary>
        public void ClearTrees()
        {
            foreach (var tree in _migrateTrees)
            {
                if (tree != null && IsInstanceValid(tree))
                {
                    tree.QueueFree();
                }
            }
            _migrateTrees.Clear();
        }

        // 初始时自动生成树
        public override void _Ready()
        {
            GenerateTrees(AutoGenerateCount);
        }

        // 在退出时清理
        public override void _ExitTree()
        {
            ClearTrees();
        }
    }
}