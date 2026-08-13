using System;
using System.Collections.Generic;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildAndRoadManager : Control
	{
		
		[Export]public BuildPool BuildPool;
		private int BuildNumb = -1; // 要生成的建造节点总数
		private Vector2 _InitialBuildNodePosition = Vector2.Zero;
		public Godot.Collections.Array<Build> ChildBuild=[];
		private float StandardBuildDistance = 240f;
		private Build RootBuild;
		private int a=1;
		private readonly GenerateBuild _GenerateBuild = new();
		private readonly Dictionary<Vector2I, Build> PositionToBuild = [];
		public override void _Ready()
		{
			BuildPool = GetNode<BuildPool>("BuildPool");
			
			
		}
		public void CreateBuild(int Numb,Vector2 Vec)
		{
			BuildNumb = Numb; // 获取数据
			_InitialBuildNodePosition = Vec;

			_GenerateBuild.GeneratesBd(BuildNumb,this); // 生成图
			_GenerateBuild.GeneratesRd(this); // 生成线

			GetChildBuild(); // 同步建筑节点
			QueueRedraw();
		}

		public void AddBuildToBuildPool(int x,int y)
		{
			GD.Print(a++);
			float Offset_X = GD.RandRange(0,120);
			float Offset_Y = GD.RandRange(0,120);
			Build _Build = BuildPool.AddBuildNode(new Vector2(x*StandardBuildDistance+_InitialBuildNodePosition.X+Offset_X,y*StandardBuildDistance+_InitialBuildNodePosition.Y+Offset_Y),x,y);
			PositionToBuild.Add(new Vector2I(x, y), _Build);
			_Build.GetCoordinates(new Vector2I(x, y));
		}
		public bool IsPositionToBuild(int x,int y) // 查询是否为空
		{
			return PositionToBuild.ContainsKey(new Vector2I(x, y));
		}
		public Build GivePositionToBuild(int x,int y) // 获取目标位置的节点引用
		{
			return PositionToBuild[new Vector2I(x, y)];
		}
		public void GetChildBuild()
		{
			ChildBuild = BuildPool.GiveChildBuild();
		}
		public override void _Draw()
		{
			foreach (var kv in PositionToBuild)
			{
    			Build build = kv.Value;
    			if (build == null) continue;
				DrawCircle(build.Position, build.IconRadius*1.41f , new Color(1,1,1,1), false, 1.5f, true);// 圆心 半径 颜色 填充 线条宽度 抗锯齿
		        //if (child.Focus){DrawCircle(child.Position, child.IconRadius*1.71f , new Color(0.314f, 0.655f, 1.0f,1), false, 3f, true);}
				foreach (Build neighbor in build.NeighborBuild)
				{
					if(neighbor==null)break;
					Vector2 _Start = build.Position;
					Vector2 _End = neighbor.Position;
					Vector2 _Radius = (_End - _Start).Normalized() * build.IconRadius*1.41f;
					DrawLine(_Start + _Radius,_End - _Radius,new Color(1,1,1,0.5f), 2f, true);
				}
		    }
		}
	}
}
