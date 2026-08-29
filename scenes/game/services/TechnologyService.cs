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
		[Export(PropertyHint.Dir)] private string TechnologyResourcePath;

		public readonly List<Technology> Technologies = [];
		public readonly HashSet<Technology> UnlockableTechnologies = [];

        public override void _EnterTree()
        {
            SaveService.GetTechnologies = GetTechnologyDatas;
            InitTechnologyResources();
        }

        private void InitTechnologyResources()
        {
            string[] files = ResourceLoader.ListDirectory(TechnologyResourcePath);
            foreach (string file in files)
            {
                Technology technology = ResourceLoader.Load<Technology>(TechnologyResourcePath.PathJoin(file));
                Technologies.Add(technology);

                technology.OnUnlocked += () => UnlockableTechnologies.Remove(technology);

                if (technology.FrontierTechnology != null)
                {
                    // 前置科技节点解锁时，自身转为可解锁状态
                    technology.FrontierTechnology.OnUnlocked += () =>
                    {
                        technology.SetStateToUnlockable();
                        UnlockableTechnologies.Add(technology);
                    };
                }
                else
                {
                    // 没有前置科技节点时，直接转为可解锁状态
                    technology.SetStateToUnlockable();
                    UnlockableTechnologies.Add(technology);
                }

                Dictionary<string, TechnologyData> datas = SaveService.CurrentSave?.Technologies;
                foreach ((string path, TechnologyData data) in datas)
                {
                    Technologies
                        .Where(tech => tech.ResourcePath == path)
                        .ToList()
                        .ForEach(tech => tech.ApplyData(data));
                }
            }
        }

        private Dictionary<string, TechnologyData> GetTechnologyDatas()
        {
            return Technologies
                .Where(tech => tech.State != Technology.LockState.Locking)
                .ToList()
                .ToDictionary(tech => tech.ResourcePath, tech => new TechnologyData(tech));
        }
    }
}
