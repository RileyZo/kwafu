// services/FpsLimitConfigSet.cs
using Godot;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class FpsLimitConfigSet : ConfigSet
    {
        // ============ 配置键名 ============
        public const string KEY_FPS_LIMIT = "fps_limit";
        
        // ============ 帧率上限常量 ============
        public const int FPS_UNLIMITED = 0;
        public const int FPS_30 = 30;
        public const int FPS_60 = 60;
        public const int FPS_120 = 120;
        
        public FpsLimitConfigSet()
        {
            ConfigSetName = "帧率设置";
            ConfigSetDescription = "游戏帧率相关配置";
            
            AddConfigItem<int>(
                KEY_FPS_LIMIT,
                "最大帧率",
                "限制游戏的最大帧率 (30, 60, 120, 无限制)",
                FPS_30,
                true
            );
        }

        // ============ 数据访问方法 ============
        public int GetFpsLimit() => GetValue<int>(KEY_FPS_LIMIT);
        public void SetFpsLimit(int fps) => SetValue(KEY_FPS_LIMIT, fps);
        public void ResetFpsLimit() => ResetToDefault(KEY_FPS_LIMIT);
        
        // ============ 应用帧率配置 ============
        public void Apply()
        {
            ApplyFpsLimit(GetFpsLimit());
        }
        
        // ============ 应用帧率上限 ============
        private void ApplyFpsLimit(int fpsLimit)
        {
            if (fpsLimit <= 0)
            {
                Engine.MaxFps = 0;
            }
            else
            {
                Engine.MaxFps = fpsLimit;
            }
        }
        
        // ============ 重置所有 ============
        public void ResetAll()
        {
            ResetFpsLimit();
        }
        
        // ============ 获取帧率显示名称（用于UI） ============
        public static string GetFpsDisplayName(int fps)
        {
            return fps switch
            {
                
                FPS_30 => "30 FPS",
                FPS_60 => "60 FPS",
                FPS_120 => "120 FPS",
				FPS_UNLIMITED => "无限制",
                _ => $"{fps} FPS"
            };
        }
        
        // ============ 获取所有帧率选项（用于UI下拉菜单） ============
        public static int[] GetAllFpsOptions()
        {
            return new int[]
            {
                FPS_30,
                FPS_60,
                FPS_120,
				FPS_UNLIMITED
            };
        }
    }
}