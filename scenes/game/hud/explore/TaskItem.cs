using System;
using Godot;

namespace SunriseSunset
{
    public partial class TaskItem : MarginContainer
    {
        [Export] private Button _taskButton;
        [Export] private MarginContainer _detailPanel;
        [Export] private Label _typeLabel;
        [Export] private Label _progressLabel;
        [Export] private ProgressBar _progressBar;
        [Export] private Label _descLabel;

        private TaskData _taskData;
        private bool _isExpanded;

        [Signal]public delegate void ToggledEventHandler(TaskData taskData,bool isExpanded);

        public void Setup(TaskData taskData)
        {
            _taskData = taskData;
            _isExpanded = false;

            _detailPanel.Visible = false;
            _typeLabel.Text = taskData.Type;
            _descLabel.Text = taskData.Description;

            UpdateProgress(taskData.Progress);
        }

        public void UpdateProgress(float progress)
        {
            _taskData.Progress = Mathf.Clamp(progress, 0f, 1f);

            if (_taskData.Progress >= 1f)
            {
                _taskData.IsCompleted = true;
            }

            _progressBar.Value = _taskData.Progress * 100f;
            _progressLabel.Text = _taskData.IsCompleted? "✅ 已完成！": $"进度: {_taskData.Progress * 100f:F0}%";

            UpdateButtonText();
        }

        public TaskData GetTaskData()
        {
            return _taskData;
        }

        public bool IsExpanded()
        {
            return _isExpanded;
        }

        public void Collapse()
        {
            if (!_isExpanded)
            {
                return;
            }

            _isExpanded = false;
            _detailPanel.Visible = false;
            UpdateButtonText();

            EmitSignal(SignalName.Toggled,_taskData,false);
        }

        private void OnButtonPressed()
        {
            _isExpanded = !_isExpanded;
            _detailPanel.Visible = _isExpanded;

            UpdateButtonText();
            EmitSignal(SignalName.Toggled,_taskData,_isExpanded);
        }

        private void UpdateButtonText()
        {
            if (_taskButton == null || _taskData == null)
            {
                return;
            }

            string arrow ="▶";
            string completed = _taskData.IsCompleted ? " ✅" : "";

            _taskButton.Text = $"{arrow} {_taskData.Name}{completed}";
            if (_isExpanded)
            {
               _taskButton.Text = ""; 
            }
                
        }
    }
}