using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class StartPointInformation : VBoxContainer
	{
		[Export] public TextureRect BuildIcon;
		[Export] public RichTextLabel BuildProduction;
		[Export] public ProgressBar ProductionBar;	
		[Export] public Button ProductionButton;
		[Export] public RichTextLabel BuildExtra;
		private RegionsService _regionService;
		private Build _Build;
        public override void _EnterTree()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
        }
		public override void _Process(double delta)
        {
            base._Process(delta);
			if (_Build != null)
			{
				ProductionBar.Value = _Build.GetProductionTime()*ProductionBar.MaxValue;
				if (_Build.Working)
				{
					ProductionButton.Text = "生产中";
					ProductionButton.Disabled = true;
				}
				else
				{
					ProductionButton.Text = "生产一次";
					ProductionButton.Disabled = false;
				}
			}
        }
		public void ProductionAgainButton()
		{
			_Build.ChangedWorking();
		}
		public void WriteNodeInformation(Build build)
		{
			_Build = build;
			BuildIcon.Texture = _Build.DefinitionsBuilding.Icon;
			BuildProduction.Text = ProductionTextSynthesize(_Build);
			BuildExtra.Text = ExtraTextSynthesize(_Build);

		}
		public string ProductionTextSynthesize(Build build) // 生产配方的文本合成
		{
			if (build.DefinitionsBuilding is AccessPoint accessPoint)
			{
				string Productiontext = "";
				Productiontext += "生产时长 "+ accessPoint.BaseTimeConsuming +"s：\n";
				Productiontext += "产出：\n";
				foreach (var (k,v) in accessPoint.OutputMatters)
				{
					Productiontext += k.Name + " ";
					Productiontext += v + "\n";
				}
				return Productiontext;
			}
			return "";
		}
		public string ExtraTextSynthesize(Build build)
		{
			string Extratext = "";
			Extratext += "	"+build.DefinitionsBuilding.ExtraDescription +"\n";
			return Extratext;
		}
	}
}
