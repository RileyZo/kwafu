using Godot;

namespace SunriseSunset
{
    public partial class AboutPageController : Control
    {
        [Export] private Button BackButton;

        public override void _Ready()
        {
            if (BackButton != null)
                BackButton.Pressed += OnBackPressed;
        }

        private void OnBackPressed()
        {
            
            var tabContainer = GetParent() as TabContainer;
            if (tabContainer != null)
                tabContainer.CurrentTab = 0;
        }
    }
}