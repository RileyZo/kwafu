using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Hud : Control
	{
		[Signal] public delegate void StarMapInputEventHandler(InputEvent @event);

		[Export] public TabContainer PageConatiner;

		public enum Page
		{
			StarMap = 0,
			Explore = 1,
			ManagePanel = 2,
			Migration = 3,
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
	}
}
