using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildingListSingleton : PanelContainer
	{
		[Signal]public delegate void BuildingListSingletonChangeFocusEventHandler(BuildingListSingleton _BuildingListSingleton); // 展开改变
		[Export] public RichTextLabel _RichTextLabel;
		private bool Focus = false;
		private StyleBoxFlat BGBase;
		public override void _Ready()
		{
			BGBase = GetThemeStylebox("panel").Duplicate(true) as StyleBoxFlat;
			AddThemeStyleboxOverride("panel", BGBase);
			BGBase.BgColor = new Color(0.0f, 0.0f, 0.0f);

			GuiInput += OnSelfClick;// 绑定自身gui_input
		}
		public void OnSelfClick(InputEvent evt) // 左键焦点判定
		{
		    if (evt is InputEventMouseButton m && m.Pressed && m.ButtonIndex == MouseButton.Left)
		    {
		        ClickFocus();
		    }
		}
		public void ChangeTechVisible(bool _Visible) // 鼠标穿透
		{
			if (_Visible){MouseFilter = MouseFilterEnum.Stop;}  // 开启鼠标穿透关闭，允许接收GUI输入
			else{MouseFilter = MouseFilterEnum.Ignore;}           // 鼠标穿透关闭，不接收GUI输入
		}
		public void ClickFocus() // 左键后
		{
			if(Focus){_RichTextLabel.Visible = false; }
			else
			{
				EmitSignal(SignalName.BuildingListSingletonChangeFocus,this); // 把自身传出
				Focus = true;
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
