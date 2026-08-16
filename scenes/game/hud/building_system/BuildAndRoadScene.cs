using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildAndRoadScene : Control
	{
		[Export]public MouseDragComponent MouseDragComponent;
		[Export]public WheelZoomComponent WheelZoomComponent;
		[Export]public int BuildNumb = -1; // 想要生成的建造节点总数
		private BuildAndRoadManager BuildAndRoadManagerNode;
		private ScrollContainer _ScrollContainer;
		private Vector2 MouseOffset = Vector2.Zero;
		private Vector2 _ScrollContainerHV = Vector2.Zero;
		private Vector2 _InitialBuildNodePosition = new Vector2(2000-960,4000-800);
		public override void _Ready()
		{
			_ScrollContainer = GetNode<ScrollContainer>("ScrollContainer");
			BuildAndRoadManagerNode = GetNode<BuildAndRoadManager>("ScrollContainer/BuildAndRoadManager");
			CallDeferred(nameof(SetBuildNumbAndAdd));
			_ScrollContainer.ScrollHorizontal = 2000-960;
			_ScrollContainer.ScrollVertical = 4000-800;
		}
		public void SetBuildNumbAndAdd()
		{
            _ = BuildAndRoadManagerNode.CreateBuildAsync(BuildNumb, _InitialBuildNodePosition);
		}
		public override void _GuiInput(InputEvent @event)
		{
			MouseDragComponent.HandleInput(@event);
			WheelZoomComponent.HandleInput(@event);
		}
		public void MuseDragStart()               // 鼠标拖拽
		{
			_ScrollContainerHV = new Vector2(_ScrollContainer.ScrollHorizontal,_ScrollContainer.ScrollVertical);
		}
		public void MouseDragMove(Vector2 Offset) // 鼠标拖拽
		{
			MouseOffset = Offset;
			_ScrollContainer.ScrollHorizontal = (int)(_ScrollContainerHV-MouseOffset).X;
			_ScrollContainer.ScrollVertical = (int)(_ScrollContainerHV-MouseOffset).Y;
		}
		public void MuseDragEnd()                 // 鼠标拖拽
		{
			MouseOffset = Vector2.Zero;
		}
	}
}
