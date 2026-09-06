using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class BuildingInfo : PanelContainer
	{
		[Export] private TextureRect Icon;
		[Export] private Label NameLabel;
		[Export] private Label DescriptionLabel;

		public void ShowBuildingInfo(Building building)
        {
            Icon.Texture = building.Icon;
            NameLabel.Text = building.Name;
            DescriptionLabel.Text = building.ExtraDescription;
        }
    }
}
