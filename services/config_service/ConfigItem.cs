// services/ConfigItem.cs
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
    public class ConfigItem<T>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool ShowInSettings { get; set; } = true;
        public T DefaultValue { get; set; }
        public string ItemType { get; set; } = "default";
        public List<KeyValuePair<string, T>> DropdownOptions { get; set; } = new();
        
        private T _value;
        public T Value
        {
            get => _value;
            set
            {
                if (!EqualityComparer<T>.Default.Equals(_value, value))
                {
                    _value = value;
                    OnValueChanged?.Invoke(value);
                }
            }
        }

        public event Action<T> OnValueChanged;

        public ConfigItem(string name, string description, T defaultValue, bool showInSettings = true)
        {
            Name = name;
            Description = description;
            ShowInSettings = showInSettings;
            DefaultValue = defaultValue;
            _value = defaultValue;
        }

        public ConfigItem(string name, string description, T defaultValue, string itemType, bool showInSettings = true)
        {
            Name = name;
            Description = description;
            ShowInSettings = showInSettings;
            DefaultValue = defaultValue;
            ItemType = itemType;
            _value = defaultValue;
        }

        // ✅ 新增：带下拉选项的构造函数
        public ConfigItem(string name, string description, T defaultValue, string itemType, 
            List<KeyValuePair<string, T>> dropdownOptions, bool showInSettings = true)
        {
            Name = name;
            Description = description;
            ShowInSettings = showInSettings;
            DefaultValue = defaultValue;
            ItemType = itemType;
            DropdownOptions = dropdownOptions;
            _value = defaultValue;
        }

        public void ResetToDefault()
        {
            Value = DefaultValue;
        }
    }
}