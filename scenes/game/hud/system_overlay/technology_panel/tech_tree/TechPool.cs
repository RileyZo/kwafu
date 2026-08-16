using System.Collections.Generic;
using System.Dynamic;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class TechPool : Control
	{
		[Signal]public delegate void TechShowDataEventHandler
		(string TechName,bool Complete, int CompleteTime, int[] CompleteResource, string TechFunctionText, string TechIntroductionText,int TechID,bool PreviousTechComplete);
		 // 名字，是否已研究，研究时长，研究耗资，科技效果，科技介绍，ID
		private int AssignID = 1;
		private Tech _FocusTech = null;
		private int _FocusTechID = -1;
		private TechTreeManagement _TechTreeManagement;
		Dictionary<int, Tech> _TechDict = []; // 提供查询
		public override void _Ready()
		{
			CallDeferred(nameof(SetID)); // 等到整棵场景树全部 Ready 完毕再执行
		}
		public bool GetTechComplete(int ID) // 提供查询处
		{
			Tech TheTech = _TechDict[ID];
			return TheTech.Complete;
		}
		public void ReShowTechData(int ID)// 重载科技信息
		{
			Tech TheTech = _TechDict[ID];
			TheTech.ShowData();
		}
		public void ResultsTechToID(int ID) //研究完成后
		{
			Tech TheTech = _TechDict[ID];
			TheTech.ResultsTech();
		}
		public void ShowData(string TechName,bool Complete, int CompleteTime, int[] CompleteResource, string TechFunctionText, string TechIntroductionText,int TechID,bool PreviousTechComplete) // 中转
		{
			EmitSignal(SignalName.TechShowData,TechName,Complete,CompleteTime,CompleteResource,TechFunctionText,TechIntroductionText,TechID,PreviousTechComplete); // 名字，是否已研究，研究时长，研究耗资，科技效果，科技介绍，ID
		}
		public void SetID() // 初始分配ID
		{
			foreach (Tech child in GetChildren())
			{
				child.GetID(AssignID);
				_TechDict.Add(AssignID++, child);
				child.TechChangeFocus += ChangeFocus;
				child.TechShowData += ShowData;
				child.TechPoolDraw += _ReDraw;
			}
		}
		public void ChangeFocus(Tech TheTech,int TheTechID) // 分配焦点
		{
			if(_FocusTech != null)
			{
				_FocusTech.LoseFocus();
			}
			_FocusTech = TheTech;
			_FocusTechID = TheTechID;
		}
		public override void _ExitTree()
		{
		    foreach (Tech child in GetChildren())
		    {
		        child.TechChangeFocus -= ChangeFocus;
				child.TechShowData -= ShowData;
				child.TechPoolDraw -= _ReDraw;
		    }
		}
		public void _ReDraw()
		{
			QueueRedraw();
		}
		public override void _Draw()
		{
			foreach (Tech child in GetChildren())
		    {
		        if (child.Focus){
					if (child.Complete){
						DrawCircle(child.Position, child.IconRadius*1.41f , new Color(1,1,1,1), false, 1.5f, true); // 圆心 半径 颜色 填充 线条宽度 抗锯齿
						DrawCircle(child.Position, child.IconRadius*1.71f , new Color(0.314f, 0.655f, 1.0f,1), false, 3f, true);
					}else{
						DrawCircle(child.Position, child.IconRadius*1.41f , new Color(1,1,1,0.4f), false, 1.5f, true);
						DrawCircle(child.Position, child.IconRadius*1.71f , new Color(0.314f, 0.655f, 1.0f,1), false, 3f, true);
					}

				}else{
					if (child.Complete){
						DrawCircle(child.Position, child.IconRadius*1.41f , new Color(1,1,1,1), false, 1.5f, true);
					}else{
						DrawCircle(child.Position, child.IconRadius*1.41f , new Color(1,1,1,0.4f), false, 1.5f, true);
					}
				}
				if(child.PreviousTech != null)
				{
					Vector2 _Start = child.Position;
					Vector2 _End = child.PreviousTech.Position;
					Vector2 _Radius = (_End - _Start).Normalized() * child.IconRadius*1.41f;
					if (child.Complete){
						DrawLine(
							_Start + _Radius,
							_End - _Radius,
							new Color(1,1,1,1), 2f, true); // 起点 终点 颜色 线条宽度 抗锯齿
					}else{
						DrawLine(
							_Start + _Radius,
							_End - _Radius,
							new Color(1,1,1,0.4f), 2f, true);
					}
				}
		    }
		}
	}
}
