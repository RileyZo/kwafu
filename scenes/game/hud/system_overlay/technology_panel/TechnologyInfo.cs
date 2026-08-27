using Godot;
using Godot.Collections;
using SunriseRunset;
using SunriseSunset;
using SunriseSunset.Definitions;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class TechnologyInfo : PanelContainer
	{
		[Export] private Label NameLabel;
		[Export] private MaterialsList MaterialsList;
		[Export] private Label StationLabel;
		[Export] private VBoxContainer ResultContainer;

		public void ShowTechnologyData(Technology technology)
		{
			Show();
			NameLabel.Text = technology.Name;
			MaterialsList.Apply(technology.ResearchMaterials);
			StationLabel.Text = technology.StationNeeded.Name;
			ApplyResult(technology.UnlockBuildings);
		}

		private void ApplyResult(Array<Building> buildings)
		{
			foreach (Node child in ResultContainer.GetChildren()) child.QueueFree();
			foreach (Building building in buildings)
			{
				Label label = new Label();
				ResultContainer.AddChild(label);
				label.Text = building.Name;
			}
		}	
	}
}
