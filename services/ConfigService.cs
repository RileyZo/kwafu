using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class ConfigService : Node
    {
        public static ConfigService Instance { get; private set; }

        private Dictionary<string, ConfigItem> _configItems = new();
        private bool _isInitialized = false;

        [Signal] public delegate void ConfigValueChangedEventHandler(string key, Variant newValue);

        public override void _Ready()
        {
            Instance = this;
            InitializeDefaults();
            LoadConfigs();
            _isInitialized = true;
            //ApplyDisplayMode();
        }

        public override void _Notification(int what)
        {
            if (what == NotificationPredelete || what == NotificationExitTree)
            {
                SaveConfigs();
            }
        }

        private void InitializeDefaults()
        {
            //想加什么自己填
            if (!_configItems.ContainsKey("display_mode"))
                AddConfig<int>("display_mode", "显示模式", "窗口或全屏", 0); // 0=窗口, 1=全屏
        }

        // 应用显示模式
        public void ApplyDisplayMode()
        {
            int mode = GetValue<int>("display_mode", 0);
            SetDisplayMode(mode);
        }

        // 设置显示模式
        public void SetDisplayMode(int mode)
        {
            switch (mode)
            {
                case 0:
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Windowed);
                    break;
                case 1:
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
                    break;
                case 2:
                    DisplayServer.WindowSetMode(DisplayServer.WindowMode.Maximized);
                    break;
            }
        }

        // 获取当前显示模式
        public int GetCurrentDisplayMode()
        {
            var currentMode = DisplayServer.WindowGetMode();
            switch (currentMode)
            {
                case DisplayServer.WindowMode.Windowed:
                    return 0;
                case DisplayServer.WindowMode.Fullscreen:
                    return 1;
                case DisplayServer.WindowMode.Maximized:
                    return 2;
                default:
                    return 0;
            }
        }

        private void OnConfigItemValueChanged(string key, Variant newValue)
        {
            EmitSignal(SignalName.ConfigValueChanged, key, newValue);
            
            // 如果显示模式改变，立即应用
            if (key == "display_mode")
            {
                SetDisplayMode(newValue.As<int>());
            }
            
            // 配置改变时自动保存
            SaveConfigs();
        }

        public void AddConfig<[MustBeVariant] T>(string key, string name, string description, T defaultValue, bool showInSettings = true)
        {
            if (_configItems.ContainsKey(key))
            {
                _configItems.Remove(key);
            }

            var item = new ConfigItem
            {
                Name = name,
                Description = description,
                ShowInSettings = showInSettings,
                Value = Variant.From(defaultValue)
            };

            item.ValueChanged += (newVal) => OnConfigItemValueChanged(key, newVal);
            _configItems[key] = item;
        }

        public ConfigItem GetConfig(string key)
        {
            _configItems.TryGetValue(key, out var item);
            return item;
        }

        public T GetValue<[MustBeVariant] T>(string key, T defaultValue = default)
        {
            if (_configItems.TryGetValue(key, out var item))
                return item.GetValue<T>();
            return defaultValue;
        }

        public void SetValue<[MustBeVariant] T>(string key, T newValue)
        {
            if (_configItems.TryGetValue(key, out var item))
                item.SetValue(newValue);
        }

        public void SetValueFromObject(string key, object value)
        {
            if (_configItems.TryGetValue(key, out var item))
                item.Value = Variant.From(value);
        }

        public IEnumerable<(string Key, ConfigItem Item)> GetDisplayableItems()
        {
            foreach (var kvp in _configItems)
                if (kvp.Value.ShowInSettings)
                    yield return (kvp.Key, kvp.Value);
        }

        public void SaveConfigs()
        {

            string path = "user://configs.json";
            var data = new Godot.Collections.Dictionary<string, Variant>();

            foreach (var kvp in _configItems)
            {
                data[kvp.Key] = kvp.Value.Value;
            }

            string json = Json.Stringify(data);
            
            using var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
            file.StoreString(json);

        }

        public void LoadConfigs()
        {
            string path = "user://configs.json";

            using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
            string json = file.GetAsText();
            var data = Json.ParseString(json);

            var dict = data.AsGodotDictionary();
            int loadedCount = 0;
                
            foreach (var key in dict.Keys)
            {
                string strKey = key.AsString();
                if (_configItems.TryGetValue(strKey, out var item))
                {
                    item.Value = dict[key];
                    loadedCount++;
                }
            }
        }
    }
}