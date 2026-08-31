using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Data;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class BuildInformation : VBoxContainer
	{
		[Export] public TextureRect BuildIcon;
		[Export] public Label BuildName;
		[Export] public VBoxContainer Production;
		[Export] public ProgressBar ProductionBar;
		[Export] public RichTextLabel BuildProduction;
		[Export] public RichTextLabel BuildBasics;
		[Export] public VBoxContainer Demolish;
		[Export] public RichTextLabel BuildDemolish;
		[Export] public RichTextLabel BuildExtra;
		[Export] public Button BuildButtonDemolish;
		private RegionsService _regionService;
		private bool DemolishTrue = false; // 拆除确认锁
		private Build _Build;
        public override void _EnterTree()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
        }

		public void DemolishButtonBuilding()
		{
			if(!DemolishTrue){DemolishTrue = true;BuildButtonDemolish.Text = "确定";return;}
			var region = _regionService.CurrentRegion;
			var goods = region.Goods;
			Dictionary<Good, int> regionGoods = _regionService.CurrentRegion.Goods;
			foreach (var (k,v) in _Build.DefinitionsBuilding.Materials) // 物资
			{
				_regionService.CurrentRegion.AddGood(k,v/2);
			}
			
			_Build.DemolishBuildBuilding();
		}
		public void WriteNodeInformation(Build build)
		{
			_Build = build;
			BuildIcon.Texture = _Build.DefinitionsBuilding.Icon;
			if(!_Build.Function){BuildName.Text = _Build.DefinitionsBuilding.Name + "(建设中)";BuildButtonDemolish.Disabled = true;}
			else{BuildName.Text = _Build.DefinitionsBuilding.Name;BuildButtonDemolish.Disabled = false;}

			Production.Visible = true;
			Demolish.Visible = true;
			
			if (build.DefinitionsBuilding is ProductionBuilding productionBuilding)
			{
				Production.Visible = true;
				BuildProduction.Text = ProductionTextSynthesize(_Build);
			}
			else
			{
				Production.Visible = false;
			}
			if (build.DefinitionsBuilding is ResearchBuilding researchBuilding)
			{
				Production.Visible = true;
				BuildProduction.Text = ProductionTextSynthesize(_Build);
			}
			else
			{
				Production.Visible = false;
			}
			BuildBasics.Text = BasicsTextSynthesize(_Build);
			BuildExtra.Text = ExtraTextSynthesize(_Build);

			DemolishTrue = false; // 上锁
			BuildButtonDemolish.Text = "拆除";

			if(build.DefinitionsBuilding != null)
			{
				Definitions.Building building = GD.Load<Definitions.Building>(build.DefinitionsBuilding.ResourcePath);
				if(building is AccessPoint)
				{
					Production.Visible = false;
					Demolish.Visible = false;
				}
			}
		}
		public string ProductionTextSynthesize(Build build) // 生产配方的文本合成
		{
			if (build.DefinitionsBuilding is ProductionBuilding productionBuilding)
			{
				string Productiontext = "";
            	Productiontext += "投入：\n";
				foreach (var (k,v) in productionBuilding.InputMatters)
				{
					Productiontext += k.Name + " ";
					Productiontext += v + "\n";
				}
				Productiontext += "产出：\n";
				foreach (var (k,v) in productionBuilding.OutputMatters)
				{
					Productiontext += k.Name + " ";
					Productiontext += v + "\n";
				}
				return Productiontext;
			}
			return "";
		}
		public string BasicsTextSynthesize(Build build)
		{
			string Basicstext = "";
			Basicstext += "	功能："+ build.DefinitionsBuilding.Description +"\n\n";
			return Basicstext;
		}
		public string DemolishTextSynthesize(Build build)
		{
			string Demolishtext = "";
			foreach (var (k,v) in build.DefinitionsBuilding.Materials)
			{
				Demolishtext += k.Name + " ";
				Demolishtext += v/2 + "\n";
			}
			return Demolishtext;
		}
		public string ExtraTextSynthesize(Build build)
		{
			string Extratext = "";
			Extratext += "	"+build.DefinitionsBuilding.ExtraDescription +"\n";
			return Extratext;
		}
	}
}
