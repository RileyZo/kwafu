// services/config_sets/DisplayConfigSet.cs
using Godot;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class DisplayConfigSet : ConfigSet
    {
        public const string KEY_DISPLAY_MODE = "display_mode";
        
        public const int MODE_WINDOWED = 0;
        public const int MODE_MAXIMIZED = 1;
        public const int MODE_BORDERLESS = 2;
        public const int MODE_EXCLUSIVE_FULLSCREEN = 3;
        
        [Export] private Vector2I _windowedSize = new Vector2I(1280, 720);
        [Export] private Vector2I _windowedPosition = new Vector2I(100, 100);
        private bool _hasSavedWindowState = false;
        
        public DisplayConfigSet()
        {
            ConfigSetName = "显示设置";
            ConfigSetDescription = "游戏显示相关配置";
            SetKey = "display";
            
            AddDropdownConfigItem<int>(
                KEY_DISPLAY_MODE, 
                "显示模式", 
                "选择游戏窗口显示模式", 
                MODE_MAXIMIZED,
                GetDisplayModeOptions(),
                true
            );
        }

        public int GetDisplayMode() => GetValue<int>(KEY_DISPLAY_MODE);
        public void SetDisplayMode(int mode) => SetValue(KEY_DISPLAY_MODE, mode);
        public void ResetDisplayMode() => ResetToDefault(KEY_DISPLAY_MODE);
        
        public static List<KeyValuePair<string, int>> GetDisplayModeOptions()
        {
            return new List<KeyValuePair<string, int>>
            {
                new KeyValuePair<string, int>("窗口", MODE_WINDOWED),
                new KeyValuePair<string, int>("最大化", MODE_MAXIMIZED),
                new KeyValuePair<string, int>("无边框窗口", MODE_BORDERLESS),
                new KeyValuePair<string, int>("独占全屏", MODE_EXCLUSIVE_FULLSCREEN)
            };
        }
        
        public override void Apply()
        {
            int targetMode = GetDisplayMode();
            ApplyDisplayMode(targetMode);
        }
        
        private Vector2I GetCenteredPosition(Vector2I windowSize)
        {
            Vector2I screenSize = DisplayServer.ScreenGetSize();
            int x = (screenSize.X - windowSize.X) / 2;
            int y = (screenSize.Y - windowSize.Y) / 2;
            return new Vector2I(Math.Max(0, x), Math.Max(0, y));
        }
        
        private void ApplyDisplayMode(int mode)
        {
            switch (mode)
            {
                case MODE_WINDOWED:
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                    DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                    
                    if (_hasSavedWindowState)
                    {
                        DisplayServer.WindowSetSize(_windowedSize);
                        DisplayServer.WindowSetPosition(_windowedPosition);
                    }
                    else
                    {
                        Vector2I defaultSize = new Vector2I(1280, 720);
                        Vector2I centeredPos = GetCenteredPosition(defaultSize);
                        DisplayServer.WindowSetSize(defaultSize);
                        DisplayServer.WindowSetPosition(centeredPos);
                        _windowedSize = defaultSize;
                        _windowedPosition = centeredPos;
                        _hasSavedWindowState = true;
                    }
                    break;
                    
                case MODE_MAXIMIZED:
                    if (DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Windowed)
                    {
                        _windowedSize = DisplayServer.WindowGetSize();
                        _windowedPosition = DisplayServer.WindowGetPosition();
                        _hasSavedWindowState = true;
                    }
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Maximized);
                    DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                    break;
                    
                case MODE_BORDERLESS:
                    if (DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Windowed)
                    {
                        _windowedSize = DisplayServer.WindowGetSize();
                        _windowedPosition = DisplayServer.WindowGetPosition();
                        _hasSavedWindowState = true;
                    }
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
                    break;
                    
                case MODE_EXCLUSIVE_FULLSCREEN:
                    if (DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Windowed)
                    {
                        _windowedSize = DisplayServer.WindowGetSize();
                        _windowedPosition = DisplayServer.WindowGetPosition();
                        _hasSavedWindowState = true;
                    }
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
                    break;
                    
                default:
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                    DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                    break;
            }
        }
        
        public override void ResetAllToDefaults()
        {
            ResetDisplayMode();
            Apply();
        }
    }
}