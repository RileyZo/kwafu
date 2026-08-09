// services/AudioConfigSet.cs
using Godot;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class AudioConfigSet : ConfigSet
    {
        //配置键名
        public const string KEY_MUSIC_VOLUME = "music_volume";
        public const string KEY_SFX_VOLUME = "sfx_volume";
        
        //音频总线名称
        private const string MASTER_BUS = "Master";
        private const string MUSIC_BUS = "Music";
        private const string SFX_BUS = "SFX";
        
        private static bool _busesInitialized = false;
        
        public AudioConfigSet()
        {
            ConfigSetName = "音频设置";
            ConfigSetDescription = "游戏音频相关配置";
            
            AddConfigItem<float>(
                KEY_MUSIC_VOLUME,
                "音乐音量",
                "音乐音量大小 (0.0 - 1.0)",
                0.5f,
                true
            );
            
            AddConfigItem<float>(
                KEY_SFX_VOLUME,
                "音效音量",
                "音效音量大小 (0.0 - 1.0)",
                0.5f,
                true
            );
        }

        //数据访问方法
        public float GetMusicVolume() => GetValue<float>(KEY_MUSIC_VOLUME);
        public void SetMusicVolume(float volume) => SetValue(KEY_MUSIC_VOLUME, volume);
        
        public float GetSfxVolume() => GetValue<float>(KEY_SFX_VOLUME);
        public void SetSfxVolume(float volume) => SetValue(KEY_SFX_VOLUME, volume);
        
        //重置方法
        public void ResetMusicVolume() => ResetToDefault(KEY_MUSIC_VOLUME);
        public void ResetSfxVolume() => ResetToDefault(KEY_SFX_VOLUME);
        
        
        private void EnsureBusExists(string busName)
        {
            try
            {
                AudioServer.GetBusIndex(busName);
            }
            catch
            {
                AudioServer.AddBus();
                int newIndex = AudioServer.BusCount - 1;
                AudioServer.SetBusName(newIndex, busName);
            }
        }
        
        //应用音频配置
        public void Apply()
        {
            float music = GetMusicVolume();
            float sfx = GetSfxVolume();
            
            ApplyVolumeToBus(MUSIC_BUS, music);
            ApplyVolumeToBus(SFX_BUS, sfx);
        }
        
        //应用音量到指定总线
        private void ApplyVolumeToBus(string busName, float volume)
        {

			int busIndex = AudioServer.GetBusIndex(busName);
			float dbVolume = Mathf.LinearToDb(volume);
			AudioServer.SetBusVolumeDb(busIndex, dbVolume);
            
        }
        
        //重置所有
        public void ResetAll()
        {
            ResetMusicVolume();
            ResetSfxVolume();
        }
    }
}