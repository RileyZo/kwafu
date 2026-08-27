using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class TreeManagement : PanelContainer
	{
		[Export] private PackedScene TreeScene;

		[Export(PropertyHint.Range, "0,1,0.01")]
		private float SpawnYRatio = 0.5f;
		[Export] private float HorizontalMargin = 0f;

		private readonly Dictionary<int, Tree> _treesByRegionId = new();

		public override void _Ready()
		{
			Resized += OnPanelResized;
			CallDeferred(MethodName.OnPanelResized);
		}

		public Tree SpawnTree(MigrationRegion region)
		{
			if (_treesByRegionId.TryGetValue(region.Id, out var existingTree))
			{
				return existingTree;
			}

			var tree = TreeScene.Instantiate<Tree>();
			AddChild(tree);

			GetMovementBounds(out float minX, out float maxX, out float spawnY);

			tree.Position = new Vector2(maxX, spawnY);
			tree.SetBounds(minX, maxX);
			tree.BindRegion(region);

			_treesByRegionId[region.Id] = tree;

			return tree;
		}

		public Tree GetTreeByRegionId(int regionId)
		{
			_treesByRegionId.TryGetValue(regionId, out var tree);
			return tree;
		}

		public void RemoveTreeByRegionId(int regionId)
		{
			_treesByRegionId.Remove(regionId, out var tree);
			tree.QueueFree();
		}

		private void OnPanelResized()
		{
			GetMovementBounds(out float minX, out float maxX, out float spawnY);

			foreach (var pair in _treesByRegionId)
			{
				Tree tree = pair.Value;
				tree.SetBounds(minX, maxX);
				tree.Position = new Vector2(Mathf.Clamp(tree.Position.X, minX, maxX), spawnY);
			}
		}

		private void GetMovementBounds(out float minX, out float maxX, out float spawnY)
		{
			minX = -HorizontalMargin;
			maxX = Size.X + HorizontalMargin;
			spawnY = Size.Y * SpawnYRatio;
		}

		public override void _Draw()
		{
			float yPos = Size.Y * 0.5f;
			DrawLine(new Vector2(0, yPos), new Vector2(Size.X, yPos), Colors.White, 1.0f);
		}
	}
}