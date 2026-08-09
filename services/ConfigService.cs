// services/ConfigService.cs
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
    public static class ConfigService
    {
        private static Dictionary<string, ConfigSet> _configSets = new();
        private static Dictionary<string, Variant> _stagedValues = new();
        private static string _configPath = "user://configs.json";
        private static bool _isInitialized = false;

        public static event Action<string, Variant> ConfigValueChanged;
        public static event Action<string, Variant> ConfigStaged;

        public static bool IsInitialized => _isInitialized;

        public static void Initialize()
        {
            if (_isInitialized) return;

            RegisterConfigSets();
            LoadConfigs();
            ApplyAllConfigs();
            
            _isInitialized = true;
        }

        private static void RegisterConfigSets()
        {
            var displaySet = new DisplayConfigSet();
            displaySet.ConfigItemChanged += OnConfigItemChanged;
            _configSets["display"] = displaySet;
            
            var fpsLimitSet = new FpsLimitConfigSet();
            fpsLimitSet.ConfigItemChanged += OnConfigItemChanged;
            _configSets["fps"] = fpsLimitSet;
            
            var audioSet = new AudioConfigSet();
            audioSet.ConfigItemChanged += OnConfigItemChanged;
            _configSets["audio"] = audioSet;
        }

        private static void OnConfigItemChanged(string key, Variant newValue)
        {
            _stagedValues[key] = newValue;
            ConfigValueChanged?.Invoke(key, newValue);
            ConfigStaged?.Invoke(key, newValue);
        }

        public static T GetValue<[MustBeVariant] T>(string key, T defaultValue = default)
        {
            foreach (var set in _configSets.Values)
            {
                if (set.GetAllKeys().Contains(key))
                {
                    return set.GetValue<T>(key);
                }
            }
            return defaultValue;
        }

        public static void SetValue<[MustBeVariant] T>(string key, T value)
        {
            foreach (var set in _configSets.Values)
            {
                if (set.GetAllKeys().Contains(key))
                {
                    set.SetValue(key, value);
                    _stagedValues[key] = Variant.From(value);
                    ConfigStaged?.Invoke(key, Variant.From(value));
                    return;
                }
            }
        }

        public static ConfigSet GetConfigSet(string setName)
        {
            _configSets.TryGetValue(setName, out var set);
            return set;
        }

        public static IEnumerable<(string Key, object Item)> GetDisplayableItems()
        {
            foreach (var set in _configSets.Values)
            {
                foreach (var item in set.GetDisplayableItems())
                {
                    yield return (item.Key, item.Item);
                }
            }
        }

        public static void ApplyStagedChanges()
        {
            ApplyAllConfigs();
            _stagedValues.Clear();
        }

        public static void SaveConfigs()
        {
            var allData = new Godot.Collections.Dictionary<string, Variant>();
            
            foreach (var kvp in _configSets)
            {
                var serialized = kvp.Value.Serialize();
                var dataDict = new Godot.Collections.Dictionary<string, Variant>();
                foreach (var item in serialized)
                {
                    dataDict[item.Key] = item.Value;
                }
                allData[kvp.Key] = dataDict;
            }

            try
            {
                string json = Json.Stringify(allData);
                using var file = FileAccess.Open(_configPath, FileAccess.ModeFlags.Write);
                if (file != null)
                {
                    file.StoreString(json);
                }
            }
            catch (Exception e)
            {
                GD.PrintErr($"保存配置失败: {e.Message}");
            }
        }

        public static void LoadConfigs()
        {
            if (!FileAccess.FileExists(_configPath))
            {
                return;
            }
            
            try
            {
                using var file = FileAccess.Open(_configPath, FileAccess.ModeFlags.Read);
                if (file == null) return;
                
                string json = file.GetAsText();
                var data = Json.ParseString(json);
                if (data.VariantType != Variant.Type.Nil)
                {
                    var dict = data.AsGodotDictionary();
                    
                    foreach (var setKey in dict.Keys)
                    {
                        string setKeyStr = setKey.AsString();
                        if (_configSets.TryGetValue(setKeyStr, out var set))
                        {
                            var setData = dict[setKey].AsGodotDictionary();
                            var deserializeDict = new Dictionary<string, Variant>();
                            foreach (var item in setData)
                            {
                                deserializeDict[item.Key.AsString()] = item.Value;
                            }
                            set.Deserialize(deserializeDict);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                GD.PrintErr($"加载配置失败: {e.Message}");
            }
        }

        public static void ResetAllToDefaults()
        {
            foreach (var set in _configSets.Values)
            {
                set.ResetAllToDefaults();
            }
            _stagedValues.Clear();
            ApplyAllConfigs();
        }

        public static void ApplyAllConfigs()
        {
            ApplyDisplayConfig();
            ApplyFpsLimitConfig();
            ApplyAudioConfig();
        }

        public static void ApplyDisplayConfig()
        {
            if (_configSets.TryGetValue("display", out var set) && set is DisplayConfigSet displaySet)
            {
                displaySet.Apply();
            }
        }

        public static void ApplyFpsLimitConfig()
        {
            if (_configSets.TryGetValue("fps", out var set) && set is FpsLimitConfigSet fpsSet)
            {
                fpsSet.Apply();
            }
        }

        public static void ApplyAudioConfig()
        {
            if (_configSets.TryGetValue("audio", out var set) && set is AudioConfigSet audioSet)
            {
                audioSet.Apply();
            }
        }
    }
}