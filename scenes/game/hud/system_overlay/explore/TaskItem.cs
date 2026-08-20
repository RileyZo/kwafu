using Godot;
using System;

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
        
        private TaskData _taskData;//数据
        private bool _isExpanded = false;//任务是否展开
        
        public event Action<TaskData, bool> Toggled;//任务展开收起时触发

        public void Setup(TaskData task)
        {
            _taskData = task;
            //更新按钮文本
            UpdateButtonText(false);
			_typeLabel.Text = $"{task.Type}";
			_descLabel.Text = task.Description;
            UpdateProgress(task.Progress);
        
            if (task.IsCompleted)
            {
                _taskButton.Text = $"{_taskButton.Text} ✅";
            }
        }

        public void UpdateProgress(float progress)//更新
        {
            if (_taskData == null) return;
            
            _taskData.Progress = progress;
			_progressBar.Value = progress * 100;
			_progressLabel.Text = $"进度: {progress * 100:F0}%";
  
            if (progress >= 1f && !_taskData.IsCompleted)//读完条且是否完成标签为false执行
            {
                _taskData.IsCompleted = true;
				UpdateButtonText(_isExpanded);
                _progressLabel.Text = "✅ 已完成！";
            }
        }

        public TaskData GetTaskData() => _taskData;
        public bool IsExpanded() => _isExpanded;

        private void OnButtonPressed()//按钮点击
        {
            _isExpanded = !_isExpanded;
            _detailPanel.Visible = _isExpanded;
            UpdateButtonText(_isExpanded);
            Toggled.Invoke(_taskData, _isExpanded);
        }
        
        private void UpdateButtonText(bool expanded)//更新按钮文字
        {
            if (_taskButton == null || _taskData == null) return;
            string arrow = "▶";
            string baseText = _taskData.Name;
            if (_taskData.IsCompleted)
            {
                baseText += " ✅";
            }
            
            _taskButton.Text = $"{arrow} {baseText}";
			if (expanded)
            {
                _taskButton.Text = "";
            }
        }
		public void Collapse()//强制收起
		{
			if (_isExpanded)
			{
				_isExpanded = false;
				_detailPanel.Visible = false;
				UpdateButtonText(false);
				Toggled?.Invoke(_taskData, false);
			}
		}
    }
	
    
    //任务数据类
    public class TaskData
    {
        public string Name { get; set; }//任务名称
        public string Type { get; set; }//任务类型
        public float Progress { get; set; }//任务进度
        public int ExecutionTime { get; set; }//执行时间
        public string Description { get; set; }//任务描述
        public bool IsCompleted { get; set; } = false;//任务是否完成
    }
}