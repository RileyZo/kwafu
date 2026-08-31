using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class TreeLineDrawer : Node2D
	{
		private float _lineY = 0f;
        private float _lineWidth = 0f;
		private SubViewport _viewport;
		public override void _Ready()
		{
			_viewport = GetParent<SubViewport>();
			_viewport.SizeChanged += OnViewportSizeChanged;
			CallDeferred(nameof(OnViewportSizeChanged));
		}

		private void OnViewportSizeChanged()
		{
			// 在视口中间画线
			_lineY = _viewport.Size.Y * 0.5f;
			_lineWidth = _viewport.Size.X;
			QueueRedraw();
		}

		public override void _Draw()
		{
			DrawLine(new Vector2(0, _lineY), new Vector2(_lineWidth, _lineY), Colors.White, 1.0f);
		}
	}
}
