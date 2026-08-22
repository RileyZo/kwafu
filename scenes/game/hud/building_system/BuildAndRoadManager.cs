using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;
using SunriseSunset;
using static SunriseSunset.MainInteraction;

namespace SunriseSunset
{
	public partial class BuildAndRoadManager : Control
	{
		[Signal]public delegate void SetScrollContainerEventHandler(Vector2 Vec,Vector2 offset);
		private BuildPool _BuildPool;
		private RoadPool _RoadPool;
		private int BuildNumb = -1; // 要生成的建造节点总数
		private Data.BuildingGraph buildingGraph;
		private Vector2 _InitialBuildNodePosition = Vector2.Zero;
		private float StandardBuildDistance = 240f;
		private Build RootBuild;
		private int a=1;
		private readonly Dictionary<int, Build> IDToBuild = [];
		private readonly List<Road> _RoadGroup = [];
		private float MaxUpPosition;
		private float MaxLeftPosition;
		private float MaxRightPosition;
		private float MaxDownPosition;
		public override void _Ready()
		{
			_BuildPool = GetNode<BuildPool>("BuildPool");
			_RoadPool = GetNode<RoadPool>("RoadPool");
			
		}
		public void CreateBuildGraph(int Numb) // 获取新的建筑节点图
		{
			BuildNumb = Numb;
			string json = MainInteraction.GetBuildingGraph(Numb); // 获得指定数量的建筑图
			buildingGraph = Deserialization(json); // 反序列化
			AnalysisBuildingGraph(buildingGraph);
			QueueRedraw();
		}
		public void SetBuildGraph(string json) // 加载已有的建筑节点图
		{
			buildingGraph = Deserialization(json); // 反序列化

			QueueRedraw();
		}
		public Data.BuildingGraph Deserialization(string json) // 反序列化
		{
		    var opt = new JsonSerializerOptions { IncludeFields = true };
		    return JsonSerializer.Deserialize<Data.BuildingGraph>(json, opt);
		}
		public void AnalysisBuildingGraph(Data.BuildingGraph buildingGraph) // 建筑节点图解析
		{
			foreach(Data.GraphNode graphNode in buildingGraph.Nodes)
			{
				Build _Build = _BuildPool.AddBuildNode(graphNode);
				IDToBuild.Add(graphNode.Id,_Build);

				MaxPositon(graphNode.Position);
			}
			
			foreach(Data.GraphEdge graphEdge in buildingGraph.Edges)
			{
				Road _Road = _RoadPool.AddRoadNode(graphEdge);
				_RoadGroup.Add(_Road);

				CallDeferred(nameof(ConnectBuildAndRoad),
					_Road, graphEdge.SourceNodeId,graphEdge.TargetNodeId); // 建立关联
			}

			EmitSignal(SignalName.SetScrollContainer,
				new Vector2(MaxRightPosition-MaxLeftPosition,MaxDownPosition-MaxUpPosition),new Vector2(0-MaxLeftPosition,0-MaxUpPosition));
		}
		public void MaxPositon(Vector2 Vec) // 收集最远点，用于适配视角
		{
			if(Vec.X>MaxRightPosition){MaxRightPosition=Vec.X;}
			if(Vec.X<MaxLeftPosition){MaxLeftPosition=Vec.X;}
			if(Vec.Y>MaxDownPosition){MaxDownPosition=Vec.Y;}
			if(Vec.Y<MaxUpPosition){MaxUpPosition=Vec.Y;}
		}
		public void RefactorBuildPositon(Vector2 Vec) // 重构所有节点位置，适配视角
		{
			foreach (var kv in IDToBuild)
			{
    			Build build = kv.Value;
    			if (build == null) continue;
				build.Position+=Vec;
		    }
			foreach (Road road in _RoadGroup)
			{
				road.CallDeferred(nameof(road.SetBuildCoordinates));
			}
		}
		public void ConnectBuildAndRoad(Road _Road,int _BuildID_1,int _BuildID_2) // 建立关联
		{
			Build _Build_1 = IDToBuild[_BuildID_1];
			Build _Build_2 = IDToBuild[_BuildID_2];
			_Build_1.AddRoadToBuild(_Road,_Build_2);
			_Build_2.AddRoadToBuild(_Road,_Build_1);
			_Road.GetNeighbor(_Build_1,_Build_2);
		}
		public override void _Draw()
		{
			foreach (var kv in IDToBuild)
			{
    			Build build = kv.Value;
    			if (build == null) continue;
				DrawCircle(build.Position, build.SearchRadius() , new Color(1,1,1,1), false, 1.5f, true);// 圆心 半径 颜色 填充 线条宽度 抗锯齿
		        //if (child.Focus){DrawCircle(child.Position, child.IconRadius*1.71f , new Color(0.314f, 0.655f, 1.0f,1), false, 3f, true);}
		    }
			foreach (Road road in _RoadGroup)
			{
				//GD.Print(road.BuildCoordinatesEnd);
				DrawLine(road.BuildCoordinatesStart, road.BuildCoordinatesEnd, Colors.White, 2f, true); // 起，终，颜色，线宽，抗锯齿
			}
		}

	}
}
