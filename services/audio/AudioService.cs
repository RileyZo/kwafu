using Godot;
using Godot.Collections;

namespace SunriseSunset
{
	public partial class AudioService : Node, IGlobalService<AudioService>
	{
        public static AudioService Instance { get; private set; }

        private const string AudioRegistryResourcePath = "res://services/audio/AudioRegistry.tres";
		private const string MusicBusName = "Music";
		private const string SfxBusName = "SFX";

		// 音效播放器池大小
		private const int SfxPlayerCount = 16;

		// 音频流字典
		private Dictionary<AudioID, AudioStream> _streamMap;

		private ObjectPool<AudioStreamPlayer> _sfxPlayerPool;
		private AudioStreamPlayer _musicPlayer;

		private bool _isMusicLooping;

		// 初始化
		public override void _Ready()
		{
			Instance = this;

			LoadAudioRegistry();
			CreateSfxPlayerPool();
			CreateMusicPlayer();
		}

		// 加载音频库
		private void LoadAudioRegistry()
		{
			AudioRegistry registry = GD.Load<AudioRegistry>(AudioRegistryResourcePath);
	
			_streamMap = registry.Streams;
		}

		// 创建音效初始化对象池
		private void CreateSfxPlayerPool()
		{
			_sfxPlayerPool = new ObjectPool<AudioStreamPlayer>(
				SfxPlayerCount,
				() =>
				{
					var player = new AudioStreamPlayer
					{
						Bus = SfxBusName,
					};
					player.Finished += () => _sfxPlayerPool.Return(player);			// 播放完成后自动回归对象池
					AddChild(player);
					return player;
				}
			);
		}

		// 创建音乐播放器节点
		private void CreateMusicPlayer()
		{
			_musicPlayer = new AudioStreamPlayer
			{
				Name = "MusicPlayer",
				Bus = MusicBusName,
			};

			AddChild(_musicPlayer);
			_musicPlayer.Finished += () =>
			{
				if (_isMusicLooping) _musicPlayer.Play();
			};
		}

		// 根据ID获取音频流
		private AudioStream GetStream(AudioID audioID)
		{
			_streamMap.TryGetValue(audioID, out AudioStream stream);
			return stream;
		}

		/// <summary>
		/// 播放音效。
		/// </summary>
		/// <param name="audioID">要播放的音频ID。</param>
		public async void PlaySfx(AudioID audioID)//播放音效
		{
			AudioStream stream = GetStream(audioID);
			AudioStreamPlayer player = await _sfxPlayerPool.RentAsync();
			player.Stream = stream;
			player.Play();
		}

		/// <summary>
		/// 播放音乐。
		/// </summary>
		/// <param name="audioID">要播放的音频ID。</param>
		/// <param name="loop">是否循环播放。</param>
		public void PlayMusic(AudioID audioID, bool loop)//播放音乐
		{
			AudioStream stream = GetStream(audioID);

			_musicPlayer.Stop();
			_isMusicLooping = loop;
			_musicPlayer.Stream = stream;
			_musicPlayer.Play();
		}

		/// <summary>
		/// 停止播放当前音乐。
		/// </summary>
		public void StopMusic()//停止播放音乐
		{
			_isMusicLooping = false;
			_musicPlayer.Stop();
		}

		/// <summary>
		/// 暂停或继续当前音乐。
		/// </summary>
		/// <param name="paused">true 暂停音乐，false 继续播放。</param>
		public void SetMusicPaused(bool paused)//暂停或继续音乐
		{
			_musicPlayer.StreamPaused = paused;
		}

		/// <summary>
		/// 检查音乐是否正在播放。
		/// </summary>
		/// <returns>如果音乐正在播放则返回 true，否则返回 false。</returns>
		public bool IsMusicPlaying()//检查音乐是否在播放
		{
			return _musicPlayer.Playing;
		}
	}
}