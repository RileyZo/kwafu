using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
    public partial class ConfigService : Node, IGlobalService<ConfigService>
    {
        public static ConfigService Instance { get; private set; }

        private Dictionary<string, ConfigSet> _configSets = new();
        private Dictionary<string, Variant> _stagedValues = new();
        private string _configPath = "user://configs.json";
        private bool _isInitialized = false;

        public event Action<string, Variant> ConfigValueChanged;
        public event Action<string, Variant> ConfigStaged;

        public bool IsInitialized => _isInitialized;

        public override void _Ready()
        {
            if (Instance != null)
            {
                QueueFree();
                return;
            }
            Instance = this;

            RegisterConfigSets();
            LoadConfigs();
            ApplyAllConfigs();
            _isInitialized = true;
        }

        private void RegisterConfigSets()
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

        private void OnConfigItemChanged(string key, Variant newValue)
        {
            _stagedValues[key] = newValue;
            ConfigValueChanged?.Invoke(key, newValue);
            ConfigStaged?.Invoke(key, newValue);
        }

        public IEnumerable<(string Key, ConfigItem Item, string SetName)> GetAllConfigItems()
        {
            foreach (var kvp in _configSets)
            {
                string setName = kvp.Key;
                var set = kvp.Value;
                
                foreach (var item in set.GetConfigItems())
                {
                    yield return (item.Key, item.Item, setName);
                }
            }
        }

        public T GetValue<[MustBeVariant] T>(string key, T defaultValue = default)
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

        public void SetValue<[MustBeVariant] T>(string key, T value)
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

        public ConfigSet GetConfigSet(string setName)
        {
            _configSets.TryGetValue(setName, out var set);
            return set;
        }

        public void ApplyConfigSet(string setName)
        {
            if (_configSets.TryGetValue(setName, out var set))
            {
                set.Apply();
            }
        }

        public void ApplyAllConfigs()
        {
            foreach (var set in _configSets.Values)
            {
                set.Apply();
            }
        }

        public void ApplyStagedChanges()
        {
            ApplyAllConfigs();
            _stagedValues.Clear();
        }

        public void SaveConfigs()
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

            string json = Json.Stringify(allData);
            using var file = FileAccess.Open(_configPath, FileAccess.ModeFlags.Write);
            if (file != null)
            {
                file.StoreString(json);
            }
        }

        public void LoadConfigs()
        {
            if (!FileAccess.FileExists(_configPath))
            {
                return;
            }
            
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

        public void ResetAllToDefaults()
        {
            foreach (var set in _configSets.Values)
            {
                set.ResetAllToDefaults();
            }
            _stagedValues.Clear();
            ApplyAllConfigs();
        }
    }
}