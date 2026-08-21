using System.Collections.Generic;
using Godot;

namespace SunriseSunset
{
    public partial class TaskListController : Node
    {
        private const double UpdateInterval = 0.1;

        [ExportGroup("Task List")]
        [Export] private VBoxContainer _taskContainer;

        [ExportGroup("Task Item Scene")]
        [Export] private PackedScene _taskItemScene;
    	[Signal]public delegate void TaskItemToggledEventHandler(TaskData taskData,bool isExpanded);

        private readonly List<TaskData> _tasks = new();
        private readonly List<TaskItem> _taskItems = new();

        private TaskItem _currentExpandedItem;
        private int _taskCounter;
        private double _updateTimer;

        public void AddTask(TaskData taskData)
        {
            _taskCounter++;

            taskData.Name = $"#{_taskCounter} . {taskData.Type}";
            taskData.Progress = 0f;
            taskData.IsCompleted = false;

            var taskItem = _taskItemScene.Instantiate<TaskItem>();

            taskItem.Setup(taskData);
			 taskItem.Toggled += OnTaskItemToggled;

            _tasks.Add(taskData);
            _taskItems.Add(taskItem);
            _taskContainer.AddChild(taskItem);
        }

        public override void _PhysicsProcess(double delta)
        {
            if (_tasks.Count == 0)
            {
                return;
            }

            _updateTimer += delta;

            if (_updateTimer < UpdateInterval)
            {
                return;
            }

            float elapsed = (float)_updateTimer;
            _updateTimer = 0.0;

            for (int i = 0; i < _tasks.Count; i++)
            {
                TaskData task = _tasks[i];

                if (task.IsCompleted)
                {
                    continue;
                }

                float executionTime = Mathf.Max(1f,task.ExecutionTime);
                float progress = Mathf.Min(1f,task.Progress + elapsed / executionTime);
                _taskItems[i].UpdateProgress(progress);
            }
        }

        private void OnTaskItemToggled(TaskData taskData,bool isExpanded)
        {
            TaskItem selectedItem = GetTaskItemByData(taskData);
            if (isExpanded)
            {
                if (_currentExpandedItem != null &&
                    _currentExpandedItem != selectedItem)
                {
                    _currentExpandedItem.Collapse();
                }

                _currentExpandedItem = selectedItem;
                return;
            }
            if (_currentExpandedItem == selectedItem)
            {
                _currentExpandedItem = null;
            }
        }

        private TaskItem GetTaskItemByData(TaskData taskData)
        {
            foreach (TaskItem taskItem in _taskItems)
            {
                if (ReferenceEquals(taskItem.GetTaskData(),taskData))
                {
                    return taskItem;
                }
            }
            return null;
        }
    }
}