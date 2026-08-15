using Godot;
using SunriseSunset;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class MigrateManager : Node2D
	{
		[Export] public PackedScene MigrateTreeScene;
		[Export] public float SurfaceHeight;
    }
}
