using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildingGraph : Control
	{
		[Signal]public delegate void FocusChangeToRegionsManagerEventHandler(Build _build,Road _road,int _focusStatus);
		[Signal]public delegate void UpdateInfoEventHandler();
		[Export]public MouseDragComponent MouseDragComponent;
		[Export]public WheelZoomComponent WheelZoomComponent;
		private BuildAndRoadManager BuildAndRoadManagerNode;
		private ScrollContainer _ScrollContainer;
		private BuildPool _BuildPool;
		private RoadPool _RoadPool;
		private Vector2 MouseOffset = Vector2.Zero;
		private Vector2 _ScrollContainerHV = Vector2.Zero;
		private Build _Build;
		private Road _Road;
		private float UDMargin = 400;
		private float LRMargin = 800;
		public bool DiscoverStartingPoint = false;
		public MigrationRegion _region;
		public override void _Ready()
		{
			_ScrollContainer = GetNode<ScrollContainer>("ScrollContainer");
			BuildAndRoadManagerNode = GetNode<BuildAndRoadManager>("ScrollContainer/BuildAndRoadManager");
			_BuildPool = GetNode<BuildPool>("ScrollContainer/BuildAndRoadManager/BuildPool");
			_RoadPool = GetNode<RoadPool>("ScrollContainer/BuildAndRoadManager/RoadPool");

			//CallDeferred(nameof(CreateBuildGraph),20);
		}
		public void CreateBuildGraph(int _BuildNumb) // 新建_BuildNumb个节点的建造节点图
		{
			BuildAndRoadManagerNode.CreateBuildGraph(_BuildNumb);
		}
		public void SetBuildGraph(string json) // 载入指定的建造节点图
		{
			BuildAndRoadManagerNode.SetBuildGraph(json);
		}
		public void UpdateAreaInformation()
		{
			BuildAndRoadManagerNode.UpdateAreaInformation(_region);
		}
		public void FocusChangeToBuild(Build build) // 更改伪焦点
		{
			_Build?.SetFocus(false);
			_Road?.SetFocus(false);
			_Road = null;
			_Build = build;
			_Build.SetFocus(true);
			BuildAndRoadManagerNode.FocusChange(_Build,_Road,1);
			EmitSignal(SignalName.FocusChangeToRegionsManager,_Build,_Road,1); // 0无选中，1建造节点，2路径
		}
		public void FocusChangeToRoad(Road road) // 更改伪焦点
		{
			_Build?.SetFocus(false);
			_Road?.SetFocus(false);
			_Build = null;
			_Road = road;
			_Road.SetFocus(true);
			BuildAndRoadManagerNode.FocusChange(_Build,_Road,2);
			EmitSignal(SignalName.FocusChangeToRegionsManager,_Build,_Road,2); // 0无选中，1建造节点，2路径
		}
		public void _UpdateInfo()
		{
			EmitSignal(SignalName.UpdateInfo);
		}
		public void _DiscoverStartingPoint()
		{
			DiscoverStartingPoint = true;
		}
		public bool AskDiscoverStartingPoint()
		{
			return DiscoverStartingPoint;
		}
		public void SetScrollContainerMaxHV(Vector2 Vec,Vector2 offset)
		{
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
		public void OnGuiInput(InputEvent evt)
		{
			if (evt is InputEventMouseButton mb)
		    {
		        if (mb.Pressed && mb.ButtonIndex == MouseButton.Left)
		        {
					_Build = null;
					_Road = null;
					EmitSignal(SignalName.FocusChangeToRegionsManager,_Build,_Road,0);
		        }
		    }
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
