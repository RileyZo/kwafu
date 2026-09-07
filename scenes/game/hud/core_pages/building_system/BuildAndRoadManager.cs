using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;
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
		private int _FocusStatus=0; // 0无选中，1建造节点，2路径
		private Build _Build;
		private Road _Road;
		private readonly Dictionary<int, Build> IDToBuild = [];
		private readonly List<Road> _RoadGroup = [];
		private float MaxUpPosition;
		private float MaxLeftPosition;
		private float MaxRightPosition;
		private float MaxDownPosition;
		public MigrationRegion _region;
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
			
			_BuildPool.SubscribeChildSignal();
			_RoadPool.SubscribeChildSignal();
		}
		public void UpdateAreaInformation(MigrationRegion _region)
		{
			int _Population = _region.BasePopulation; // 计算提供
			int _Capacity = _region.BaseCapacity;
			foreach (var (k,v) in IDToBuild)
			{
				if(!v.Function)continue;
				if(v.DefinitionsBuilding != null)
				{
					switch (v.DefinitionsBuilding)
					{
						case LivingBuilding livingBuilding:
							float Lresult = 0;
							foreach(var (_k,_v) in v.DefinitionsBuilding?.BonusCalculators)
							{
								Lresult += _k.CalculateBonus(_region,v.NeighborBuild.Select(build => build.DefinitionsBuilding).ToArray()) * _v;
							}
							_Population += (int)Mathf.Lerp(livingBuilding.BaseResidence, livingBuilding.MaxResidence, Lresult);
							break;
						case WarehouseBuilding warehouseBuilding:
							float Wresult = 0;
							if(v.DefinitionsBuilding.BonusCalculators == null){_Capacity += 100;continue;}
							foreach(var (_k,_v) in v.DefinitionsBuilding.BonusCalculators)
							{
								Wresult += _k.CalculateBonus(_region,v.NeighborBuild.Select(build => build.DefinitionsBuilding).ToArray()) * _v;
							}
							_Capacity += (int)Mathf.Lerp(warehouseBuilding.BaseCapacity, warehouseBuilding.MaxCapacity, Wresult);
							break;
						default:
							break;
					}
				}
			}
			_region.MaxPopulation = _Population;
			_region.MaxCapacity = _Capacity;

			int _UsedPopulation = 0; // 计算消耗
			foreach (var (k,v) in IDToBuild)
			{
				if(v.DefinitionsBuilding != null)
				{
					switch (v.DefinitionsBuilding)
					{
						case ProductionBuilding productionBuilding:
							_UsedPopulation += productionBuilding.MaxWoker;
							break;
						default:
							break;
					}
				}
			}
			_region.UsedPopulation = _UsedPopulation;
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
		public void FocusChange(Build _build,Road _road,int _focusStatus) // 伪焦点更改
		{
			_FocusStatus = _focusStatus;
			_Build = _build;
			_Road = _road;
			QueueRedraw();
		}
		public void ReDraw()
		{
			QueueRedraw();
		}
		public override void _Draw()
		{
			foreach (var kv in IDToBuild)
			{
    			Build build = kv.Value;
    			if (build == null) continue;
				if(build.DefinitionsBuilding != null)
				{
					DrawCircle(build.Position, build.SearchRadius() , new Color(0.961f, 0.678f, 0.157f,1f), false, 1.5f, true);// 圆心 半径 颜色 填充 线条宽度 抗锯齿
				}
				else
				{
					if (build.Unlock)
					{
						DrawCircle(build.Position, build.SearchRadius() , new Color(1,1,1,1), false, 1.5f, true);// 圆心 半径 颜色 填充 线条宽度 抗锯齿
					}
					else
					{
						DrawCircle(build.Position, build.SearchRadius() , new Color(0.6f,0.6f,0.6f,1), false, 1.5f, true);// 圆心 半径 颜色 填充 线条宽度 抗锯齿
					}
				}
		    }
			foreach (Road road in _RoadGroup)
			{
				if (road.AlreadyBuild)
				{
					DrawLine(road.BuildCoordinatesStart, road.BuildCoordinatesEnd, new Color(1f, 1f, 1f, 1f), 2f, true); // 起，终，颜色，线宽，抗锯齿
				}
				else
				{
					if (road.SearchUnlock())
					{
						DrawDashedLine(road.BuildCoordinatesStart,road.BuildCoordinatesEnd,new Color(1f, 1f, 1f, 0.8f),2f,16f,true,true); // 起，终，颜色，线宽 , 每段虚线像素长度, ,虚线对齐线段首尾, 抗锯齿
					}
					else
					{
						DrawDashedLine(road.BuildCoordinatesStart,road.BuildCoordinatesEnd,new Color(0.6f,0.6f,0.6f, 0.8f),2f,16f,true,true); // 起，终，颜色，线宽 , 每段虚线像素长度, ,虚线对齐线段首尾, 抗锯齿
					}
					
				}
				
			}
			switch (_FocusStatus)
			{
				case 0:
					break;
				case 1:
					DrawCircle(_Build.Position, _Build.SearchRadius()*1.4f , new Color(0.314f, 0.655f, 1.0f,1), false, 1.5f, true);// 圆心 半径 颜色 填充 线条宽度 抗锯齿
					break;
				case 2:
					Vector2 VecRoad = (_Road.BuildCoordinatesEnd-_Road.BuildCoordinatesStart).Normalized();
					Vector2 Offset = new Vector2(VecRoad.Y, -VecRoad.X)*10;
					DrawLine(_Road.BuildCoordinatesStart+Offset, _Road.BuildCoordinatesEnd+Offset,new Color(0.314f, 0.655f, 1.0f,1), 2f, true); // 起，终，颜色，线宽，抗锯齿
					DrawLine(_Road.BuildCoordinatesStart-Offset, _Road.BuildCoordinatesEnd-Offset,new Color(0.314f, 0.655f, 1.0f,1), 2f, true); // 起，终，颜色，线宽，抗锯齿
					
					break;
			}
		}

	}
}
