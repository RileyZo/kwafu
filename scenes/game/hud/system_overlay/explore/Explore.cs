using System.Collections.Generic;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
    public partial class Explore : Control
    {
        [Signal] public delegate void CreateTaskEventHandler();

        [ExportGroup("Camera Settings")]
        [Export] public Vector2 ViewOffset;
        [Export] public Vector2 ViewZoom;

        [ExportGroup("Task List")]//任务列表
        [Export] private ItemList TaskList;

        [ExportGroup("Detail Panel")]//详情页面
        [Export] private PanelContainer DetailPanel;
        [Export] private Label _detailTaskName;
        [Export] private Label _detailTaskType;
        [Export] private ProgressBar _detailProgress;
        [Export] private Label _detailDescription;

        [ExportGroup("Create Task Panel")]//新建任务面板
        [Export] private PanelContainer CreateTaskPanel;
        [Export] private OptionButton TaskTypeOption;
        [Export] private Label ExecutionTime;
        [Export] private SliderControl SliderControl;

        [ExportGroup("Task Duration")]//任务执行时间配置
        [Export] private Godot.Collections.Dictionary<string, int> _taskExecutionTimes = new()
        {
            { "寻找新区域", 10 },
            { "科学考察", 30 }
        };

        private CameraService _cameraService;
        private List<TaskData> _tasks = new List<TaskData>();//任务数据
        private Dictionary<string, string> _taskDescriptions;
        private int _taskCounter = 0;//任务序列计数器
        private int _currentTaskIndex = -1;//任务索引
        private float _updateTimer = 0f;
        private const float UPDATE_INTERVAL = 0.1f;

        public override void _Ready()
        {
            _cameraService = ServiceFinder.FindService<CameraService>(this);
            InitializeTaskDescriptions();
            SetupCameraVisibility();
            SetupSlider();
            UpdateExecutionTimeLabel();
        }

        public override void _Process(double delta)
        {
            if (_tasks.Count == 0) return;

            _updateTimer += (float)delta;
            if (_updateTimer < UPDATE_INTERVAL) return;
            _updateTimer = 0f;

            bool anyUpdated = false;
            foreach (var task in _tasks)
            {
                if (task.IsCompleted) continue;
                
                float increment = UPDATE_INTERVAL / task.ExecutionTime;
                task.Progress = Mathf.Min(1f, task.Progress + increment);
                
                if (task.Progress >= 1f)
                {
                    task.IsCompleted = true;
                    UpdateTaskListDisplay(task);
                }
                anyUpdated = true;
            }
            
            if (anyUpdated && DetailPanel.Visible && _currentTaskIndex >= 0)
            {
                UpdateDetailPanel(_tasks[_currentTaskIndex]);
            }
        }

        // 初始化方法
        private void InitializeTaskDescriptions()//初始化描述字典
        {
            _taskDescriptions = new Dictionary<string, string>
            {
                { "寻找新区域", "探索未知区域，寻找周岚，获得招笑能量。\n推翻周岚暴政，世界属于三体\n" },
                { "科学考察", "没人知道每次探索之后能得到什么，但是好奇心总是驱使着人们出发。\n科学！一切都是为了科学！\n" },
            };
        }

        private void SetupCameraVisibility()
        {
            VisibilityChanged += () =>
            {
                if (IsVisibleInTree())
                {
                    _cameraService.LockTargetPosition(ViewOffset);
                    _cameraService.ResetCameraZoom();
                    _cameraService.SetCameraZoom(ViewZoom);
                }
                else
                {
                    _cameraService.LockTargetPosition(Vector2.Zero);
                }
            };
        }

        private void SetupSlider()//滑块
        {
            SliderControl.Slider.MaxValue = 0.1;
            SliderControl.Slider.MinValue = 0.01;
            SliderControl.Slider.Step = 0.01;
            SliderControl.Apply("队伍人数", 0.03f);
            SliderControl.Slider.ValueChanged += (double value) =>
            {
                SliderControl.UpdateCurrentValueLabel((float)value);
            };
        }

        //任务类型配置
        private int GetExecutionTime(string taskType)//从字典查执行时间，找不到返回10
        {
            return _taskExecutionTimes.TryGetValue(taskType, out var time) ? time : 10;
        }

        private void UpdateExecutionTimeLabel()//获取下拉框任务类型文本
        {
            string taskType = TaskTypeOption.GetItemText(TaskTypeOption.Selected);
            ExecutionTime.Text = GetExecutionTime(taskType).ToString();
        }

        private void OnTaskTypeOptionItemSelected(long index)//下拉框选项改变触发
        {
            UpdateExecutionTimeLabel();
        }

        private void CreateTaskButton()//创建任务
        {
            CreateTaskPanel.Visible = true;
            EmitSignal(SignalName.CreateTask);
            UpdateExecutionTimeLabel();
        }

        private void OnStartTaskButtonPressed()//开始任务
        {
            // 收集表单数据
            string taskType = TaskTypeOption.GetItemText(TaskTypeOption.Selected);
            float crewCount = SliderControl.GetValue() * 100;
            int executionTime = GetExecutionTime(taskType);

            // 生成任务数据
            _taskCounter++;
            string taskName = $"#{_taskCounter} . {taskType}";
            string extraInfo = _taskDescriptions.GetValueOrDefault(taskType, "");
            string description = $"任务描述：\n{extraInfo}\n\n" +
                                 $"任务类型: {taskType}\n\n" +
                                 $"队伍人数: {crewCount:F0}\n\n" +
                                 $"执行时间: {executionTime}秒\n\n";

            AddTaskToList(taskName, 0f, taskType, executionTime, description);
        }
		//添加进任务列表
        private void AddTaskToList(string taskName, float progress, string taskType, int executionTime, string description = "")
        {
            int index = TaskList.AddItem(taskName);

            var taskData = new TaskData
            {
                Name = taskName,
                Progress = progress,
                Type = taskType,
                ExecutionTime = executionTime,
                Description = description,
                IsCompleted = false
            };

            _tasks.Add(taskData);
            TaskList.SetItemMetadata(index, _tasks.Count - 1);
        }

        //任务是否完成显示
        private void UpdateTaskListDisplay(TaskData task)
        {
            int listIndex = FindTaskListIndex(task);
            if (listIndex < 0) return;
            
            TaskList.SetItemText(listIndex, $"{task.Name} (已完成)");
        }

        private int FindTaskListIndex(TaskData task)//找任务下标
        {
            for (int i = 0; i < TaskList.ItemCount; i++)
            {
                int taskIndex = (int)TaskList.GetItemMetadata(i);
                if (taskIndex >= 0 && taskIndex < _tasks.Count && _tasks[taskIndex] == task)
                {
                    return i;
                }
            }
            return -1;
        }

        private void UpdateDetailPanel(TaskData task)//进度条更新
        {
            _detailProgress.Value = task.Progress * 100;
            
            if (task.IsCompleted && !_detailDescription.Text.Contains("已完成"))
            {
                _detailDescription.Text = task.Description + "\n\n任务已完成！";
            }
        }

        //任务详情
        private void OnTaskSelected(long index)//根据下标显示对应任务详情
        {
            int idx = (int)index;
            int taskIndex = (int)TaskList.GetItemMetadata(idx);
            if (taskIndex < 0 || taskIndex >= _tasks.Count) return;

            ShowTaskDetail(_tasks[taskIndex], taskIndex);
        }

        private void ShowTaskDetail(TaskData task, int taskIndex)//具体显示详情方法
        {
            _currentTaskIndex = taskIndex;
            
            _detailTaskName.Text = task.Name;
            _detailTaskType.Text = task.Type;
            _detailProgress.Value = task.Progress * 100;
            
            _detailDescription.Text = task.Description;
            if (task.IsCompleted)
            {
                _detailDescription.Text += "\n\n任务已完成！";
            }

            DetailPanel.Visible = true;
        }

        private class TaskData
        {
            public string Name { get; set; }
            public string Type { get; set; }
            public float Progress { get; set; }
            public int ExecutionTime { get; set; }
            public string Description { get; set; }
            public bool IsCompleted { get; set; } = false;
        }
    }
}