using Godot;
using SunriseSunset;
using SunriseSunset.Data;
using System.Collections.Generic;

namespace SunriseSunset.Data
{
    public class GameData
    {
        public MigrationPlanet MigrationPlanet;
        public Region[] Regions;
        public Dictionary<string, TechnologyData> Technologies;
    }
}
