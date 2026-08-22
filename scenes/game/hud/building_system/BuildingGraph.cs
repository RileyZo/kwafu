using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildingGraph : Control
	{
		[Export]public MouseDragComponent MouseDragComponent;
		[Export]public WheelZoomComponent WheelZoomComponent;
		[Export]public int BuildNumb = 20; // 想要生成的建造节点总数
		private BuildAndRoadManager BuildAndRoadManagerNode;
		private ScrollContainer _ScrollContainer;
		private BuildPool _BuildPool;
		private RoadPool _RoadPool;
		private Vector2 MouseOffset = Vector2.Zero;
		private Vector2 _ScrollContainerHV = Vector2.Zero;
		private float UDMargin = 400;
		private float LRMargin = 800;
		public override void _Ready()
		{
			_ScrollContainer = GetNode<ScrollContainer>("ScrollContainer");
			BuildAndRoadManagerNode = GetNode<BuildAndRoadManager>("ScrollContainer/BuildAndRoadManager");
			_BuildPool = GetNode<BuildPool>("ScrollContainer/BuildAndRoadManager/BuildPool");
			_RoadPool = GetNode<RoadPool>("ScrollContainer/BuildAndRoadManager/RoadPool");

			CallDeferred(nameof(CreateBuildGraph));
			//_ScrollContainer.ScrollHorizontal = 2000-960;
			//_ScrollContainer.ScrollVertical = 4000-800;
		}
		public void CreateBuildGraph()
		{
			BuildAndRoadManagerNode.CreateBuildGraph(BuildNumb);
		}
		public void SetBuildGraph(string json)
		{
			BuildAndRoadManagerNode.SetBuildGraph(json);
		}
		public void SetScrollContainerMaxHV(Vector2 Vec,Vector2 offset)
		{
			GD.Print(Vec);
			GD.Print(offset);
			BuildAndRoadManagerNode.CustomMinimumSize = Vec + new Vector2(LRMargin*2,UDMargin*2);
			if(BuildAndRoadManagerNode.CustomMinimumSize.X<Position.X)
				{BuildAndRoadManagerNode.CustomMinimumSize=new Vector2(Position.X,BuildAndRoadManagerNode.CustomMinimumSize.Y);}
			if(BuildAndRoadManagerNode.CustomMinimumSize.Y<Position.Y)
				{BuildAndRoadManagerNode.CustomMinimumSize=new Vector2(BuildAndRoadManagerNode.CustomMinimumSize.X,Position.Y);}
			BuildAndRoadManagerNode.RefactorBuildPositon(offset+new Vector2(LRMargin,UDMargin));
			_ScrollContainer.ScrollHorizontal = (int)(BuildAndRoadManagerNode.CustomMinimumSize.X/2 - Size.X/2);
			_ScrollContainer.ScrollVertical = (int)(BuildAndRoadManagerNode.CustomMinimumSize.Y/2 -Size.Y/2);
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
