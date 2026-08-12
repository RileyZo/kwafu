using Godot;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class DisplayConfigSet : ConfigSet
    {
        public const string KEY_DISPLAY_MODE = "display_mode";
        public const string KEY_FPS_LIMIT = "fps_limit";

        public const int MODE_WINDOWED = 0;
        public const int MODE_MAXIMIZED = 1;
        public const int MODE_BORDERLESS = 2;
        public const int MODE_EXCLUSIVE_FULLSCREEN = 3;

        public const int FPS_UNLIMITED = 0;
        public const int FPS_30 = 30;
        public const int FPS_60 = 60;
        public const int FPS_120 = 120;

        private static readonly Vector2I PreferredWindowSize = new Vector2I(1920, 1080);
        private const int WindowMargin = 32;

        [Export] private Vector2I _windowedSize = new Vector2I(1280, 720);
        [Export] private Vector2I _windowedPosition = new Vector2I(100, 100);

        private bool _hasSavedWindowState;

        public DisplayConfigSet()
        {
            ConfigSetName = "显示设置";
            ConfigSetDescription = "游戏显示和帧率相关配置";
            SetKey = "display";

            AddDropdownConfigItem<int>(
                KEY_DISPLAY_MODE,
                "显示模式",
                "选择游戏窗口显示模式",
                MODE_MAXIMIZED,
                GetDisplayModeOptions(),
                true
            );

            AddDropdownConfigItem<int>(
                KEY_FPS_LIMIT,
                "最大帧率",
                "限制游戏的最大帧率",
                FPS_UNLIMITED,
                GetFpsLimitOptions(),
                true
            );
        }

        public int GetDisplayMode()
        {
            return GetValue<int>(KEY_DISPLAY_MODE);
        }

        public void SetDisplayMode(int mode)
        {
            SetValue(KEY_DISPLAY_MODE, mode);
        }

        public void ResetDisplayMode()
        {
            ResetToDefault(KEY_DISPLAY_MODE);
        }

        public int GetFpsLimit()
        {
            return GetValue<int>(KEY_FPS_LIMIT);
        }

        public void SetFpsLimit(int fps)
        {
            SetValue(KEY_FPS_LIMIT, fps);
        }

        public void ResetFpsLimit()
        {
            ResetToDefault(KEY_FPS_LIMIT);
        }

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
            ApplyDisplayMode(GetDisplayMode());
            ApplyFpsLimit(GetFpsLimit());
        }

        private void ApplyFpsLimit(int fpsLimit)
        {
            Engine.MaxFps = fpsLimit;
        }

        private Rect2I GetCurrentScreenUsableRect()
        {
            int screen = DisplayServer.WindowGetCurrentScreen();
            Rect2I usableRect = DisplayServer.ScreenGetUsableRect(screen);

            if (usableRect.Size.X <= 0 || usableRect.Size.Y <= 0)
            {
                usableRect = new Rect2I(DisplayServer.ScreenGetPosition(screen),DisplayServer.ScreenGetSize(screen));
            }

            return usableRect;
        }

        private Vector2I GetMaximumWindowSize(Rect2I usableRect)
        {
            int maximumWidth = Math.Max(1, usableRect.Size.X - WindowMargin * 2);
            int maximumHeight = Math.Max(1, usableRect.Size.Y - WindowMargin * 2);

            return new Vector2I(maximumWidth, maximumHeight);
        }

        private Vector2I FitWindowSizeToScreen(Vector2I requestedSize, Rect2I usableRect, bool preserveAspectRatio)
        {
            Vector2I maximumSize = GetMaximumWindowSize(usableRect);
            int requestedWidth = Math.Max(1, requestedSize.X);
            int requestedHeight = Math.Max(1, requestedSize.Y);

            if (!preserveAspectRatio)
            {
                return new Vector2I
                (
                    Math.Min(requestedWidth, maximumSize.X),
                    Math.Min(requestedHeight, maximumSize.Y)
                );
            }

            float widthScale = (float)maximumSize.X / requestedWidth;
            float heightScale = (float)maximumSize.Y / requestedHeight;
            float scale = Math.Min(1.0f, Math.Min(widthScale, heightScale));

            return new Vector2I
            (
                Math.Max(1, Mathf.FloorToInt(requestedWidth * scale)),
                Math.Max(1, Mathf.FloorToInt(requestedHeight * scale))
            );
        }

        private Vector2I GetCenteredPosition(Vector2I windowSize, Rect2I usableRect)
        {
            return usableRect.Position + (usableRect.Size - windowSize) / 2;
        }

        private Vector2I ClampWindowPosition(Vector2I position, Vector2I windowSize, Rect2I usableRect)
        {
            int minimumX = usableRect.Position.X;
            int minimumY = usableRect.Position.Y;
            int maximumX = usableRect.Position.X + usableRect.Size.X - windowSize.X;
            int maximumY = usableRect.Position.Y + usableRect.Size.Y - windowSize.Y;

            maximumX = Math.Max(minimumX, maximumX);
            maximumY = Math.Max(minimumY, maximumY);

            return new Vector2I
            (
                Math.Clamp(position.X, minimumX, maximumX),
                Math.Clamp(position.Y, minimumY, maximumY)
            );
        }

        private void SaveCurrentWindowState()
        {
            if (DisplayServer.WindowGetMode() != DisplayServer.WindowMode.Windowed)
            {
                return;
            }

            _windowedSize = DisplayServer.WindowGetSize();
            _windowedPosition = DisplayServer.WindowGetPosition();
            _hasSavedWindowState = true;
        }

        private void ApplyWindowedMode()
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
            DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);

            Rect2I usableRect = GetCurrentScreenUsableRect();
            Vector2I targetSize;
            Vector2I targetPosition;

            if (_hasSavedWindowState)
            {
                targetSize = FitWindowSizeToScreen(_windowedSize, usableRect, false);
                targetPosition = ClampWindowPosition(_windowedPosition, targetSize, usableRect);
            }
            else
            {
                targetSize = FitWindowSizeToScreen(PreferredWindowSize, usableRect, true);
                targetPosition = GetCenteredPosition(targetSize, usableRect);
            }

            DisplayServer.WindowSetSize(targetSize);
            DisplayServer.WindowSetPosition(targetPosition);

            _windowedSize = targetSize;
            _windowedPosition = targetPosition;
            _hasSavedWindowState = true;
        }

        private void ApplyDisplayMode(int mode)
        {
            switch (mode)
            {
                case MODE_WINDOWED:
                    ApplyWindowedMode();
                    break;

                case MODE_MAXIMIZED:
                    SaveCurrentWindowState();
                    DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.Borderless, false);
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Maximized);
                    break;

                case MODE_BORDERLESS:
                    SaveCurrentWindowState();
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
                    break;

                case MODE_EXCLUSIVE_FULLSCREEN:
                    SaveCurrentWindowState();
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.ExclusiveFullscreen);
                    break;

                default:
                    ApplyWindowedMode();
                    break;
            }
        }

        public override void ResetAllToDefaults()
        {
            ResetDisplayMode();
            ResetFpsLimit();
            Apply();
        }
    }
}