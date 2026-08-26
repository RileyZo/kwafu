using System;
using Godot;
using Godot.Collections;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class Tech : Control
	{
		[Signal]public delegate void TechChangeFocusEventHandler(Tech tech,int TechID); // 焦点改变
		[Signal]public delegate void TechShowDataEventHandler // 科技信息发送
		(string TechName,bool Complete, int CompleteTime, int[] CompleteResource, string TechFunctionText, string TechIntroductionText,int TechID,bool PreviousTechComplete);
		 // 名字，是否已研究，研究时长，研究耗资，科技效果，科技介绍，ID
		[Signal]public delegate void TechPoolDrawEventHandler(); // TechPool的_Draw()重绘
		[Export] public string TechName;
		[Export] public Tech PreviousTech;
		[Export] public Texture2D Texture;
		[Export] public Array<Tech> NextTech;
		[Export] public int TechID = -1;
		[Export] public bool Complete = false; // 是否完成研究
		[Export] public int CompleteTime = -1; // 研究耗时
		[Export] public Dictionary<Good, int> CompleteResource =[]; // 研究耗资
		[Export] public Array<Building> UnlockBuilding = [];// 解锁建筑
		[Export] public bool TechVisible = true; // 是否可见
		[Export(PropertyHint.MultilineText)] public string TechFunctionText = "科技效果"; // 科技效果 (请勿换行)
		[Export(PropertyHint.MultilineText)] public string TechIntroductionText = "科技介绍"; // 科技介绍 (请勿换行)
		private TextureRect _Icon;
		public Panel _Panel;
		public float IconRadius = 0f;
		public bool Focus = false; // 焦点
		public override void _Ready()
		{
			_Icon = GetNode<TextureRect>("Icon");
			_Panel = GetNode<Panel>("Panel");
			_Icon.Texture = Texture;
			IconRadius = _Icon.Size.X * 0.5f;
			_Panel.Visible = false;
			_Panel.Size = _Icon.Size * 1.41f;
			_Panel.Position = _Panel.Size * -0.5f;
			Visible = TechVisible;
			if (!Complete)
			{
				_Icon.Modulate = new Color(1,1,1,0.4f);
			}
			ChangeTechVisible(TechVisible);
    		GuiInput += OnSelfClick;// 绑定自身gui_input
		}
		public void ResultsTech() // 完成研究后
		{
			Complete = true;
			_Icon.Modulate = new Color(1,1,1,1f);
			if(Focus){ShowData();}
			EmitSignal(SignalName.TechPoolDraw);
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
        public new void MouseEntered() // 鼠标悬停
		{
			_Panel.Visible = true;
		}
		public new void MouseExited() // 鼠标离开
		{
			_Panel.Visible = false;
		}
		public void ClickFocus() // 左键后
		{
			if(Focus)return;
			EmitSignal(SignalName.TechChangeFocus,this,TechID); // 把自身和编号传出
			Focus = true;
			ShowData();
			EmitSignal(SignalName.TechPoolDraw);
		}
		public void LoseFocus()  // 去掉焦点
		{
			Focus = false;
			EmitSignal(SignalName.TechPoolDraw);
		}
		public void ShowData() // 科技信息发送
		{
			EmitSignal(SignalName.TechShowData,TechName,Complete,CompleteTime,CompleteResource,TechFunctionText,TechIntroductionText,TechID,PreviousTech.Complete); // 名字，是否已研究，研究时长，研究耗资，科技效果，科技介绍，ID，前置研究
		}
		public void GetID(int ID) // 获得ID编号
		{
			TechID = ID;
		}

	}
}
