using System;
using Godot;

namespace SunriseSunset
{
    /// <summary>
    /// 任务项控件，用于在任务列表中显示单个任务
    /// 支持展开/折叠查看任务详情，并实时更新任务进度
    /// </summary>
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

        /// <summary>
        /// 当任务项的展开/折叠状态发生变化时触发
        /// </summary>
        [Signal] public delegate void ToggledEventHandler(TaskData taskData, bool isExpanded);

        /// <summary>
        /// 初始化任务项，设置任务数据并更新UI
        /// </summary>
        /// <param name="taskData">要显示的任务数据</param>
        public void Setup(TaskData taskData)
        {
            _taskData = taskData;
            _isExpanded = false;

            _detailPanel.Visible = false;
            _typeLabel.Text = taskData.Type;
            _descLabel.Text = taskData.Description;

            UpdateProgress(taskData.Progress);
        }

        /// <summary>
        /// 更新任务进度，当进度达到100%时标记任务为已完成
        /// </summary>
        /// <param name="progress">当前进度值（0-1之间的浮点数）</param>
        public void UpdateProgress(float progress)
        {
            _taskData.Progress = Mathf.Clamp(progress, 0f, 1f);

            if (_taskData.Progress >= 1f)
            {
                _taskData.IsCompleted = true;
            }

            _progressBar.Value = _taskData.Progress * 100f;
            _progressLabel.Text = _taskData.IsCompleted ? "✅ 已完成！" : $"进度: {_taskData.Progress * 100f:F0}%";

            UpdateButtonText();
        }

        /// <summary>
        /// 获取当前任务项关联的任务数据
        /// </summary>
        /// <returns>任务数据对象</returns>
        public TaskData GetTaskData()
        {
            return _taskData;
        }

        /// <summary>
        /// 检查任务项当前是否处于展开状态
        /// </summary>
        /// <returns>true表示已展开，false表示已折叠</returns>
        public bool IsExpanded()
        {
            return _isExpanded;
        }

        /// <summary>
        /// 折叠任务项，隐藏详情面板
        /// </summary>
        public void Collapse()
        {
            if (!_isExpanded)
            {
                return;
            }

            _isExpanded = false;
            _detailPanel.Visible = false;
            UpdateButtonText();

            EmitSignal(SignalName.Toggled, _taskData, false);
        }

        /// <summary>
        /// 按钮点击事件处理，切换任务项的展开/折叠状态
        /// </summary>
        private void OnButtonPressed()
        {
            _isExpanded = !_isExpanded;
            _detailPanel.Visible = _isExpanded;

            UpdateButtonText();
            EmitSignal(SignalName.Toggled, _taskData, _isExpanded);
        }

        /// <summary>
        /// 更新任务按钮的显示文本，包括展开箭头、任务名称和完成状态
        /// </summary>
        private void UpdateButtonText()
        {
            string arrow = "▶";
            string completed = _taskData.IsCompleted ? " ✅" : "";

            _taskButton.Text = $"{arrow} {_taskData.Name}{completed}";
            if(_isExpanded)
            {
                _taskButton.Text = "";
            }
        }
    }
}