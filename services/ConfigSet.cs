// services/ConfigSet.cs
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
        
        private Dictionary<string, object> _configItems = new();
        private Dictionary<string, ConfigItemMetadata> _metadata = new();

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
                DefaultValue = defaultValue
            };
        }

        public ConfigItem<T> GetConfigItem<[MustBeVariant] T>(string key)
        {
            if (_configItems.TryGetValue(key, out var item) && item is ConfigItem<T> typedItem)
                return typedItem;
            return null;
        }

        public T GetValue<[MustBeVariant] T>(string key)
        {
            var item = GetConfigItem<T>(key);
            return item != null ? item.Value : default;
        }

        public void SetValue<[MustBeVariant] T>(string key, T value)
        {
            var item = GetConfigItem<T>(key);
            if (item != null)
                item.Value = value;
        }

        public void ResetToDefault(string key)
        {
            if (_configItems.TryGetValue(key, out var item))
            {
                var resetMethod = item.GetType().GetMethod("ResetToDefault");
                resetMethod?.Invoke(item, null);
            }
        }

        public void ResetAllToDefaults()
        {
            foreach (var key in _configItems.Keys.ToList())
            {
                ResetToDefault(key);
            }
        }

        public IEnumerable<(string Key, object Item, string Type)> GetDisplayableItems()
        {
            foreach (var kvp in _metadata)
            {
                if (kvp.Value.ShowInSettings && _configItems.TryGetValue(kvp.Key, out var item))
                {
                    yield return (kvp.Key, item, kvp.Value.Type);
                }
            }
        }

        public IEnumerable<string> GetAllKeys() => _metadata.Keys;

        // 泛型方法：将值转换为 Variant
        private Variant ToVariant<[MustBeVariant] T>(T value)
        {
            if (value == null)
                return default;
            return Variant.From(value);
        }

        // 泛型方法：从 Variant 转换为值
        private T FromVariant<[MustBeVariant] T>(Variant variant)
        {
            return variant.As<T>();
        }

        // 使用泛型方法序列化
        public Dictionary<string, Variant> Serialize()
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
                        // 获取泛型参数类型
                        var genericType = item.GetType().GetGenericArguments()[0];
                        // 调用泛型方法 ToVariant<T>
                        var method = typeof(ConfigSet).GetMethod("ToVariant", 
                            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        var genericMethod = method.MakeGenericMethod(genericType);
                        var result = genericMethod.Invoke(this, [value]);
                        data[kvp.Key] = (Variant)result;
                    }
                }
            }
            
            return data;
        }

        // 使用泛型方法反序列化
        public void Deserialize(Dictionary<string, Variant> data)
        {
            foreach (var kvp in data)
            {
                if (_configItems.TryGetValue(kvp.Key, out var item))
                {
                    var valueProperty = item.GetType().GetProperty("Value");
                    if (valueProperty != null)
                    {

						// 获取泛型参数类型
						var genericType = item.GetType().GetGenericArguments()[0];
						// 调用泛型方法 FromVariant<T>
						var method = typeof(ConfigSet).GetMethod("FromVariant",
							System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
						var genericMethod = method.MakeGenericMethod(genericType);
						var result = genericMethod.Invoke(this, [kvp.Value]);
						
						valueProperty.SetValue(item, result);

                    }
                }
            }
        }

        // 事件处理
        private void OnConfigItemChanged<[MustBeVariant] T>(string key, T newValue)
        {
            if (newValue != null)
            {

                EmitSignal(SignalName.ConfigItemChanged, key, ToVariant(newValue));

            }
        }

        private class ConfigItemMetadata
        {
            public string Type { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public bool ShowInSettings { get; set; }
            public object DefaultValue { get; set; }
        }
    }
}