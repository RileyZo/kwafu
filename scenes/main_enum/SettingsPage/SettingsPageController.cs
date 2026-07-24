using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class SettingsPageController : Control
	{
		[Export] private OptionButton DisplayModeOptionButton;

    public override void _Ready()
    {
        SetupOptions();
        RefreshCurrentMode();
        DisplayModeOptionButton.ItemSelected += OnDisplayModeSelected;
    }

    private void SetupOptions()
    {
        DisplayModeOptionButton.Clear();
        DisplayModeOptionButton.AddItem("窗口", 0);
        DisplayModeOptionButton.AddItem("全屏", 1);
    }

    private void RefreshCurrentMode()
    {
        var mode = DisplayServer.WindowGetMode();

        if (mode == DisplayServer.WindowMode.Fullscreen)
        {
            DisplayModeOptionButton.Select(1);
        }
        else
        {
            DisplayModeOptionButton.Select(0);
        }
    }

    private void OnDisplayModeSelected(long index)
    {
        if (index == 0)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
        }
        else if (index == 1)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
        }
	}
	}
}
