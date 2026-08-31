using Godot;
using Godot.Collections;
using System.Collections.Generic;
using static SunriseSunset.GenerateBuild;
using SunriseSunset.Data;
using System.Text.Json;
namespace SunriseSunset
{
	public static class StorageRelationship
	{
		public record BuildNodeData(int ID,Vector2I WPos, Vector2 Pos, Array<int> IdArr);
		public record RoadNodeData(int SID, int EID);
	    private static readonly System.Collections.Generic.Dictionary<Vector2I, BuildNodeData> _BuildDictionary = [];
		private static readonly System.Collections.Generic.Dictionary<int, BuildNodeData> _IDBuildDictionary = [];
		private static readonly List<RoadNodeData> _RoadGroup = [];
		private static readonly System.Collections.Generic.Dictionary<BuildNodeData, int> _BuildBearWeightDictionary = [];

		public static string Serialization()
		{
			int _NodeNumb = 0;
			var nodes = new Data.GraphNode[GetIDToBuild()];
			foreach (var kv in _BuildDictionary)
			{
				BuildNodeData _Build = kv.Value;
				nodes[_NodeNumb++] = 
					new Data.GraphNode
		            {
		                Id = _Build.ID,
		                Position = _Build.Pos,
		                BearWeight = _BuildBearWeightDictionary[_Build],
						Unlock = false,
						Building = null
		            };
				
			}
			int _EdgeNumb = _RoadGroup.Count;
			var edges = new Data.GraphEdge[_EdgeNumb];
			foreach (RoadNodeData road in _RoadGroup)
			{
				edges[--_EdgeNumb] = 
					new Data.GraphEdge
		            {
						SourceNodeId = road.SID,
						TargetNodeId = road.EID,
						AlreadyBuild = false
		            };
				
			}

		    var buildingGraph = 
				new Data.BuildingGraph
            	{
		    	    Nodes = nodes,
		    	    Edges = edges

		    	};
	
		    var option = new JsonSerializerOptions
		    {
		        IncludeFields = true,// 序列化时包含字段
		        WriteIndented = true// 添加缩进
		    };
		    string json = JsonSerializer.Serialize(buildingGraph, option);
			return json;
		}


	    public static void Add(Vector2I wPos, int id, Vector2 pos, Array<int> IdArr) // 添加一个建造节点
	    {
	        _BuildDictionary.Add(wPos, new BuildNodeData(id, wPos, pos, IdArr));
			_IDBuildDictionary.Add(id,Get(wPos));
	    }
		public static BuildNodeData Get(Vector2I wPos) // 通过大坐标获取引用
	    {
	        return _BuildDictionary[wPos];
	    }
		public static BuildNodeData IDGet(int id) // 通过Id获取引用
	    {
	        return _IDBuildDictionary[id];
	    }
		public static void AddRoad(BuildNodeData Build_1, BuildNodeData Build_2) // 服务函数，添加路径
		{
			_RoadGroup.Add(new RoadNodeData(Build_1.ID,Build_2.ID));
			Build_1.IdArr.Add(Build_2.ID);
			Build_2.IdArr.Add(Build_1.ID);
		}
		public static bool ContainsStorageKey(Vector2I wPos) // 查询字典是否包含该Vector2I键
		{
		    return _BuildDictionary.ContainsKey(wPos);
		}
		public static void AddBearWeight(BuildNodeData Build,int BearWeight) // 添加承重
		{
			_BuildBearWeightDictionary.Add(Build,BearWeight + 100);
		}
	    public static void StorageRelationshipClearAll()
	    {
	        _BuildDictionary.Clear();
			_IDBuildDictionary.Clear();
			_RoadGroup.Clear();
			_BuildBearWeightDictionary.Clear();
	    }

	}
}