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

        [Signal] public delegate void TaskItemToggledEventHandler(TaskData taskData, bool isExpanded);

        private readonly List<TaskData> _tasks = new();
        private readonly List<TaskItem> _taskItems = new();

        private TaskItem _currentExpandedItem;
        private int _taskCounter;
        private double _updateTimer;

        private static TaskListController _instance;
        public static TaskListController Instance => _instance;

        public override void _Ready()
        {
            _instance = this;
            CreateInitialCompletedTask();
        }

        public override void _ExitTree()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        private void CreateInitialCompletedTask()
        {
            _taskCounter++;

            var taskData = new TaskData
            {
                Name = $"#{_taskCounter} . 初始探索任务",
                Type = "寻找新区域",
                Progress = 1f,
                ExecutionTime = 10,
                IsCompleted = true,
                Description = "探索未知区域，寻找周岚，获得招笑能量。\n推翻周岚暴政，世界属于三体。\n\n"
            };

            AddTaskToUI(taskData);
        }

        public void CreateExploreTask(float executionTime)
        {
            _taskCounter++;

            int execTimeSeconds = (int)Mathf.Max(1f, executionTime);

            var taskData = new TaskData
            {
                Name = $"#{_taskCounter} . 寻找新区域",
                Type = "寻找新区域",
                Progress = 0f,
                ExecutionTime = execTimeSeconds,
                IsCompleted = false,
                Description = $"探索未知区域，寻找周岚，获得招笑能量。\n推翻周岚暴政，世界属于三体。\n\n⏱️ 预计时间: {execTimeSeconds}秒"
            };

            AddTaskToUI(taskData);
        }

        private void AddTaskToUI(TaskData taskData)
        {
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

                float executionTime = Mathf.Max(1f, task.ExecutionTime);
                float progress = Mathf.Min(1f, task.Progress + elapsed / executionTime);
                _taskItems[i].UpdateProgress(progress);
            }
        }

        private void OnTaskItemToggled(TaskData taskData, bool isExpanded)
        {
            TaskItem selectedItem = GetTaskItemByData(taskData);

            if (isExpanded)
            {
                if (_currentExpandedItem != null && _currentExpandedItem != selectedItem)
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
                if (ReferenceEquals(taskItem.GetTaskData(), taskData))
                {
                    return taskItem;
                }
            }

            return null;
        }

        public List<TaskData> GetAllTasks()
        {
            return _tasks;
        }
    }
}