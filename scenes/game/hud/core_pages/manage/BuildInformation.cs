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
		[Export] public VBoxContainer Upgrade;
		[Export] public RichTextLabel BuildUpgrade;
		[Export] public VBoxContainer Demolish;
		[Export] public RichTextLabel BuildDemolish;
		[Export] public RichTextLabel BuildExtra;
		[Export] public Button BuildButtonUpgrade;
		[Export] public Button BuildButtonDemolish;
		private RegionsService _regionService;
		private bool AllowUpgrade = false; // 满足所有条件才允许升级
		private bool DemolishTrue = false; // 拆除确认锁
		private Build _Build;
        public override void _EnterTree()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
        }
		public void UpgradeButtonBuilding()
		{
			var region = _regionService.CurrentRegion;
			var goods = region.Goods;
			Dictionary<Good, int> regionGoods = _regionService.CurrentRegion.Goods;
			foreach (var (k,v) in _Build.DefinitionsBuilding.Materials) // 物资
			{
				_regionService.CurrentRegion.TryRemoveGood(k,v);
			}
			_Build.UpgradeBuildBuilding();
		}
		public void DemolishButtonBuilding()
		{
			if(!DemolishTrue){DemolishTrue = true;BuildButtonDemolish.Text = "确定";return;}
			var region = _regionService.CurrentRegion;
			var goods = region.Goods;
			Dictionary<Good, int> regionGoods = _regionService.CurrentRegion.Goods;
			foreach (var (k,v) in _Build.DefinitionsBuilding.Materials) // 物资
			{
				_regionService.CurrentRegion.AddGood(k,v/2*_Build.Level);
			}
			
			_Build.DemolishBuildBuilding();
		}
		public void WriteNodeInformation(Build build)
		{
			_Build = build;
			BuildIcon.Texture = _Build.DefinitionsBuilding.Icon;
			if(_Build.Upgrade && _Build.Level==0){BuildName.Text = _Build.DefinitionsBuilding.Name + "(建设中)";}
			else if (_Build.Upgrade){BuildName.Text = _Build.DefinitionsBuilding.Name + "(升级中)";}
			else{BuildName.Text = _Build.DefinitionsBuilding.Name;}

			BuildButtonDemolish.Disabled = false;
			AllowUpgrade = true;
			Production.Visible = true;
			Upgrade.Visible = true;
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
			BuildBasics.Text = BasicsTextSynthesize(_Build);
			BuildUpgrade.Text = UpgradeTextSynthesize(_Build);
			BuildExtra.Text = ExtraTextSynthesize(_Build);
			
			BuildButtonUpgrade.Disabled = !AllowUpgrade;

			if(build.Upgrade){BuildButtonUpgrade.Disabled = true;BuildButtonDemolish.Disabled = true;}
			DemolishTrue = false; // 上锁
			BuildButtonDemolish.Text = "拆除";

			if(build.Level==build.DefinitionsBuilding.MaxLevel){Upgrade.Visible = false;}
			if(build.DefinitionsBuilding != null)
			{
				Definitions.Building building = GD.Load<Definitions.Building>(build.DefinitionsBuilding.ResourcePath);
				if(building is AccessPoint)
				{
					Production.Visible = false;
					Upgrade.Visible = false;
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
			Basicstext += "基础信息：\n";
			if (build.Level == 0)
			{
				Basicstext += "	等级：\n";
			}
			else
			{
				Basicstext += "	等级："+ build.Level +"\n";
			}
			Basicstext += "	功能："+ build.DefinitionsBuilding.Description +"\n\n";
			return Basicstext;
		}
		public string UpgradeTextSynthesize(Build build)
		{
			if(build.Level==build.DefinitionsBuilding.MaxLevel){BuildButtonUpgrade.Disabled = true;return "	建筑已最高级";}
			var region = _regionService.CurrentRegion;
			var goods = region.Goods;
			Dictionary<Good, int> regionGoods = _regionService.CurrentRegion.Goods;
			string Upgradetext = "";
			Upgradetext += "升级所需：\n";
			foreach (var (k,v) in build.DefinitionsBuilding.Materials) // 物资
			{
				if(regionGoods.TryGetValue(k, out int count))
				{
					if(count>v)
					{
						Upgradetext += TextColor(true);
					}
					else 
					{
						AllowUpgrade = false;
						Upgradetext += TextColor(false);
					}
				}
				else
				{
					AllowUpgrade = false;
					Upgradetext += TextColor(false);
				}
				Upgradetext += k.Name + " ";
				Upgradetext += v + "\n";
			}
			Upgradetext += "\n";
			return Upgradetext;
			
		}
		public string DemolishTextSynthesize(Build build)
		{
			string Demolishtext = "";
			foreach (var (k,v) in build.DefinitionsBuilding.Materials)
			{
				Demolishtext += k.Name + " ";
				Demolishtext += v/2*build.Level + "\n";
			}
			return Demolishtext;
		}
		public string ExtraTextSynthesize(Build build)
		{
			string Extratext = "";
			Extratext += "	"+build.DefinitionsBuilding.ExtraDescription +"\n";
			Extratext += "	最高 "+ build.DefinitionsBuilding.MaxLevel +" 级\n";
			return Extratext;
		}

		private string TextColor(bool _Condition)
		{
			if (_Condition)
			{
				return "[color=green] - [/color]";
			}
			else
			{
				return "[color=red] - [/color]";
			}
		}
	}
}
