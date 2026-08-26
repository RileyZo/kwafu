using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class TechDetails : MarginContainer
	{
		[Signal]public delegate void ResearchCompletedDoneEventHandler(int ID); // 研究完成信号，针对TechTreeManagement，即父节点
		[Signal]public delegate void UIToResultsStartEventHandler(int ID); // 研究开始
		private LineEdit _TechName;
		private TextEdit _Resource;
		private TextEdit _Results;
		private ProgressBar _ResearchBar;
		private Button _Research;
		private ScrollContainer _ScrollContainer;
		private float _TechCompleteTime = 0f;
		private int _ResultTechID = -1; // 研究时被上锁
		private int _GetTechID = -1; // 跟随焦点
		private bool _TechPreviousComplete; // 前置研究
		private bool _ResultsStart = false;
		private float _ResultsStartTime = 0f;
		private bool _ResultsLock = false; //科技研究锁(用于防止同时研究多科技)

		public override void _Ready()
		{
			_TechName = GetNode<LineEdit>("T/T/TechName");  // 名字
			_Resource = GetNode<TextEdit>("T/T/Resource");  // 资源
			_Results = GetNode<TextEdit>("T/T/Results");    // 作用和介绍
			_ResearchBar = GetNode<ProgressBar>("T/T/Research/ResearchBar");  // 研究条
			_Research = GetNode<Button>("T/T/Research/Research");             // 研究按钮
			_TechName.Text = "";
			_Resource.Text = "";
			_Results.Text = "";
			_Research.Visible = true;
			_Research.Disabled = true;
			
		}
		public void ResultsStart() // 开始研究
		{	
			EmitSignal(SignalName.UIToResultsStart,_ResultTechID);
			_Research.Visible = false;
			_ResultsStart = true;
			_ResultsLock = true;
		}
		public override void _Process(double delta)
		{
			if (_ResultsStart){
				_ResearchBar.Value += (float)delta;
				if(_ResearchBar.Value >= _ResearchBar.MaxValue){_ResultsStart = false;_Research.Visible = true;ResultsTechToID(_ResultTechID);_ResearchBar.Value = 0f;}
			}
		}
		public void ResultsTechToID(int ID) // 研究完成后
		{
			_ResultsLock = false;
			EmitSignal(SignalName.ResearchCompletedDone,ID); // 研究完成信号
		}
		public void GetTechData(string TechName, bool TechComplete, int TechCompleteTime, int[] TechCompleteResource, string TechFunctionText, string TechIntroductionText, int TechID, bool TechPreviousComplete, bool ResourcesCompare) // 名字，是否已研究，研究时长，研究耗资，科技效果，科技介绍，ID，前置研究，资源许可
		{
			_TechName.Text = TechName;
			_ResearchBar.MaxValue = TechCompleteTime;
			//_Resource.Text = _ResourceTextTidyUp(TechCompleteResource[0],TechCompleteResource[1],TechCompleteResource[2],TechCompleteTime);
			//_Results.Text = _ResultsTextTidyUp(TechFunctionText,TechIntroductionText);
			_GetTechID = TechID;
			_TechPreviousComplete = TechPreviousComplete;
			if (_ResultsLock)
			{
				if(_ResultTechID == _GetTechID){_Research.Visible = false;}else{_Research.Visible = true;}
				_Research.Disabled = true;
				_Research.Text = "研究占用";
				if(!ResourcesCompare){_Research.Text = "资源不足";}
				if(!_TechPreviousComplete){_Research.Text = "未解锁";}
				if(TechComplete){_Research.Text = "已研究";}
			}
			else
			{
				_ResultTechID = TechID;
				_Research.Visible = true;
				_Research.Disabled = true;
				if(!ResourcesCompare){_Research.Text = "资源不足";}
				if(!_TechPreviousComplete){_Research.Text = "未解锁";}
				if(TechComplete){_Research.Text = "已研究";}
				if(ResourcesCompare && _TechPreviousComplete && !TechComplete){_Research.Disabled = false;_Research.Text = "研究 ！";}
			}
		}
		public string _ResourceTextTidyUp(int a,int b,int c,int time) // 由于物资还没取名字，先代指
		{
			string text= "所需资源：\n";
			if(a>0){text +=$"	物资1：{a}\n";}
			if(b>0){text +=$"	物资2：{b}\n";}
			if(c>0){text +=$"	物资3：{c}\n";}
			text += $"所需时间：\n	{time} s\n";
			return text;
		}
		public string _ResultsTextTidyUp(string FunctionText, string IntroductionText) // 字符拼接
		{
			string text= "科技效果：\n";
			text = text + FunctionText + "\n\n";
			text += "科技介绍：\n";
			text = text + IntroductionText + "\n";
			return text;
		}

	}
}
