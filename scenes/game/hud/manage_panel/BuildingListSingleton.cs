using Godot.Collections;
using Godot;
using SunriseSunset;
using SunriseSunset.Goods;

namespace SunriseSunset
{
	public partial class BuildingListSingleton : PanelContainer
	{
		[Signal]public delegate void ButtonBuildingEventHandler(SunriseSunset.Building.Building Res);
		[Export] private TextureRect BuildIcon;
		[Export] private Label BuildName;
		[Export] private Label BuildSummary;
		[Export] private Button BuildButton;
		[Export] private RichTextLabel BuildText;

		private bool AllowBuilding = false; // 满足所有条件才允许建造
		private bool Focus = false;
		private StyleBoxFlat BGBase;
		SunriseSunset.Building.Building _Res;
		private string _HalfText = "";
		public override void _Ready()
		{
			BGBase = GetThemeStylebox("panel").Duplicate(true) as StyleBoxFlat;
			AddThemeStyleboxOverride("panel", BGBase);
			BGBase.BgColor = new Color(0.0f, 0.0f, 0.0f);

			BuildText.Visible = false;
		}
		public void OnButtonBuilding()
		{
			EmitSignal(SignalName.ButtonBuilding,_Res);
		}
		public void GetResource(SunriseSunset.Building.Building res)
		{
			_Res = res;

			BuildIcon.Texture = _Res.Icon;
			BuildName.Text = _Res.Name;
			BuildSummary.Text = _Res.Summary;

			_HalfText += "	用时 "+_Res.Time+"s\n";
			_HalfText += "	"+_Res.Description+"\n\n";
			_HalfText += "	"+_Res.ExtraDescription+"。\n";
			_HalfText += "	最高"+_Res.MaxLevel+"级";

			TextSynthesize();
			//[color=red] - [/color]物资1
			//[color=green] - [/color]物资2
			//[color=green] - [/color]需要承重 140
			//
			//	用时 5 s
			//	获得人口上限加 5 
			//
			//	遮风挡雨，可以住。
			//	最高3级。
		}
		public void TextSynthesize()
		{
			AllowBuilding = true;
			string _Str ="";
			foreach (var kv in _Res.Materials) // 物资
			{
				string _SuppliesName = kv.Key.Name;
				int _SuppliesNumb = kv.Value;
				if(true)
				{
					_Str += TextColor(true);
				}
				else
				{
					AllowBuilding = false;
					_Str += TextColor(false);
				}
				_Str += _SuppliesName + " ";
				_Str += _SuppliesNumb + "\n";
			}
    		if(true) // 承重
			{
				_Str += TextColor(true);
			}
			else
			{
				AllowBuilding = false;
				_Str += TextColor(false);
			}
			_Str += "需要承重 ";
			_Str += _Res.Weight + " \n";
			if(false) // 科技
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
		public new void FocusExited()
		{
			BuildText.Visible = false;
			Focus = false;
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
