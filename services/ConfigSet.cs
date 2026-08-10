// services/ConfigSet.cs
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class ConfigSet : Resource
    {
        [Export] public string ConfigSetName { get; set; }
        [Export] public string ConfigSetDescription { get; set; }
        
        public string DisplayName => ConfigSetName;
        public string DisplayDescription => ConfigSetDescription;
        
        protected Dictionary<string, object> _configItems = new();
        protected Dictionary<string, ConfigItemMetadata> _metadata = new();

        [Signal] public delegate void ConfigItemChangedEventHandler(string key, Variant newValue);

        public void AddConfigItem<[MustBeVariant] T>(string key, string name, string description, T defaultValue, bool showInSettings = true)
        {
            var item = new ConfigItem<T>(name, description, defaultValue, showInSettings);
            item.OnValueChanged += (newValue) => OnConfigItemChanged(key, newValue);
            
            _configItems[key] = item;
            _metadata[key] = new ConfigItemMetadata
            {
                Type = typeof(T).FullName,
                Name = name,
                Description = description,
                ShowInSettings = showInSettings,
                DefaultValue = defaultValue,
                ItemType = "default"
            };
        }

        public void AddConfigItem<[MustBeVariant] T>(string key, string name, string description, T defaultValue, string itemType, bool showInSettings = true)
        {
            var item = new ConfigItem<T>(name, description, defaultValue, itemType, showInSettings);
            item.OnValueChanged += (newValue) => OnConfigItemChanged(key, newValue);
            
            _configItems[key] = item;
            _metadata[key] = new ConfigItemMetadata
            {
                Type = typeof(T).FullName,
                Name = name,
                Description = description,
                ShowInSettings = showInSettings,
                DefaultValue = defaultValue,
                ItemType = itemType
            };
        }

        // ✅ 新增：带下拉选项的添加方法
        public void AddDropdownConfigItem<[MustBeVariant] T>(string key, string name, string description, 
            T defaultValue, List<KeyValuePair<string, T>> options, bool showInSettings = true)
        {
            var item = new ConfigItem<T>(name, description, defaultValue, "dropdown", options, showInSettings);
            item.OnValueChanged += (newValue) => OnConfigItemChanged(key, newValue);
            
            _configItems[key] = item;
            _metadata[key] = new ConfigItemMetadata
            {
                Type = typeof(T).FullName,
                Name = name,
                Description = description,
                ShowInSettings = showInSettings,
                DefaultValue = defaultValue,
                ItemType = "dropdown"
            };
        }

        public virtual IEnumerable<(string Key, object Item)> GetConfigItems()
        {
            foreach (var kvp in _metadata)
            {
                if (kvp.Value.ShowInSettings && _configItems.TryGetValue(kvp.Key, out var item))
                {
                    yield return (kvp.Key, item);
                }
            }
        }

        public virtual T GetValue<T>(string key)
        {
            var item = GetConfigItem<T>(key);
            return item != null ? item.Value : default;
        }

        public virtual void SetValue<T>(string key, T value)
        {
            var item = GetConfigItem<T>(key);
            if (item != null)
                item.Value = value;
        }

        public IEnumerable<string> GetAllKeys() => _metadata.Keys;

        private ConfigItem<T> GetConfigItem<T>(string key)
        {
            if (_configItems.TryGetValue(key, out var item) && item is ConfigItem<T> typedItem)
                return typedItem;
            return null;
        }

        public virtual void ResetToDefault(string key)
        {
            if (_configItems.TryGetValue(key, out var item))
            {
                var resetMethod = item.GetType().GetMethod("ResetToDefault");
                resetMethod?.Invoke(item, null);
            }
        }

        public virtual void ResetAllToDefaults()
        {
            foreach (var key in _configItems.Keys.ToList())
            {
                ResetToDefault(key);
            }
        }

        public virtual void Apply()
        {
            // 子类重写
        }

        public virtual Dictionary<string, Variant> Serialize()
        {
            var data = new Dictionary<string, Variant>();
            
            foreach (var kvp in _configItems)
            {
                var item = kvp.Value;
                var valueProperty = item.GetType().GetProperty("Value");
                if (valueProperty != null)
                {
                    var value = valueProperty.GetValue(item);
                    if (value != null)
                    {
                        var genericType = item.GetType().GetGenericArguments()[0];
                        var result = CallToVariant(value, genericType);
                        data[kvp.Key] = (Variant)result;
                    }
                }
            }
            
            return data;
        }

        private Variant ToVariant<[MustBeVariant] T>(T value)
        {
            if (value == null)
                return default;
            return Variant.From(value);
        }

        private object CallToVariant(object value, Type genericType)
        {
            var method = typeof(ConfigSet).GetMethod("ToVariant", 
                BindingFlags.NonPublic | BindingFlags.Instance);
            var genericMethod = method.MakeGenericMethod(genericType);
            return genericMethod.Invoke(this, new[] { value });
        }

        public virtual void Deserialize(Dictionary<string, Variant> data)
        {
            foreach (var kvp in data)
            {
                if (_configItems.TryGetValue(kvp.Key, out var item))
                {
                    var valueProperty = item.GetType().GetProperty("Value");
                    if (valueProperty != null)
                    {
                        try
                        {
                            var genericType = item.GetType().GetGenericArguments()[0];
                            var result = CallFromVariant(kvp.Value, genericType);
                            valueProperty.SetValue(item, result);
                        }
                        catch (Exception e)
                        {
                            GD.PrintErr($"反序列化配置项 {kvp.Key} 失败: {e.Message}");
                        }
                    }
                }
            }
        }

        private T FromVariant<[MustBeVariant] T>(Variant variant)
        {
            return variant.As<T>();
        }

        private object CallFromVariant(Variant variant, Type genericType)
        {
            var method = typeof(ConfigSet).GetMethod("FromVariant", 
                BindingFlags.NonPublic | BindingFlags.Instance);
            var genericMethod = method.MakeGenericMethod(genericType);
            return genericMethod.Invoke(this, new object[] { variant });
        }

        private void OnConfigItemChanged<[MustBeVariant] T>(string key, T newValue)
        {
            if (newValue != null)
            {
                try
                {
                    EmitSignal(SignalName.ConfigItemChanged, key, ToVariant(newValue));
                }
                catch (Exception e)
                {
                    GD.PrintErr($"无法发送配置项改变事件 {key}: {e.Message}");
                }
            }
        }

        public class ConfigItemMetadata
        {
            public string Type { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public bool ShowInSettings { get; set; }
            public object DefaultValue { get; set; }
            public string ItemType { get; set; } = "default";
        }
    }
}