using System.Collections.Generic;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class TechTreeManagement : Control
	{
		Texture2D StartIcon = ResourceLoader.Load<Texture2D>("res://scenes/game/hud/technology/keji0.png");
		Texture2D WoodIcon = ResourceLoader.Load<Texture2D>("res://scenes/game/hud/technology/keji1.png");
		Texture2D StoneIcon = ResourceLoader.Load<Texture2D>("res://scenes/game/hud/technology/keji2.png");
		Texture2D FoodIcon = ResourceLoader.Load<Texture2D>("res://scenes/game/hud/technology/keji3.png");
		Texture2D BuildIcon = ResourceLoader.Load<Texture2D>("res://scenes/game/hud/technology/keji4.png");
		private Dictionary<TechKey, int> nodeNameDict = new();
		private struct TechKey
		{
		    public int GroupId;    // 科技分组，比如军事/工业/能源
		    public int TechId;     // 组内编号
		}
		public override void _Ready()
		{
			TechKey key1 = new TechKey { GroupId = 1, TechId = 2 };
			nodeNameDict.Add(key1, 1);
		}
		
	}
}
