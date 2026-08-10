using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class FpsLimitConfigSet : ConfigSet
    {
        public const string KEY_FPS_LIMIT = "fps_limit";
        
        public const int FPS_UNLIMITED = 0;
        public const int FPS_30 = 30;
        public const int FPS_60 = 60;
        public const int FPS_120 = 120;
        
        public FpsLimitConfigSet()
        {
            ConfigSetName = "帧率设置";
            ConfigSetDescription = "游戏帧率相关配置";

            AddDropdownConfigItem<int>(
                KEY_FPS_LIMIT,
                "最大帧率",
                "限制游戏的最大帧率",
                FPS_UNLIMITED,
                GetFpsLimitOptions(),
                true
            );
        }

        public int GetFpsLimit() => GetValue<int>(KEY_FPS_LIMIT);
        public void SetFpsLimit(int fps) => SetValue(KEY_FPS_LIMIT, fps);
        public void ResetFpsLimit() => ResetToDefault(KEY_FPS_LIMIT);

        public static List<KeyValuePair<string, int>> GetFpsLimitOptions()
        {
            return new List<KeyValuePair<string, int>>
            {
                new KeyValuePair<string, int>("无限制", FPS_UNLIMITED),
                new KeyValuePair<string, int>("30 FPS", FPS_30),
                new KeyValuePair<string, int>("60 FPS", FPS_60),
                new KeyValuePair<string, int>("120 FPS", FPS_120)
            };
        }
        
        public override void Apply()
        {
            int fpsLimit = GetFpsLimit();
            Engine.MaxFps = fpsLimit <= 0 ? 0 : fpsLimit;
        }
        
        public override void ResetAllToDefaults()
        {
            ResetFpsLimit();
            Apply();
        }
    }
}