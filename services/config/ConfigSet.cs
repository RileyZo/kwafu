// services/ConfigService/ConfigSet.cs
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class ConfigSet : Resource
    {
        [Export] public string ConfigSetName { get; set; }
        [Export] public string ConfigSetDescription { get; set; }
        [Export] public string SetKey { get; set; }
        
        public string DisplayName => ConfigSetName;
        public string DisplayDescription => ConfigSetDescription;
        
        protected Dictionary<string, ConfigItem> _configItems = new();

        [Signal] public delegate void ConfigItemChangedEventHandler(string key, Variant newValue);

        public void AddDropdownConfigItem<[MustBeVariant] T>(string key, string name, string description, 
            T defaultValue, List<KeyValuePair<string, T>> options, bool showInSettings = true)
        {
            var item = new DropdownConfigItem<T>(name, description, defaultValue, options, showInSettings);
            item.OnValueChanged += (newValue) => OnConfigItemChanged(key, newValue);
            _configItems[key] = item;
        }

        public void AddSliderConfigItem(string key, string name, string description, float defaultValue,
            float minValue = 0f, float maxValue = 1f, float step = 0.01f, bool showInSettings = true)
        {
            var item = new SliderConfigItem(name, description, defaultValue, minValue, maxValue, step, showInSettings);
            item.OnValueChanged += (newValue) => OnConfigItemChanged(key, newValue);
            _configItems[key] = item;
        }

        public void AddBoolConfigItem(string key, string name, string description, bool defaultValue, bool showInSettings = true)
        {
            var item = new BoolConfigItem(name, description, defaultValue, showInSettings);
            item.OnValueChanged += (newValue) => OnConfigItemChanged(key, newValue);
            _configItems[key] = item;
        }

        public void AddStringConfigItem(string key, string name, string description, string defaultValue, bool showInSettings = true)
        {
            var item = new StringConfigItem(name, description, defaultValue, showInSettings);
            item.OnValueChanged += (newValue) => OnConfigItemChanged(key, newValue);
            _configItems[key] = item;
        }

        public virtual IEnumerable<(string Key, ConfigItem Item)> GetConfigItems()
        {
            foreach (var kvp in _configItems)
            {
                if (kvp.Value.ShowInSettings)
                {
                    yield return (kvp.Key, kvp.Value);
                }
            }
        }

        public virtual T GetValue<[MustBeVariant] T>(string key)
        {
            if (_configItems.TryGetValue(key, out var item) && item is ConfigItem<T> typedItem)
                return typedItem.Value;
            return default;
        }

        public virtual void SetValue<[MustBeVariant] T>(string key, T value)
        {
            if (_configItems.TryGetValue(key, out var item) && item is ConfigItem<T> typedItem)
                typedItem.Value = value;
        }

        public IEnumerable<string> GetAllKeys() => _configItems.Keys;

        public virtual void ResetToDefault(string key)
        {
            if (_configItems.TryGetValue(key, out var item))
                item.ResetToDefault();
        }

        public virtual void ResetAllToDefaults()
        {
            foreach (var key in _configItems.Keys.ToList())
            {
                ResetToDefault(key);
            }
        }

        public virtual void Apply() { }

        public virtual Dictionary<string, Variant> Serialize()
        {
            var data = new Dictionary<string, Variant>();
            foreach (var kvp in _configItems)
            {
                data[kvp.Key] = kvp.Value.ToVariant();
            }
            return data;
        }

        public virtual void Deserialize(Dictionary<string, Variant> data)
        {
            foreach (var kvp in data)
            {
                if (_configItems.TryGetValue(kvp.Key, out var item))
                {
                    try
                    {
                        item.FromVariant(kvp.Value);
                    }
                    catch (Exception e)
                    {
                        GD.PrintErr($"反序列化配置项 {kvp.Key} 失败: {e.Message}");
                    }
                }
            }
        }

        private void OnConfigItemChanged<[MustBeVariant] T>(string key, T newValue)
        {
            EmitSignal(SignalName.ConfigItemChanged, key, Variant.From(newValue));
        }
    }
}