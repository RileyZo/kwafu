// services/DisplayConfigSet.cs
using Godot;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class DisplayConfigSet : ConfigSet
    {
        public const string KEY_DISPLAY_MODE = "display_mode";
        
        // 显示模式常量
        public const int MODE_WINDOWED = 0;
        public const int MODE_FULLSCREEN = 1;
        public const int MODE_MAXIMIZED = 2;
        public const int MODE_BORDERLESS = 3;
        
        public DisplayConfigSet()
        {
            ConfigSetName = "显示设置";
            ConfigSetDescription = "游戏显示相关配置";
            
            AddConfigItem<int>(
                KEY_DISPLAY_MODE, 
                "显示模式", 
                "选择游戏窗口显示模式 (0:窗口, 1:全屏, 2:最大化, 3:无边框窗口)", 
                MODE_WINDOWED,
                true
            );
        }

        // 数据访问方法
        public int GetDisplayMode() => GetValue<int>(KEY_DISPLAY_MODE);
        public void SetDisplayMode(int mode) => SetValue(KEY_DISPLAY_MODE, mode);
        
        //应用显示配置到游戏
        public void Apply()
        {
            int mode = GetDisplayMode();
            
            ApplyDisplayMode(mode);
        }
        
        // 应用显示模式
        private void ApplyDisplayMode(int mode)
        {
            switch (mode)
            {
                case MODE_WINDOWED:
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                    DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                    break;
                    
                case MODE_FULLSCREEN:
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
                    break;
                    
                case MODE_MAXIMIZED:
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Maximized);
                    DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                    break;
                    
                case MODE_BORDERLESS:
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                    DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, true);
                    DisplayServer.WindowSetSize(DisplayServer.ScreenGetSize());
                    DisplayServer.WindowSetPosition(new Vector2I(0, 0));
                    break;
                    
                default:
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                    DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                    break;
            }
        }
        
        // 重置所有显示配置
        public void ResetAll()
        {
            ResetDisplayMode();

        }
        
        public void ResetDisplayMode() => ResetToDefault(KEY_DISPLAY_MODE);
	}
}