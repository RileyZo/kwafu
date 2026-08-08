using Godot;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
    public static class ConfigService
    {
        private static Dictionary<string, ConfigItem> _configItems = new();
        private static Dictionary<string, Variant> _stagedValues = new();
        private static Dictionary<string, Variant> _hardcodedDefaults = new();
        private static bool _isInitialized = false;
        private static string _configPath = "user://configs.json";

        // 静态事件
        public static event System.Action<string, Variant> ConfigValueChanged;
        public static event System.Action<string, Variant> ConfigStaged;

        // 初始化方法
        public static void Initialize()
        {
            if (_isInitialized) return;

            //先注册初始化配置项默认值
            RegisterHardcodedDefaults();
            
            // 2. 初始化配置项
            InitializeDefaults();
            
            // 3. 备份初始化配置项默认值
            foreach (var kvp in _configItems)
            {
                _hardcodedDefaults[kvp.Key] = kvp.Value.Value;
            }
            
            // 4. 加载配置文件
            LoadConfigs();
            
            _isInitialized = true;

            // 5. 应用显示模式
            ApplyDisplayMode();
        }

        private static void RegisterHardcodedDefaults()
        {
            // 所有配置项的默认值都在这里定义
            _hardcodedDefaults["display_mode"] = Variant.From(0); // 0 = 窗口模式
            // 可以添加更多默认值
        }

        private static void InitializeDefaults()
        {
            foreach (var kvp in _hardcodedDefaults)
            {
                string key = kvp.Key;
                Variant defaultValue = kvp.Value;
                
                switch (key)
                {
                    case "display_mode":
                        AddConfig<int>("display_mode", "显示模式", "窗口或全屏", defaultValue.As<int>());
                        break;
                    //可以添加更多配置项
                }
            }
        }

        // 应用显示模式
        public static void ApplyDisplayMode()
        {
            int mode = GetValue<int>("display_mode", 0);
            SetDisplayMode(mode);
        }

        // 设置显示模式
        public static void SetDisplayMode(int mode)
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
        public static int GetCurrentDisplayMode()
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

        private static void OnConfigItemValueChanged(string key, Variant newValue)
        {
            ConfigValueChanged?.Invoke(key, newValue);

            if (key == "display_mode")
            {
                SetDisplayMode(newValue.As<int>());
            }
        }

        public static void AddConfig<[MustBeVariant] T>(string key, string name, string description, T defaultValue, bool showInSettings = true)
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

        public static ConfigItem GetConfig(string key)
        {
            _configItems.TryGetValue(key, out var item);
            return item;
        }

        public static T GetValue<[MustBeVariant] T>(string key, T defaultValue = default)
        {
            if (_configItems.TryGetValue(key, out var item))
                return item.GetValue<T>();
            return defaultValue;
        }

        public static void SetValue<[MustBeVariant] T>(string key, T newValue)
        {
            if (_configItems.TryGetValue(key, out var item))
            {
                var variantValue = Variant.From(newValue);
                _stagedValues[key] = variantValue;
                item.SetValue(newValue);
                ConfigStaged?.Invoke(key, variantValue);
            }
        }

        public static void SetValueFromObject(string key, object value)
        {
            if (_configItems.TryGetValue(key, out var item))
            {
                var variantValue = Variant.From(value);
                _stagedValues[key] = variantValue;
                item.Value = variantValue;
                ConfigStaged?.Invoke(key, variantValue);
            }
        }

        public static void ApplyStagedChanges()//应用短暂的配置更改
        {
            ApplyDisplayMode();
        }

        public static void SaveConfigs()
        {
                var data = new Godot.Collections.Dictionary<string, Variant>();

                foreach (var kvp in _configItems)
                {
                    data[kvp.Key] = kvp.Value.Value;
                }

                string json = Json.Stringify(data);

                using var file = FileAccess.Open(_configPath, FileAccess.ModeFlags.Write);
                file.StoreString(json);

                _stagedValues.Clear();
        }

        public static void LoadConfigs()
        {
            if (!FileAccess.FileExists(_configPath))
            {
                return;
            }
            
            using var file = FileAccess.Open(_configPath, FileAccess.ModeFlags.Read);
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

        //恢复默认值
        public static void ResetAllToDefaults()
        {
            foreach (var kvp in _hardcodedDefaults)
            {
                if (_configItems.TryGetValue(kvp.Key, out var item))
                {
                    item.Value = kvp.Value;
                }
            }
            _stagedValues.Clear();
            ApplyDisplayMode();
        }

        // 重置单个配置为硬编码默认值
        public static void ResetToDefault(string key)
        {
            if (_hardcodedDefaults.TryGetValue(key, out var defaultValue))
            {
                if (_configItems.TryGetValue(key, out var item))
                {
                    item.Value = defaultValue;
                    _stagedValues.Remove(key);
                }
            }
        }

        public static bool HasStagedChanges()
        {
            return _stagedValues.Count > 0;
        }

        public static Dictionary<string, Variant> GetStagedChanges()
        {
            return new Dictionary<string, Variant>(_stagedValues);
        }

        public static IEnumerable<(string Key, ConfigItem Item)> GetDisplayableItems()
        {
            foreach (var kvp in _configItems)
                if (kvp.Value.ShowInSettings)
                    yield return (kvp.Key, kvp.Value);
        }

        public static bool IsInitialized => _isInitialized;
    }
}