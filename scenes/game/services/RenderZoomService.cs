using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class RenderZoomService : Node
	{
		[Signal] public delegate void ZoomChangedEventHandler(float newZoom);
		[Signal] public delegate void ZoomUpdatedEventHandler();

		public float Zoom
		{
			get => _zoom;
			set
			{
				_zoom = value;
				EmitSignal(SignalName.ZoomChanged, value);
				EmitSignal(SignalName.ZoomUpdated);
			}
		}
		private float _zoom = 1.0f;

		public void OnCameraZoomChanged(Vector2 zoom) => Zoom = zoom.X;
	}
}
