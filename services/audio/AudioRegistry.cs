using Godot;
using Godot.Collections;

namespace SunriseSunset
{
	[GlobalClass]
	public partial class AudioRegistry : Resource
	{
		[Export] public Dictionary<AudioID, AudioStream> Streams = [];
	}
}