using Godot;
using System;

namespace SunriseSunset
{
    public partial class SaveItem : Control
    {
        [Export] public Button Button;
        [Export] private Label SavedTimeLabel;
        [Export] private Label SaveTypeLabel;
        [Export] private Label GameVersionLabel;

        public void ApplyLabel(string savedTime, string gameVersion, string saveType)
        {
            SavedTimeLabel.Text = savedTime;
            GameVersionLabel.Text = gameVersion;
            SaveTypeLabel.Text = saveType;
        }
    }
}
