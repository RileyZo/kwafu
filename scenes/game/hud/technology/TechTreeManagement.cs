using System;
using System.Collections.Generic;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class TechTreeManagement : Control
	{
		[Export]public MouseDragComponent MouseDragComponent;
		[Export]public WheelZoomComponent WheelZoomComponent;
		[Signal]public delegate void ResearchCompletedEventHandler();
		private TechPool _TechPool;
		private ScrollContainer _ScrollContainer;
		private TechDetails _TechDetails;
		private bool _ResultsIng = false;
		private int _GetTechID = -1; // 当前焦点
		private Vector2 MouseOffset = Vector2.Zero;
		private Vector2 _ScrollContainerHV = Vector2.Zero;

		public override void _Ready()
		{
			_TechPool = GetNode<TechPool>("ScrollContainer/TechTreePool");
			_ScrollContainer = GetNode<ScrollContainer>("ScrollContainer");
			_TechDetails = GetNode<TechDetails>("TechDetails");

			_TechPool.TechShowData += ShowTechData;
			_TechDetails.UIToResultsStart += ResultsIng;
			_TechDetails.ResearchCompletedDone += ResultsTechToID;
			_ScrollContainer.ScrollHorizontal = 2000-960;
			_ScrollContainer.ScrollVertical = 4000-800;
		}
		public void ResultsIng(int ID) // 用于查询是否正在研究
		{
			_ResultsIng = true; // 目前无意义
		}
		public override void _GuiInput(InputEvent @event)
		{
			MouseDragComponent.HandleInput(@event);
			WheelZoomComponent.HandleInput(@event);
		}
		public bool ResourcesCompare(int[] TechCompleteResource) // 是否满足研究所需资源
		{
			return true;
		}
		public void ResultsTechToID(int ID) // 研究完成后
		{
			_TechPool.ResultsTechToID(ID);
			_ResultsIng = false;
			ReShowTechData(_GetTechID);
			EmitSignal(SignalName.ResearchCompleted);
		}
		public void ReShowTechData(int ID) // 重载科技信息
		{
			_TechPool.ReShowTechData(ID);
		}
		public void ShowTechData(string TechName, bool TechComplete, int TechCompleteTime, int[] TechCompleteResource, string TechFunctionText, string TechIntroductionText, int TechID, bool TechPreviousComplete) // 名字，是否已研究，研究时长，研究耗资，科技效果，科技介绍，ID，前置研究，资源许可
		{
			_GetTechID = TechID;
			_TechDetails.GetTechData(TechName,TechComplete,TechCompleteTime,TechCompleteResource,TechFunctionText,TechIntroductionText,TechID,TechPreviousComplete,ResourcesCompare(TechCompleteResource));
		}
		public void MuseDragStart()               // 鼠标拖拽
		{
			_ScrollContainerHV = new Vector2(_ScrollContainer.ScrollHorizontal,_ScrollContainer.ScrollVertical);
		}
		public void MouseDragMove(Vector2 Offset) // 鼠标拖拽
		{
			MouseOffset = Offset;
			_ScrollContainer.ScrollHorizontal = (int)(_ScrollContainerHV-MouseOffset).X;
			_ScrollContainer.ScrollVertical = (int)(_ScrollContainerHV-MouseOffset).Y;
		}
		public void MuseDragEnd()                 // 鼠标拖拽
		{
			MouseOffset = Vector2.Zero;
		}
		public override void _ExitTree()
		{
		    _TechPool.TechShowData -= ShowTechData;
			_TechDetails.UIToResultsStart -= ResultsIng;
			_TechDetails.ResearchCompletedDone -= ResultsTechToID;
		}
	}
}
