using Godot;
using Godot.Collections;

namespace SunriseSunset
{
	public partial class AudioService : Node, IGlobalService<AudioService>
	{
		private const string AudioRegistryResourcePath = "res://services/audio/AudioRegistry.tres";

		private const string MusicBusName = "Music";//音乐总线
		private const string SfxBusName = "SFX";//音效总线

		private const int SfxPlayerCount = 16;//音效播放器池大小

		public static AudioService Instance { get; private set; }

		private Dictionary<AudioID, AudioStream> _streamMap;//音频id到音频流的映射字典
		private AudioStreamPlayer[] _sfxPlayers;//音效对象池数组
		private int _nextSfxPlayerIndex;//下一个要使用的音效播放器索引
		private AudioStreamPlayer _musicPlayer;//音乐播放器
		private bool _isMusicLooping;//是否要循环播放

		public override void _Ready()
		{
			Instance = this;

			LoadAudioRegistry();//加载音频注册表
			CreateSfxPlayerPool();//创建音效播放吃
			CreateMusicPlayer();//创建音乐播放器
		}

		public override void _ExitTree()
		{
			if (_musicPlayer != null)
			{
				_musicPlayer.Finished -= OnMusicFinished;
			}

			if (Instance == this)
			{
				Instance = null;
			}
		}

		private void LoadAudioRegistry()
		{
			AudioRegistry registry = GD.Load<AudioRegistry>(AudioRegistryResourcePath);
	
			_streamMap = registry.Streams;
		}

		private void CreateSfxPlayerPool()
		{
			_sfxPlayers = new AudioStreamPlayer[SfxPlayerCount];//SfxPlayerCount是16

			for (int i = 0; i < SfxPlayerCount; i++)//创建音效播放器
			{
				AudioStreamPlayer player = new()
				{
					Name = $"SfxPlayer_{i}",
					Bus = SfxBusName,
				};

				AddChild(player);
				_sfxPlayers[i] = player;
			}
		}

		private void CreateMusicPlayer()
		{
			_musicPlayer = new AudioStreamPlayer
			{
				Name = "MusicPlayer",
				Bus = MusicBusName,
			};

			AddChild(_musicPlayer);
			_musicPlayer.Finished += OnMusicFinished;
		}

		private AudioStream GetStream(AudioID audioID)//根据id获取音频流
		{
			_streamMap.TryGetValue(audioID, out AudioStream stream);
			return stream;
		}

		/// <summary>
		/// 播放音效。
		/// </summary>
		/// <param name="audioID">要播放的音频ID。</param>
		public void PlaySfx(AudioID audioID)//播放音效
		{
			AudioStream stream = GetStream(audioID);

			AudioStreamPlayer player = _sfxPlayers[_nextSfxPlayerIndex];
			_nextSfxPlayerIndex = (_nextSfxPlayerIndex + 1) % SfxPlayerCount;

			if (player.Playing)
			{
				player.Stop();
			}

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

		private void OnMusicFinished()
		{
			if (_isMusicLooping)
			{
				_musicPlayer.Play();
			}
		}
	}
}