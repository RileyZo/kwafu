using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
    public partial class ConfigService : Node, IGlobalService<ConfigService>
    {
        [Signal] public delegate void ConfigValueChangedEventHandler(string key, Variant newValue);
        [Signal] public delegate void ConfigStagedEventHandler(string key, Variant staged);

        public static ConfigService Instance { get; private set; }

        private readonly Dictionary<string, ConfigSet> _configSets = new();
        private readonly Dictionary<string, Variant> _stagedValues = new();

        private readonly string _configPath = "user://configs.json";

        private bool _isInitialized;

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

            var audioSet = new AudioConfigSet();
            audioSet.ConfigItemChanged += OnConfigItemChanged;
            _configSets["audio"] = audioSet;
        }

        private void OnConfigItemChanged(string key, Variant newValue)
        {
            _stagedValues[key] = newValue;

            EmitSignal(SignalName.ConfigValueChanged, key, newValue);
            EmitSignal(SignalName.ConfigStaged, key, newValue);
        }

        public IEnumerable<(string Key, ConfigItem Item, string SetName)> GetAllConfigItems()
        {
            foreach (var configSetEntry in _configSets)
            {
                string setName = configSetEntry.Key;
                ConfigSet configSet = configSetEntry.Value;

                foreach (var configItemEntry in configSet.GetConfigItems())
                {
                    yield return (
                        configItemEntry.Key,
                        configItemEntry.Item,
                        setName
                    );
                }
            }
        }

        public T GetValue<[MustBeVariant] T>(string key, T defaultValue = default)
        {
            foreach (ConfigSet configSet in _configSets.Values)
            {
                if (configSet.GetAllKeys().Contains(key))
                {
                    return configSet.GetValue<T>(key);
                }
            }

            return defaultValue;
        }

        public void SetValue<[MustBeVariant] T>(string key, T value)
        {
            foreach (ConfigSet configSet in _configSets.Values)
            {
                if (configSet.GetAllKeys().Contains(key))
                {
                    configSet.SetValue(key, value);
                    return;
                }
            }
        }

        public ConfigSet GetConfigSet(string setName)
        {
            _configSets.TryGetValue(setName, out ConfigSet configSet);
            return configSet;
        }

        public void ApplyConfigSet(string setName)
        {
            if (_configSets.TryGetValue(setName, out ConfigSet configSet))
            {
                configSet.Apply();
            }
        }

        public void ApplyAllConfigs()
        {
            foreach (ConfigSet configSet in _configSets.Values)
            {
                configSet.Apply();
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

            foreach (var configSetEntry in _configSets)
            {
                Dictionary<string, Variant> serialized = configSetEntry.Value.Serialize();
                var data = new Godot.Collections.Dictionary<string, Variant>();

                foreach (var configItemEntry in serialized)
                {
                    data[configItemEntry.Key] = configItemEntry.Value;
                }

                allData[configSetEntry.Key] = data;
            }

            string json = Json.Stringify(allData);

            using var file = FileAccess.Open(_configPath, FileAccess.ModeFlags.Write);
            file.StoreString(json);
        }

        public void LoadConfigs()
        {
            if (!FileAccess.FileExists(_configPath))
            {
                return;
            }

            using var file = FileAccess.Open(_configPath, FileAccess.ModeFlags.Read);

            string json = file.GetAsText();
            Variant parsedData = Json.ParseString(json);

            if (parsedData.VariantType == Variant.Type.Nil)
            {
                return;
            }

            Godot.Collections.Dictionary configData = parsedData.AsGodotDictionary();

            foreach (Variant setKey in configData.Keys)
            {
                string setName = setKey.AsString();

                if (!_configSets.TryGetValue(setName, out ConfigSet configSet))
                {
                    continue;
                }

                Godot.Collections.Dictionary serializedSet = configData[setKey].AsGodotDictionary();
                var deserializedSet = new Dictionary<string, Variant>();

                foreach (var configItemEntry in serializedSet)
                {
                    deserializedSet[configItemEntry.Key.AsString()] = configItemEntry.Value;
                }

                configSet.Deserialize(deserializedSet);
            }
        }

        public void ResetAllToDefaults()
        {
            foreach (ConfigSet configSet in _configSets.Values)
            {
                configSet.ResetAllToDefaults();
            }

            _stagedValues.Clear();
            ApplyAllConfigs();
        }

        public override void _ExitTree()
        {
            if (Instance != this)
            {
                return;
            }

            foreach (ConfigSet configSet in _configSets.Values)
            {
                configSet.ConfigItemChanged -= OnConfigItemChanged;
            }

            Instance = null;
        }
    }
}