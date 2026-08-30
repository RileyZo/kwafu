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
		[Export] private ProgressBar ResearchProgress;
		[Export] private Label StationLabel;
		[Export] private VBoxContainer ResultContainer;

		private Technology _currentShowTechnolgy = null;

		public void OnTechnologyNodeSelected(Technology technology)
		{
            _currentShowTechnolgy = technology;
            _currentShowTechnolgy.OnStateChanged += ShowTechnologyData;
            _currentShowTechnolgy.OnDeliverySuccessed += ShowTechnologyData;

			ShowTechnologyData();

            Show();
		}

		public void OnSelectCanceled()
		{
			if (_currentShowTechnolgy != null)
			{
                _currentShowTechnolgy.OnStateChanged -= ShowTechnologyData;
                _currentShowTechnolgy.OnDeliverySuccessed -= ShowTechnologyData;
                _currentShowTechnolgy = null;
            }

			Hide();
		}

        private void ShowTechnologyData()
        {
            NameLabel.Text = _currentShowTechnolgy.Name;
            ShowTechnolgyMaterials();
            ResearchProgress.Value = _currentShowTechnolgy.UnlockProgress;
            StationLabel.Text = _currentShowTechnolgy.StationNeeded.Name;
            ShowTchnologyResults();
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
