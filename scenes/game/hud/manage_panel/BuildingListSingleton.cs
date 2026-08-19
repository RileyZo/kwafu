using Godot.Collections;
using Godot;
using SunriseSunset;
using SunriseSunset.Goods;

namespace SunriseSunset
{
	public partial class BuildingListSingleton : PanelContainer
	{
		[Export] private TextureRect BuildIcon;
		[Export] private Label BuildName;
		[Export] private Label BuildSummary;
		[Export] private Button BuildButton;
		[Export] private RichTextLabel BuildText;

		private bool Focus = false;
		private StyleBoxFlat BGBase;
		private Texture2D _Icon;
		private string _Name;
		private float _Weight; // 需要承重
		private int _Time; // 用时
		private string _Summary; // 简介
		private string _Description; // 功能描述
		private string _ExtraDescription; // 额外描述
		private Dictionary<Matter, int> _Materials; // 耗资
		public override void _Ready()
		{
			BGBase = GetThemeStylebox("panel").Duplicate(true) as StyleBoxFlat;
			AddThemeStyleboxOverride("panel", BGBase);
			BGBase.BgColor = new Color(0.0f, 0.0f, 0.0f);
		}
		public void GetText(SunriseSunset.Building.Building res)
		{
			_Icon = res.Icon;
			_Name = res.Name;
			_Weight = res.Weight;
			_Time = res.Time;
			_Summary = res.Summary;
			_Description = res.Description;
			_ExtraDescription = res.ExtraDescription;
			_Materials = res.Materials;
			BuildIcon.Texture = _Icon;
			BuildName.Text = _Name;
			BuildSummary.Text = _Summary;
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
