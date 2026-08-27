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
		private Build _Build;
        public override void _EnterTree()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
        }
		public void WriteNodeInformation(Build build)
		{
			_Build = build;
			BuildIcon.Texture = _Build.DefinitionsBuilding.Icon;
			if(_Build.Function){BuildName.Text = _Build.DefinitionsBuilding.Name;}
			else{BuildName.Text = _Build.DefinitionsBuilding.Name + "(建设中)";}
			
			BuildBasics.Text = BasicsTextSynthesize(_Build);
			BuildUpgrade.Text = UpgradeTextSynthesize(_Build);
		}
		public string BasicsTextSynthesize(Build build)
		{
			string Basicstext = "";
			Basicstext += "基础信息：\n";
			Basicstext += "	等级："+ build.Level +"\n";
			Basicstext += "	功能："+ build.DefinitionsBuilding.Description +"\n\n";
			Basicstext += "	"+build.DefinitionsBuilding.ExtraDescription +"\n";
			Basicstext += "	最高 "+ build.DefinitionsBuilding.MaxLevel +" 级\n";
			return Basicstext;
		}
		public string UpgradeTextSynthesize(Build build)
		{
			if(build.Level==build.DefinitionsBuilding.MaxLevel)return "	建筑已最高级";
			var region = _regionService.CurrentRegion;
			var goods = region.Goods;
			Dictionary<Good, int> regionGoods = _regionService.CurrentRegion.Goods;
			AllowUpgrade = true;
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
