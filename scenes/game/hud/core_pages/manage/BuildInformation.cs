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
		[Export] public RichTextLabel BuildBasics;
		[Export] public RichTextLabel BuildUpgrade;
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

			_Build.DemolishBuildBuilding();
		}
		public void WriteNodeInformation(Build build)
		{
			_Build = build;
			BuildIcon.Texture = _Build.DefinitionsBuilding.Icon;
			if(_Build.Upgrade && _Build.Level==0){BuildName.Text = _Build.DefinitionsBuilding.Name + "(建设中)";}
			else if (_Build.Upgrade){BuildName.Text = _Build.DefinitionsBuilding.Name + "(升级中)";}
			else{BuildName.Text = _Build.DefinitionsBuilding.Name;}
			
			BuildBasics.Text = BasicsTextSynthesize(_Build);
			BuildUpgrade.Text = UpgradeTextSynthesize(_Build);

			if(build.Upgrade){BuildButtonUpgrade.Disabled = true;BuildButtonDemolish.Disabled = true;}
			DemolishTrue = false;
			BuildButtonDemolish.Text = "拆除";

			if(build.Level==build.DefinitionsBuilding.MaxLevel){BuildButtonUpgrade.Disabled = true;}
			if(build.DataBuilding != null)
			{
				Definitions.Building building = GD.Load<Definitions.Building>(build.DataBuilding.ResourcePath);
				if(building is AccessPoint){BuildButtonDemolish.Disabled = true;}
			}
			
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
			Basicstext += "	"+build.DefinitionsBuilding.ExtraDescription +"\n";
			Basicstext += "	最高 "+ build.DefinitionsBuilding.MaxLevel +" 级\n";
			return Basicstext;
		}
		public string UpgradeTextSynthesize(Build build)
		{
			if(build.Level==build.DefinitionsBuilding.MaxLevel){BuildButtonUpgrade.Disabled = true;return "	建筑已最高级";}
			var region = _regionService.CurrentRegion;
			var goods = region.Goods;
			Dictionary<Good, int> regionGoods = _regionService.CurrentRegion.Goods;
			AllowUpgrade = true;
			BuildButtonDemolish.Disabled = false;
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
			BuildButtonUpgrade.Disabled = !AllowUpgrade;
			return Upgradetext;
			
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
