using Godot;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class SettingsPageController : Control
    {
        [Signal] public delegate void PageClosedEventHandler();//页面关闭信号
        [Signal] public delegate void SaveRequestedEventHandler();//保存请求信号
        [Signal] public delegate void ApplyRequestedEventHandler();//应用请求信号
        [Signal] public delegate void ResetRequestedEventHandler();//重置请求信号

        [Export] private VBoxContainer SettingsContainer;
        [Export] private Button BackButton;
        [Export] private Button SaveButton;
        [Export] private Button ApplyButton;
        [Export] private Button RecoverButton;

        private Dictionary<string, Control> _controlMap = new();
        private Dictionary<string, string> _itemToSetMap = new();
        private Dictionary<Slider, Label> _sliderLabels = new();

        private bool _hasUnsavedChanges = false;
        private bool _hasAppliedChanges = false;
        private ConfirmationDialog _currentDialog = null;
        private bool _isDialogOpen = false;
        
        private Dictionary<string, object> _initialValues = new();

        public override void _Ready()
        {
            if (!ConfigService.IsInitialized)
            {
                ConfigService.Initialize();//初始化配置
            }

            ConfigService.ConfigValueChanged += OnConfigValueChanged;
            ConfigService.ConfigStaged += OnConfigStaged;

            BuildSettingsUI();//构建UI
            
            SaveInitialValues();//保存初始值
            
            ApplyButton.Visible = false;//应用按钮默认隐藏

            BackButton.Pressed += OnBackButtonPressed;
            SaveButton.Pressed += OnSaveButtonPressed;
            ApplyButton.Pressed += OnApplyButtonPressed;
            RecoverButton.Pressed += OnRecoverButtonPressed;
        }

        //保存初始配置值
        private void SaveInitialValues()
        {
            _initialValues.Clear();
            foreach (var (key, item, _) in ConfigService.GetAllConfigItems())
            {
                var value = item.GetType().GetProperty("Value").GetValue(item);
                _initialValues[key] = value;
            }
        }

        //检查是否有修改
        private bool HasChanges()
        {
            foreach (var (key, item, _) in ConfigService.GetAllConfigItems())
            {
                var currentValue = item.GetType().GetProperty("Value").GetValue(item);
                if (!Equals(currentValue, _initialValues[key]))
                    return true;
            }
            return false;
        }

        //检查是否有未保存的修改
        private bool HasUnsavedChanges()
        {
            return _hasUnsavedChanges || HasChanges() || _hasAppliedChanges;
        }

        //更新应用按钮可见性
        private void UpdateApplyButtonVisibility()
        {
            ApplyButton.Visible = HasChanges() && !_hasAppliedChanges;
        }

        //标记值已修改
        private void MarkValueChanged()
        {
            _hasAppliedChanges = false;
            UpdateApplyButtonVisibility();
        }

        //构建UI
        private void BuildSettingsUI()
        {
            if (SettingsContainer == null) return;
            ClearOldControls();

            foreach (var (key, item, setName) in ConfigService.GetAllConfigItems())
            {
                var control = CreateControlForItem(key, item);
                if (control != null)
                {
                    SettingsContainer.AddChild(control);
                    _controlMap[key] = control;
                    _itemToSetMap[key] = setName;
                }
            }
        }

        //根据配置项数据自动生成控件
        private Control CreateControlForItem(string key, object item)
        {
            var type = item.GetType();
            
            var name = (string)type.GetProperty("Name").GetValue(item);
            var itemType = (string)type.GetProperty("ItemType").GetValue(item);
            var value = type.GetProperty("Value").GetValue(item);

            switch (itemType)//根据类型不同创建不同构建
            {
                case "dropdown":
                    return CreateDropdownControl(key, name, item);
                default:
                    return CreateDefaultControl(key, name, item);
            }
        }

        //下拉菜单控件
        private Control CreateDropdownControl(string key, string name, object item)
        {
            var optionButton = new OptionButton();
            
            var options = (List<KeyValuePair<string, int>>)item.GetType().GetProperty("DropdownOptions").GetValue(item);
            
            foreach (var opt in options)
            {
                optionButton.AddItem(opt.Key, opt.Value);
            }

            int currentValue = ConfigService.GetValue<int>(key, 0);
            int selectedIndex = GetOptionIndexByValue(options, currentValue);
            optionButton.Select(selectedIndex);

            optionButton.ItemSelected += (index) => {
                int selectedValue = GetOptionValueByIndex(options, (int)index);
                ConfigService.SetValue<int>(key, selectedValue);
                NotifySetApply(key);
                MarkValueChanged();
            };

            return CreateLabeledControl(name + ":", optionButton);
        }

        //默认控件
        private Control CreateDefaultControl(string key, string name, object item)
        {
            var value = item.GetType().GetProperty("Value").GetValue(item);
            Type valueType = value.GetType();

            if (valueType == typeof(bool))
            {
                return CreateCheckBoxControl(key, name, (bool)value);
            }
            else if (valueType == typeof(float) || valueType == typeof(double))
            {
                float floatVal = valueType == typeof(float) ? (float)value : (float)(double)value;
                return CreateSliderControl(key, name, floatVal);
            }
            else if (valueType == typeof(string))
            {
                return CreateLineEditControl(key, name, (string)value);
            }

            return null;
        }

        //下拉选项值->索引映射
        private int GetOptionIndexByValue(List<KeyValuePair<string, int>> options, int value)
        {
            for (int i = 0; i < options.Count; i++)
            {
                if (options[i].Value == value)
                    return i;
            }
            return 0;
        }

        //根据索引获取对应的值
        private int GetOptionValueByIndex(List<KeyValuePair<string, int>> options, int index)
        {
            if (index >= 0 && index < options.Count)
                return options[index].Value;
            return options[0].Value;
        }

        //创建复选框
        private Control CreateCheckBoxControl(string key, string name, bool value)
        {
            var check = new CheckBox
            {
                Text = name,
                ButtonPressed = value
            };
            
            check.Toggled += (pressed) => {
                ConfigService.SetValue(key, pressed);
                MarkValueChanged();
            };
            
            return check;
        }
       
        //创建滑块
        private Control CreateSliderControl(string key, string name, float value)
        {
            var container = new HBoxContainer
            {
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                Alignment = BoxContainer.AlignmentMode.Center
            };

            var label = new Label
            {
                Text = name + ":",
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
                CustomMinimumSize = new Vector2(120, 0)
            };
            container.AddChild(label);

            var slider = new HSlider
            {
                MinValue = 0f,
                MaxValue = 1f,
                Step = 0.01f,
                Value = value,
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                CustomMinimumSize = new Vector2(150, 0)
            };
            container.AddChild(slider);

            var percentLabel = new Label
            {
                Text = $"{value * 100:F0}%",
                SizeFlagsHorizontal = Control.SizeFlags.ShrinkEnd,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
                CustomMinimumSize = new Vector2(60, 0),
                HorizontalAlignment = HorizontalAlignment.Right
            };
            container.AddChild(percentLabel);

            _sliderLabels[slider] = percentLabel;

            slider.ValueChanged += (val) => {
                float floatVal = (float)val;
                ConfigService.SetValue<float>(key, floatVal);
                percentLabel.Text = $"{floatVal * 100:F0}%";
                if (key == AudioConfigSet.KEY_MUSIC_VOLUME || key == AudioConfigSet.KEY_SFX_VOLUME)
                {
                    NotifySetApply(key);
                }
                MarkValueChanged();
            };

            return container;
        }

        //创建文本输入框
        private Control CreateLineEditControl(string key, string name, string value)
        {
            var container = new HBoxContainer
            {
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };

            var label = new Label
            {
                Text = name + ":",
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
                CustomMinimumSize = new Vector2(120, 0)
            };
            container.AddChild(label);

            var lineEdit = new LineEdit
            {
                Text = value,
                PlaceholderText = "请输入" + name,
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                CustomMinimumSize = new Vector2(200, 0)
            };
            
            lineEdit.TextChanged += (newText) => {
                ConfigService.SetValue<string>(key, newText);
                MarkValueChanged();
            };
            container.AddChild(lineEdit);

            return container;
        }

        //创建带标签的控件
        private Control CreateLabeledControl(string labelText, Control control)
        {
            var container = new HBoxContainer
            {
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                Alignment = BoxContainer.AlignmentMode.Center
            };
            
            var label = new Label
            {
                Text = labelText,
                SizeFlagsHorizontal = Control.SizeFlags.Expand,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
                CustomMinimumSize = new Vector2(120, 0)
            };
            container.AddChild(label);
            container.AddChild(control);
            
            return container;
        }

        //通知配置集应用更改
        private void NotifySetApply(string key)
        {
            if (_itemToSetMap.TryGetValue(key, out var setName))
            {
                ConfigService.ApplyConfigSet(setName);
            }
        }

        //获取配置项对象
        private object GetConfigItem(string key)
        {
            foreach (var (k, item, _) in ConfigService.GetAllConfigItems())
            {
                if (k == key) return item;
            }
            return null;
        }

        //更新单个UI控件
        private void UpdateUI(string key)
        {
            if (!_controlMap.TryGetValue(key, out var control)) return;
            
            var item = GetConfigItem(key);
            var value = item.GetType().GetProperty("Value").GetValue(item);

            if (control is CheckBox check)
            {
                check.ButtonPressed = (bool)value;
            }
            else if (control is HBoxContainer container)
            {
                foreach (var child in container.GetChildren())
                {
                    if (child is OptionButton optionButton)
                    {
                        int intValue = (int)value;
                        var options = (List<KeyValuePair<string, int>>)item.GetType().GetProperty("DropdownOptions").GetValue(item);
                        int selectedIndex = GetOptionIndexByValue(options, intValue);
                        optionButton.Select(selectedIndex);
                    }
                    else if (child is SpinBox spin)
                    {
                        spin.Value = (int)value;
                    }
                    else if (child is HSlider slider)
                    {
                        float floatVal = (float)value;
                        slider.Value = floatVal;
                        if (_sliderLabels.TryGetValue(slider, out var label))
                        {
                            label.Text = $"{floatVal * 100:F0}%";
                        }
                    }
                    else if (child is LineEdit lineEdit)
                    {
                        lineEdit.Text = (string)value;
                    }
                }
            }
            UpdateApplyButtonVisibility();
        }

        //刷新所有UI
        private void RefreshAllUI()
        {
            foreach (var key in _controlMap.Keys)
            {
                UpdateUI(key);
            }
            UpdateApplyButtonVisibility();
        }

        //清除旧控件
        private void ClearOldControls()
        {
            foreach (var kvp in _controlMap)
            {
                if (kvp.Value != null && kvp.Value.GetParent() == SettingsContainer)
                {
                    SettingsContainer.RemoveChild(kvp.Value);
                    kvp.Value.QueueFree();
                }
            }
            _controlMap.Clear();
            _sliderLabels.Clear();
            _itemToSetMap.Clear();
        }

        //配置值改变事件
        private void OnConfigValueChanged(string key, Variant newValue)
        {
            UpdateUI(key);
        }

        //配置暂存事件
        private void OnConfigStaged(string key, Variant newValue)
        {
            _hasUnsavedChanges = true;
            MarkValueChanged();
        }

        //按钮功能
        private void OnApplyButtonPressed()//应用按钮
        {
            ConfigService.ApplyStagedChanges();
            _hasUnsavedChanges = false;
            _hasAppliedChanges = true;
            
            UpdateApplyButtonVisibility();
            EmitSignal(SignalName.ApplyRequested);
        }

        private void OnSaveButtonPressed()//保存按钮
        {
            ConfigService.ApplyStagedChanges();
            ConfigService.SaveConfigs();
            _hasUnsavedChanges = false;
            _hasAppliedChanges = false;
            
            SaveInitialValues();
            UpdateApplyButtonVisibility();
            
            EmitSignal(SignalName.SaveRequested);
            ClosePage();
        }

        private void OnRecoverButtonPressed()//恢复按钮
        {
            if (_isDialogOpen) return;
            CleanupDialog();
            
            var confirmDialog = CreateConfirmationDialog(
                "确认恢复",
                "确定要恢复所有设置为默认值吗？当前修改将丢失。",
                "恢复",
                () => {
                    ConfigService.ResetAllToDefaults();
                    _hasUnsavedChanges = false;
                    _hasAppliedChanges = false;
                    RefreshAllUI();
                    SaveInitialValues();
                    UpdateApplyButtonVisibility();
                    EmitSignal(SignalName.ResetRequested);
                }
            );
            
            AddChild(confirmDialog);
            _currentDialog = confirmDialog;
            confirmDialog.PopupCentered();
        }

        private void OnBackButtonPressed()//返回按钮
        {
            if (HasUnsavedChanges())
            {
                if (_isDialogOpen) return;
                CleanupDialog();
                
                var confirmDialog = CreateConfirmationDialog(
                    "未保存的修改",
                    "您有未保存的修改，确定要退出吗？所有更改将丢失。",
                    "退出",
                    ClosePage
                );
                
                AddChild(confirmDialog);
                _currentDialog = confirmDialog;
                confirmDialog.PopupCentered();
            }
            else
            {
                ClosePage();
            }
        }

        //创建确认对话框
        private ConfirmationDialog CreateConfirmationDialog(string title, string text, string okText, Action onConfirmed)
        {
            var dialog = new ConfirmationDialog
            {
                Title = title,
                DialogText = text,
                OkButtonText = okText,
                CancelButtonText = "取消",
                Size = (Vector2I)new Vector2(400, 200),
                Theme = CreateDialogTheme()
            };
            
            _isDialogOpen = true;
            
            dialog.Confirmed += () => {
                onConfirmed?.Invoke();
                _isDialogOpen = false;
                CleanupDialog();
            };
            
            dialog.Canceled += () => {
                _isDialogOpen = false;
                CleanupDialog();
            };
            
            dialog.CloseRequested += () => {
                _isDialogOpen = false;
                CleanupDialog();
            };
            
            return dialog;
        }

        //创建对话框主题
        private Theme CreateDialogTheme()
        {
            var theme = new Theme();

            var styleBox = new StyleBoxFlat
            {
                BgColor = new Color("#000000"),
                BorderColor = new Color(0.435f, 0.765f, 0.875f),
                BorderWidthBottom = 2,
                BorderWidthTop = 2,
                BorderWidthLeft = 2,
                BorderWidthRight = 2,
                CornerRadiusBottomLeft = 8,
                CornerRadiusBottomRight = 8,
                CornerRadiusTopLeft = 8,
                CornerRadiusTopRight = 8,
                ContentMarginBottom = 10,
                ContentMarginTop = 10,
                ContentMarginLeft = 15,
                ContentMarginRight = 15,
            };
            theme.SetStylebox("panel", "Window", styleBox);
            
            return theme;
        }

        //清理对话框
        private void CleanupDialog()
        {
            if (_currentDialog != null && IsInstanceValid(_currentDialog))
            {
                if (_currentDialog.GetParent() != null)
                {
                    _currentDialog.GetParent().RemoveChild(_currentDialog);
                }
                _currentDialog.QueueFree();
                _currentDialog = null;
            }
        }

        //关闭页面
        private void ClosePage()
        {
            EmitSignal(SignalName.PageClosed);
        }

        //清理资源
        public override void _ExitTree()
        {
            CleanupDialog();
            
            ConfigService.ConfigValueChanged -= OnConfigValueChanged;
            ConfigService.ConfigStaged -= OnConfigStaged;
            
            BackButton.Pressed -= OnBackButtonPressed;
            SaveButton.Pressed -= OnSaveButtonPressed;
            ApplyButton.Pressed -= OnApplyButtonPressed;
            RecoverButton.Pressed -= OnRecoverButtonPressed;
            
            base._ExitTree();
        }
    }
}