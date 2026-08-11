// services/ConfigService/config_sets/AudioConfigSet.cs
using Godot;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class AudioConfigSet : ConfigSet
    {
        public const string KEY_MUSIC_VOLUME = "music_volume";
        public const string KEY_SFX_VOLUME = "sfx_volume";
        
        private const string MASTER_BUS = "Master";
        private const string MUSIC_BUS = "Music";
        private const string SFX_BUS = "SFX";
        
        private static bool _busesInitialized = false;
        
        public AudioConfigSet()
        {
            ConfigSetName = "音频设置";
            ConfigSetDescription = "游戏音频相关配置";
            SetKey = "audio";
            
            AddSliderConfigItem(
                KEY_MUSIC_VOLUME,
                "音乐音量",
                "音乐音量大小 (0.0 - 1.0)",
                0.7f,
                0f, 1f, 0.01f,
                true
            );
            
            AddSliderConfigItem(
                KEY_SFX_VOLUME,
                "音效音量",
                "音效音量大小 (0.0 - 1.0)",
                0.9f,
                0f, 1f, 0.01f,
                true
            );
        }

        public float GetMusicVolume() => GetValue<float>(KEY_MUSIC_VOLUME);
        public void SetMusicVolume(float volume) => SetValue(KEY_MUSIC_VOLUME, volume);
        public float GetSfxVolume() => GetValue<float>(KEY_SFX_VOLUME);
        public void SetSfxVolume(float volume) => SetValue(KEY_SFX_VOLUME, volume);
        public void ResetMusicVolume() => ResetToDefault(KEY_MUSIC_VOLUME);
        public void ResetSfxVolume() => ResetToDefault(KEY_SFX_VOLUME);
        
        private void EnsureBusesExist()
        {
            if (_busesInitialized) return;
            
            EnsureBusExists(MASTER_BUS);
            EnsureBusExists(MUSIC_BUS);
            EnsureBusExists(SFX_BUS);
            
            _busesInitialized = true;
        }
        
        private void EnsureBusExists(string busName)
        {
            AudioServer.GetBusIndex(busName);
        }
        
        public override void Apply()
        {
            EnsureBusesExist();
            
            ApplyVolumeToBus(MUSIC_BUS, GetMusicVolume());
            ApplyVolumeToBus(SFX_BUS, GetSfxVolume());
        }
        
        private void ApplyVolumeToBus(string busName, float volume)
        {
            int busIndex = AudioServer.GetBusIndex(busName);
            float dbVolume = Mathf.LinearToDb(volume);
            AudioServer.SetBusVolumeDb(busIndex, dbVolume);
        }
        
        public override void ResetAllToDefaults()
        {
            ResetMusicVolume();
            ResetSfxVolume();
            Apply();
        }
    }
}