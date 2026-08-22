using Godot;
using SunriseSunset;
using static SunriseSunset.GenerateBuild;
using static SunriseSunset.StorageRelationship;

namespace SunriseSunset
{
	public static class MainInteraction
	{
		public static string GetBuildingGraph(int _BuildNumb)
		{
			GeneratesBd(_BuildNumb); // 生成建筑点
			GeneratesRd(); // 生成初始路径
			PollingConnectAsync(); // 补全路径
			SetBearWeight(); // 挂载承重
			
			string json = Serialization(); // 序列化

			GenerateBuildClearAll();
			StorageRelationshipClearAll();
			return json;
		}
		
	}
}
