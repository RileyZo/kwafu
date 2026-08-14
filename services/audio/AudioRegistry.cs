using Godot;
using Godot.Collections;
using SunriseSunset;
using System;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class AudioRegistry : Resource
	{
		[Export] public Dictionary<AudioID, AudioStream> Streams = [];
	}
}