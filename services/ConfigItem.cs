using Godot;

namespace SunriseSunset
{
    [GlobalClass]
    public partial class ConfigItem : Resource
    {
        [Export] public string Name { get; set; }
        [Export] public string Description { get; set; }
        [Export] public bool ShowInSettings { get; set; } = true;
        
        private Variant _value;

        [Export]
        public Variant Value
        {
            get => _value;
            set
            {
                // 修复：处理未初始化的情况
                if (_value.VariantType == Variant.Type.Nil || !_value.Equals(value))
                {
                    _value = value;
                    EmitSignal(SignalName.ValueChanged, value);
                }
            }
        }

        [Signal] public delegate void ValueChangedEventHandler(Variant newValue);

        public T GetValue<[MustBeVariant] T>()
        {
            return _value.As<T>();
        }

        public void SetValue<[MustBeVariant] T>(T newValue)
        {
            Value = Variant.From(newValue);
        }
    }
}