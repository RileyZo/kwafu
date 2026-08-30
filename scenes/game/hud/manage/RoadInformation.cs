using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class RoadInformation : VBoxContainer
	{
		[Export] public Label RoadName;
		[Export] public RichTextLabel RoadBasics;
		[Export] public Button BuildRoad;
		private RegionsService _regionService;
		private bool AllowBuildRoad = false; // 满足所有条件才允许修建
		private Road _Road;
		public override void _EnterTree()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
        }
		public void BuildRoadButtonBuilding()
		{
			var region = _regionService.CurrentRegion;
			var goods = region.Goods;
			Dictionary<Good, int> regionGoods = _regionService.CurrentRegion.Goods;
			_regionService.CurrentRegion.TryRemoveGood(_Road.RoadMaterial,_Road.Cost);
			_Road.BuildRoad();
		}
		public void WriteNodeInformation(Road road)
		{
			_Road = road;
			RoadName.Text = "道路";
			
			
			if(!road.AlreadyBuild) // 建造情况
			{
				RoadBasics.Text = BasicsTextSynthesize(_Road);
				BuildRoad.Text = "建造该路径";
				if(road.ISBuildIng) // 正在建造
				{
					BuildRoad.Disabled = true;
					BuildRoad.Text = "建造中";
				}
			}
			else
			{
				BuildRoad.Disabled = true;
				BuildRoad.Text = "已建造";
				RoadBasics.Text = "可以通行";
			}
			

		}
		public string BasicsTextSynthesize(Road road)
		{
			var region = _regionService.CurrentRegion;
			var goods = region.Goods;
			Dictionary<Good, int> regionGoods = _regionService.CurrentRegion.Goods;
			AllowBuildRoad = true;
			string BasicsText = "";

			BasicsText += "建造所需：\n";
			if(regionGoods.TryGetValue(road.RoadMaterial, out int count))
			{
				if(count>road.Cost)
				{
					BasicsText += TextColor(true);
				}
				else 
				{
					AllowBuildRoad = false;
					BasicsText += TextColor(false);
				}
			}
			else
			{
				AllowBuildRoad = false;
				BasicsText += TextColor(false);
			}
			BasicsText += road.RoadMaterial.Name + " ";
			BasicsText += road.Cost + "\n";
			if(!road.SearchUnlock()) // 连结
			{
				AllowBuildRoad = false;
				BasicsText += TextColor(false);
				BasicsText += "无法从迁入点到达该处\n";
			}
			BasicsText += "\n";
			BuildRoad.Disabled = !AllowBuildRoad;
			
			return BasicsText;
			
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
