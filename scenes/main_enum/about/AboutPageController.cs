using Godot;

namespace SunriseSunset
{
    public partial class AboutPageController : Control
    {
        [Export] private Button BackButton;
        [Export] private PackedScene MainMenuScene;

        public override void _Ready()
        {
            if (BackButton != null)
            {
                BackButton.Pressed += OnBackPressed;
            }
        }

        private void OnBackPressed()
        {
            ChangeToScene(MainMenuScene);
        }

        private void ChangeToScene(PackedScene targetScene)
        {
            if (targetScene == null)
            {
                return;
            }

            GetTree().ChangeSceneToPacked(targetScene);
        }
    }
}