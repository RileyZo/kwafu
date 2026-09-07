using System.Linq;
using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Data;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class BuildInformation : VBoxContainer
	{
		[Signal] public delegate void OpenTechnologyPageEventHandler(Technology technology);

		[Export] public TextureRect BuildIcon;
		[Export] public Label BuildName;
		[Export] public TabContainer ProductionTab;
		[Export] public VBoxContainer Production;
		[Export] public ProgressBar ProductionBar;
		[Export] public RichTextLabel BuildProduction;
		[Export] public RichTextLabel BuildBasics;
		[Export] public VBoxContainer Demolish;
		[Export] public RichTextLabel BuildDemolish;
		[Export] public RichTextLabel BuildExtra;
		[Export] public Button ProductionButton;
		[Export] public Button ResearchButton;
		[Export] public Button BuildButtonDemolish;
		private RegionsService _regionService;
		private bool DemolishTrue = false; // 拆除确认锁
		private bool SyncProduction = false; // 是否需要同步生产进度
		private Build _Build;
        public override void _EnterTree()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
        }

        public override void _Process(double delta)
        {
            base._Process(delta);
			if (_Build != null && SyncProduction)
			{
				ProductionBar.Value = _Build.GetProductionTime()*ProductionBar.MaxValue;
			}
        }
		public void OnProductionButton()
		{
			_Build.ChangedWorking();
			if (_Build.TryWork)
			{
				ProductionButton.Text = "已启用生产";
			}
			else
			{
				ProductionButton.Text = "已暂停生产";
			}
		}
		public void OnResearchButton()
		{
			EmitSignal(SignalName.OpenTechnologyPage, _Build.CurrentTechnology);
		}

		public void DemolishButtonBuilding()
		{
			if(!DemolishTrue){DemolishTrue = true;BuildButtonDemolish.Text = "确定";return;}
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
			if(!_Build.Function){BuildName.Text = _Build.DefinitionsBuilding.Name + "(建设中)";BuildButtonDemolish.Disabled = true;ProductionButton.Disabled = true;ResearchButton.Disabled = true;}
			else{BuildName.Text = _Build.DefinitionsBuilding.Name;BuildButtonDemolish.Disabled = false;ProductionButton.Disabled = false;ResearchButton.Disabled = false;}
			if (_Build.TryWork){ProductionButton.Text = "已启用生产";}
			else{ProductionButton.Text = "已暂停生产";}

			Demolish.Visible = true;
			SyncProduction = false;

			switch (build.DefinitionsBuilding)
			{
				case ProductionBuilding productionBuilding:
					ProductionTab.CurrentTab = 1;
					SyncProduction = true;
					BuildProduction.Text = ProductionTextSynthesize(_Build);
					break;
				case ResearchBuilding researchBuilding:
					ProductionTab.CurrentTab = 2;
					break;
				case LivingBuilding livingBuilding:
					ProductionTab.CurrentTab = 3;
					break;
				case WarehouseBuilding warehouseBuilding:
					ProductionTab.CurrentTab = 3;
					break;
				case AccessPoint accessPoint:
					ProductionTab.CurrentTab = 3;
					Demolish.Visible = false;
					break;
				default:
					ProductionTab.CurrentTab = 0;
					break;
			}
			BuildBasics.Text = BasicsTextSynthesize(_Build);
			BuildDemolish.Text = DemolishTextSynthesize(_Build);
			BuildExtra.Text = ExtraTextSynthesize(_Build);

			DemolishTrue = false; // 上锁
			BuildButtonDemolish.Text = "拆除";
			
			if(build.DefinitionsBuilding is LivingBuilding _livingBuilding)
			{
				float result = 0;
				foreach(var (_k,_v) in build.DefinitionsBuilding?.BonusCalculators)
				{
					result += _k.CalculateBonus(build._region,build.NeighborBuild.Select(build => build.DefinitionsBuilding).ToArray()) * _v;
				}
				result = (int)Mathf.Lerp(_livingBuilding.BaseResidence, _livingBuilding.MaxResidence, result);
				if (build._region.MaxPopulation - result < build._region.UsedPopulation)
				{
					BuildButtonDemolish.Disabled = true;
					BuildButtonDemolish.Text = "人口占用";
				}
			}
		}
		public string ProductionTextSynthesize(Build build) // 生产配方的文本合成
		{
			if (build.DefinitionsBuilding is ProductionBuilding productionBuilding)
			{
				var region = _regionService.CurrentRegion;
				var goods = region.Goods;
				Dictionary<Good, int> regionGoods = _regionService.CurrentRegion.Goods;
				string Productiontext = "";
            	Productiontext += "投入：\n";
				foreach (var (k,v) in productionBuilding.InputMatters)
				{
					Productiontext += "	" + k.Name + " ";
					Productiontext += v + "\n";
				}
				Productiontext += "产出：\n";
				foreach (var (k,v) in productionBuilding.OutputMatters)
				{
					Productiontext += "	" + k.Name + " ";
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
			Demolishtext += "拆除返还：\n";
			foreach (var (k,v) in build.DefinitionsBuilding.Materials)
			{
				Demolishtext += "	" + k.Name + " ";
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
