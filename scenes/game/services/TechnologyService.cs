using Godot;
using SunriseSunset;
using SunriseSunset.Data;
using SunriseSunset.Definitions;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class TechnologyService : Node
	{
        [Signal] public delegate void ResearchBuidlingListChangedEventHandler(Build[] builds);
        [Signal] public delegate void StartResearchEventHandler(Technology technology, Build building);
        [Signal] public delegate void CancelResearchEventHandler(Technology technology);

		[Export(PropertyHint.Dir)] private string TechnologyResourcePath;

		public readonly List<Technology> Technologies = [];

        private readonly HashSet<Build> _reaserchBuildings = [];

        public override void _EnterTree()
        {
            SaveService.GetTechnologies = GetTechnologyDatas;
            InitTechnologyResources();
        }

        /// <summary>
        /// 注册科技建筑。
        /// </summary>
        /// <param name="building">要注册的建筑</param>
        public void RegisterResearchBuilding(Build building)
        {
            _reaserchBuildings.Add(building);
            EmitSignal(SignalName.ResearchBuidlingListChanged, _reaserchBuildings.ToArray());
        }

        /// <summary>
        /// 移除科技建筑。
        /// </summary>
        /// <param name="building">要移除的建筑</param>
        public void RemoveResearchBuilding(Build building)
        {
            _reaserchBuildings.Remove(building);
            EmitSignal(SignalName.ResearchBuidlingListChanged, _reaserchBuildings.ToArray());
        }

        public void StartResearchTechnology(Technology technology, Build building)
        {
            EmitSignal(SignalName.StartResearch, technology, building);
        }

        public void CancelResearchTechnology(Technology technology)
        {
            EmitSignal(SignalName.CancelResearch, technology);
        }

        // 加载并初始化科技资源
        private void InitTechnologyResources()
        {
            string[] files = ResourceLoader.ListDirectory(TechnologyResourcePath);
            foreach (string file in files)
            {
                // 加载资源
                Technology technology = ResourceLoader.Load<Technology>(TechnologyResourcePath.PathJoin(file));
                Technologies.Add(technology);

                if (technology.FrontierTechnology != null)
                    technology.FrontierTechnology.OnUnlocked += technology.SetStateToUnlockable;
                else
                    technology.SetStateToUnlockable();

                // 应用存档数据
                Dictionary<string, TechnologyData> datas = SaveService.CurrentSave?.Technologies;
                if (datas != null)
                {
                    foreach ((string path, TechnologyData data) in datas)
                    {
                        Technologies
                            .Where(tech => tech.ResourcePath == path)
                            .ToList()
                            .ForEach(tech => tech.ApplyData(data));
                    } 
                }

                // 退出场景时清空资源实例的订阅
                TreeExiting += () => technology.ClearAllSubscriptions();
            }
        }

        // 获取科技数据
        private Dictionary<string, TechnologyData> GetTechnologyDatas()
        {
            return Technologies
                .Where(tech => tech.State != Technology.LockState.Locking)
                .ToList()
                .ToDictionary(tech => tech.ResourcePath, tech => new TechnologyData(tech));
        }
    }
}
