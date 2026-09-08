using Godot.Collections;
using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class BuildingListSingleton : PanelContainer
	{
		[Signal]public delegate void ButtonBuildingEventHandler(Building Res);
		[Export] public TextureRect BuildIcon;
		[Export] public Label BuildName;
		[Export] public Label BuildSummary;
		[Export] public Button BuildButton;
		[Export] public RichTextLabel BuildText;

		private bool AllowBuilding = false; // 满足所有条件才允许建造
		private bool Focus = false;
		private StyleBoxFlat BGBase;
		private Building _Res;
		private string _HalfText = "";
		private RegionsService _regionService;
		private TechnologyService _technologyService;


        public override void _EnterTree()
        {
            _regionService = ServiceFinder.FindService<RegionsService>(this);
			_technologyService = ServiceFinder.FindService<TechnologyService>(this);
			_technologyService.UnlockBuildingListUpdateed += ReInformation;
        }


		public override void _Ready()
		{
			BGBase = GetThemeStylebox("panel").Duplicate(true) as StyleBoxFlat;
			AddThemeStyleboxOverride("panel", BGBase);
			BGBase.BgColor = new Color(0.0f, 0.0f, 0.0f);

			BuildText.Visible = false;
		}
		public void ReInformation()
		{
			if(_Res!=null)
			{
				GetResource(_Res);
			}
		}
		public void OnButtonBuilding()
		{
			var region = _regionService.CurrentRegion;
			var goods = region.Goods;
			Dictionary<Good, int> regionGoods = _regionService.CurrentRegion.Goods;
			
			foreach (var (k,v) in _Res.Materials) // 物资
			{
				_regionService.CurrentRegion.TryRemoveGood(k,v);
			}
			EmitSignal(SignalName.ButtonBuilding,_Res);
		}
		public void GetResource(Building res)
		{
			_Res = res;

			BuildIcon.Texture = _Res.Icon;
			BuildName.Text = _Res.Name;
			BuildSummary.Text = _Res.Summary;

			_HalfText += "	建造用时 "+_Res.BuildTime+"s\n";
			_HalfText += "	"+_Res.Description+"\n\n";
			_HalfText += "	"+_Res.ExtraDescription+"\n";

			TextSynthesize(null);
		}
		public void TextSynthesize(Build build)
		{
			var region = _regionService.CurrentRegion;
			AllowBuilding = true;
			string _Str ="";
			foreach (var (k,v) in _Res.Materials) // 物资
			{
				if(region.HasEnoughGood(k,v))
				{
					_Str += TextColor(true);
				}
				else
				{
					AllowBuilding = false;
					_Str += TextColor(false);
				}
				_Str += k.Name + " ";
				_Str += v + "\n";
			}
			if(build != null)
			{
				if(build.BearWeight>_Res.Weight) // 承重
				{
					_Str += TextColor(true);
				}
				else
				{
					AllowBuilding = false;
					_Str += TextColor(false);
				}
			}
			_Str += "需要承重 ";
			_Str += _Res.Weight + " \n";
    		
			if(build != null && !build.Unlock) // 连结
			{
				AllowBuilding = false;
				_Str += TextColor(false);
				_Str += "无法从迁入点到达该处\n";
			}
			if(_Res is ProductionBuilding productionBuilding) // 人口
			{
				if (productionBuilding.MaxWoker + region.UsedPopulation > region.MaxPopulation)
				{
					AllowBuilding = false;
					_Str += TextColor(false);
					_Str += "可用人口不足 "+productionBuilding.MaxWoker+"\n";
				}
				else
				{
					_Str += TextColor(true);
					_Str += "占用人口 "+productionBuilding.MaxWoker+"\n";
				}
			}
			if(!_technologyService.HasUnlockBuilding(_Res)) // 科技
			{
				AllowBuilding = false;
				_Str += TextColor(false);
				_Str += "建筑科技未解锁\n";
			}
			_Str += "\n"+_HalfText;
			BuildText.Text = _Str;
			BuildButton.Disabled = !AllowBuilding;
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
		public new void GuiInput(InputEvent evt)
		{
		    // 鼠标左键按下
		    if (evt is InputEventMouseButton mb)
		    {
		        if (mb.Pressed && mb.ButtonIndex == MouseButton.Left)
		        {
		            if (Focus)
					{
						BuildText.Visible = false;
						Focus = false;
					}
					else
					{
						BuildText.Visible = true;
						Focus = true;
					}
		        }
		    }
		}
		public new void MouseEntered() // 鼠标悬停
		{
    		BGBase.BgColor = new Color(0.08f, 0.08f, 0.08f);
		}
		public new void MouseExited() // 鼠标离开
		{
			BGBase.BgColor = new Color(0.0f, 0.0f, 0.0f);
		}
	}
}
