using System;
using System.Collections.Generic;
using Godot;

namespace SunriseSunset
{
    public partial class TaskCreationPanel : PanelContainer
    {
        [Signal]public delegate void TaskCreatedEventHandler(TaskData taskData);

        [ExportGroup("Controls")]
        [Export] private OptionButton _taskTypeOption;
        [Export] private Label _executionTimeLabel;
        [Export] private SliderControl _sliderControl;
        [Export] private Button _startTaskButton;

        [ExportGroup("Task Duration (秒)")]
        [Export] private Godot.Collections.Dictionary<string, int>
            _taskExecutionTimes = new()
            {
                { "寻找新区域", 10 },
                { "科学考察", 30 }
            };

        [Export] private int _timeDeviation = 2;

        private readonly Dictionary<string, string> _taskDescriptions = new()
        {
            {
                "寻找新区域",
                "探索未知区域，寻找周岚，获得招笑能量。\n" +
                "推翻周岚暴政，世界属于三体\n"
            },
            {
                "科学考察",
                "没人知道每次探索之后能得到什么，但是好奇心总是驱使着人们出发。\n" +
                "科学！一切都是为了科学！\n"
            }
        };

        private int _currentExecutionTime;

        public override void _Ready()
        {
            SetupSlider();
            UpdateExecutionTime();
        }

        public void Open()
        {
            Visible = true;
            UpdateExecutionTime();
        }

        private void SetupSlider()
        {
            _sliderControl.Slider.MinValue = 0.01;
            _sliderControl.Slider.MaxValue = 0.1;
            _sliderControl.Slider.Step = 0.01;

            _sliderControl.Apply("队伍人数", 0.03f);
            _sliderControl.Slider.ValueChanged += OnCrewCountChanged;
        }

        private void OnCrewCountChanged(double value)
        {
            _sliderControl.UpdateCurrentValueLabel((float)value);
        }

        private void OnTaskTypeSelected(long index)
        {
            UpdateExecutionTime();
        }

        private void UpdateExecutionTime()
        {
            string taskType = GetSelectedTaskType();
            int baseTime = _taskExecutionTimes.TryGetValue(taskType,out int configuredTime)? configuredTime: 10;

            float randomFactor = GD.Randf() * 2f - 1f;
            float actualTime = baseTime + _timeDeviation * randomFactor;
            _currentExecutionTime = Mathf.RoundToInt(Mathf.Max(1f, actualTime));
            _executionTimeLabel.Text =_currentExecutionTime.ToString();
        }

        private void OnStartTaskButtonPressed()
        {
            string taskType = GetSelectedTaskType();
            float crewCount = _sliderControl.GetValue() * 100f;

            string extraInfo = _taskDescriptions.GetValueOrDefault(taskType,string.Empty);

            var taskData = new TaskData
            {
                Type = taskType,
                Progress = 0f,
                ExecutionTime = _currentExecutionTime,
                IsCompleted = false,
                Description =
                    $"任务描述：\n{extraInfo}\n\n" +
                    $"任务类型: {taskType}\n\n" +
                    $"队伍人数: {crewCount:F0}\n\n" +
                    $"执行时间: {_currentExecutionTime}秒\n\n"
            };

            EmitSignal(SignalName.TaskCreated,taskData);
            Visible = false;
        }

		private void OnExitButtonPressed()
		{
			Visible = false;
		}

        private string GetSelectedTaskType()
        {
            return _taskTypeOption.GetItemText(_taskTypeOption.Selected);
        }
    }
}