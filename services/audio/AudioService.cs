using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class AudioService : Node, IGlobalService<AudioService>
	{
        private const string AudioRegistryResourcePath = "res://services/audio/AudioRegistry.res";
		public static AudioService Instance { get; private set; }

        private Godot.Collections.Dictionary<AudioID, AudioStream> _streamMap;

        public override void _Ready()
        {
            _streamMap = GD.Load<AudioRegistry>(AudioRegistryResourcePath).Streams;
            Instance = this;
        }
	}
}
