using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Hud : Control, IServicesContainer
	{
		[Signal] public delegate void StarMapInputEventHandler(InputEvent @event);

		[Export] public TabContainer PageConatiner;

        [Export] public Array<Node> Services { get; set; }
		
		[Export] private Control  ManagePanelScene;
		[Export] private Control  RegionInfoScene;

        public enum Page
		{
			StarMap = 0,
			Explore = 1,
			ManagePanel = 2,
			Migration = 3,
		}
		public override void _Ready()
		{
			ManagePanelScene.VisibilityChanged += OnTargetVisibilityChanged;
            RegionInfoScene.Visible = ManagePanelScene.Visible;
		}

		private void OnTargetVisibilityChanged()
		{
			RegionInfoScene.Visible = ManagePanelScene.Visible;
		}

		public void SwitchPageTo(int pageIndex)
		{
			PageConatiner.CurrentTab = pageIndex;
		}

        public override void _GuiInput(InputEvent @event)
        {
			if ((Page)PageConatiner?.CurrentTab == Page.StarMap)
				EmitSignal(SignalName.StarMapInput, @event);
        }

		public void OnNoticeShown(NoticeWindow window)
        {
			AddChild(window);
        }
    }
}
