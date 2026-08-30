using Godot;
using Godot.Collections;
using SunriseRunset;
using SunriseSunset;
using SunriseSunset.Definitions;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
	public partial class TechnologyInfo : PanelContainer
	{
		[Export] private Label NameLabel;
		[Export] private MaterialsList MaterialsList;
		[Export] private Label StationLabel;
		[Export] private VBoxContainer ResultContainer;

		private Technology _currentShowTechnolgy = null;

        public override void _EnterTree()
        {
			VisibilityChanged += () =>
			{
				if (IsVisibleInTree() || _currentShowTechnolgy != null)
				{
					_currentShowTechnolgy.OnStateChanged += ShowTechnolgyMaterials;
					_currentShowTechnolgy.OnDeliverySuccessed += ShowTechnolgyMaterials;
				}
				else
				{
					_currentShowTechnolgy.OnStateChanged -= ShowTechnolgyMaterials;
					_currentShowTechnolgy.OnDeliverySuccessed -= ShowTechnolgyMaterials;
					_currentShowTechnolgy = null;
				}
			};
        }

		public void ShowTechnologyData(Technology technology)
		{
			_currentShowTechnolgy = technology;
			NameLabel.Text = technology.Name;
			ShowTechnolgyMaterials();
			StationLabel.Text = technology.StationNeeded.Name;
			ShowTchnologyResults();
            Show();
        }

		private void ShowTechnolgyMaterials()
		{
            if (_currentShowTechnolgy.State == Technology.LockState.Unlocking)
            {
                MaterialsList.ShowDeliveryProgresses(_currentShowTechnolgy.ResearchMaterials, _currentShowTechnolgy.UndeliveredMaterials);
            }
            else
            {
                MaterialsList.ShowGoodsAndCount(_currentShowTechnolgy.ResearchMaterials);
            }
        }

		private void ShowTchnologyResults()
		{
			foreach (Node child in ResultContainer.GetChildren()) child.QueueFree();
			foreach (Building building in _currentShowTechnolgy.UnlockBuildings)
			{
				Label label = new Label();
				ResultContainer.AddChild(label);
				label.Text = building.Name;
			}
		}	
	}
}
