using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildAndRoadManager : Control
	{
		
		private BuildPool _BuildPool;
		private RoadPool _RoadPool;
		private int BuildNumb = -1; // 要生成的建造节点总数
		private Vector2 _InitialBuildNodePosition = Vector2.Zero;
		public Godot.Collections.Array<Build> ChildBuild=[];
		public Godot.Collections.Array<Road> ChildRoad=[];
		private float StandardBuildDistance = 240f;
		private Build RootBuild;
		private int a=1;
		private readonly GenerateBuild _GenerateBuild = new();
		private readonly Dictionary<Vector2I, Build> PositionToBuild = [];
		public override void _Ready()
		{
			_BuildPool = GetNode<BuildPool>("BuildPool");
			_RoadPool = GetNode<RoadPool>("RoadPool");
			
		}
		public async Task CreateBuildAsync(int Numb,Vector2 Vec)
		{
			BuildNumb = Numb; // 获取数据
			_InitialBuildNodePosition = Vec;

			_GenerateBuild.GeneratesBd(BuildNumb,this); // 生成图
			await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
			_GenerateBuild.GeneratesRd(this); // 生成线
			_GenerateBuild.PollingConnectAsync(this); // 补充线
			_GenerateBuild.SetBearWeight(this); // 承重构建

			GetChildBuild(); // 同步建筑节点
			QueueRedraw();
		}

		public Build AddBuildToBuildPool(int x,int y)
		{
			float Offset_X = GD.RandRange(0,120);
			float Offset_Y = GD.RandRange(0,120);
			Build _Build = _BuildPool.AddBuildNode(new Vector2(x*StandardBuildDistance+_InitialBuildNodePosition.X+Offset_X,y*StandardBuildDistance+_InitialBuildNodePosition.Y+Offset_Y),x,y);
			PositionToBuild.Add(new Vector2I(x, y), _Build);
			_Build.GetCoordinates(new Vector2I(x, y));
			return _Build;
		}
		public void AddRoadToRoadPool(Build _Build1,Build _Build2)
		{
			Road _Road = _RoadPool.AddRoadNode(_Build1,_Build2);
			_BuildPool.AddRoadToBuild(_Build1,_Road, _Build2);
			_BuildPool.AddRoadToBuild(_Build2,_Road, _Build1);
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
			ChildBuild = _BuildPool.GiveChildBuild();
			ChildRoad = _RoadPool.GiveChildRoad();
		}
		public override void _Draw()
		{
			foreach (var kv in PositionToBuild)
			{
    			Build build = kv.Value;
    			if (build == null) continue;
				DrawCircle(build.Position, build.SearchRadius() , new Color(1,1,1,1), false, 1.5f, true);// 圆心 半径 颜色 填充 线条宽度 抗锯齿
		        //if (child.Focus){DrawCircle(child.Position, child.IconRadius*1.71f , new Color(0.314f, 0.655f, 1.0f,1), false, 3f, true);}
		    }
			foreach (Road road in ChildRoad)
			{
				DrawLine(road.BuildCoordinatesStart, road.BuildCoordinatesEnd, Colors.White, 2f, true); // 起，终，颜色，线宽，抗锯齿
			}
		}
	}
}
