using Godot;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
    public abstract class ConfigItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool ShowInSettings { get; set; } = true;
        public abstract Type ValueType { get; }
        public abstract object GetValue();
        public abstract void SetValue(object value);
        public abstract void ResetToDefault();
        public abstract object GetDefaultValue();
        public abstract Variant ToVariant();
        public abstract void FromVariant(Variant variant);
    }

    // 泛型基类
    public abstract class ConfigItem<[MustBeVariant] T> : ConfigItem
    {
        public T DefaultValue { get; set; }
        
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

        public override Type ValueType => typeof(T);
        public override object GetValue() => Value;
        public override void SetValue(object value) => Value = (T)value;
        public override void ResetToDefault() => Value = DefaultValue;
        public override object GetDefaultValue() => DefaultValue;
        
        public override Variant ToVariant()
        {
            return Variant.From(Value);
        }
        
        public override void FromVariant(Variant variant)
        {
            Value = variant.As<T>();
        }

        protected ConfigItem(string name, string description, T defaultValue, bool showInSettings = true)
        {
            Name = name;
            Description = description;
            ShowInSettings = showInSettings;
            DefaultValue = defaultValue;
            _value = defaultValue;
        }
    }

    // 默认类型（普通值类型）
    public class DefaultConfigItem<[MustBeVariant] T> : ConfigItem<T>
    {
        public DefaultConfigItem(string name, string description, T defaultValue, bool showInSettings = true)
            : base(name, description, defaultValue, showInSettings) { }
    }

    // 下拉选项类型
    public class DropdownConfigItem<[MustBeVariant] T> : ConfigItem<T>
    {
        public List<KeyValuePair<string, T>> DropdownOptions { get; set; }

        public DropdownConfigItem(string name, string description, T defaultValue, 
            List<KeyValuePair<string, T>> dropdownOptions, bool showInSettings = true)
            : base(name, description, defaultValue, showInSettings)
        {
            DropdownOptions = dropdownOptions;
        }
    }

    // 滑块类型
    public class SliderConfigItem : ConfigItem<float>
    {
        public float MinValue { get; set; }
        public float MaxValue { get; set; }
        public float Step { get; set; }

        public SliderConfigItem(string name, string description, float defaultValue, 
            float minValue = 0f, float maxValue = 1f, float step = 0.01f, bool showInSettings = true)
            : base(name, description, defaultValue, showInSettings)
        {
            MinValue = minValue;
            MaxValue = maxValue;
            Step = step;
        }
    }

    // 布尔类型
    public class BoolConfigItem : ConfigItem<bool>
    {
        public BoolConfigItem(string name, string description, bool defaultValue, bool showInSettings = true)
            : base(name, description, defaultValue, showInSettings) { }
    }

    // 字符串类型
    public class StringConfigItem : ConfigItem<string>
    {
        public StringConfigItem(string name, string description, string defaultValue, bool showInSettings = true)
            : base(name, description, defaultValue, showInSettings) { }
    }
}