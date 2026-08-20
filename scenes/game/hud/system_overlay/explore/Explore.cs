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

        [ExportGroup("Task List")]
        [Export] private VBoxContainer TaskContainer;
        
        [ExportGroup("Task Item Scene")]
        [Export] private PackedScene TaskItemScene;

        [ExportGroup("Create Task Panel")]
        [Export] private PanelContainer CreateTaskPanel;
        [Export] private OptionButton TaskTypeOption;
        [Export] private Label ExecutionTime;
        [Export] private SliderControl SliderControl;

        [ExportGroup("Task Duration(秒)")]
        [Export] private Godot.Collections.Dictionary<string, int> _taskExecutionTimes = new()
        {
            { "寻找新区域", 10 },
            { "科学考察", 30 }
        };
        [Export] private int _timeDeviation = 2;//偏差时间

        private CameraService _cameraService;
        private List<TaskData> _tasks = new List<TaskData>();//所有任务数据
        private Dictionary<string, string> _taskDescriptions;//任务类型到描述文本的映射
        private int _taskCounter = 0;//任务序号计数器
        private float _updateTimer = 0f;
        private const float UPDATE_INTERVAL = 0.1f;
        
        // 存储 TaskItem 引用
        private List<TaskItem> _taskItems = new List<TaskItem>();
        private TaskItem _currentExpandedItem = null;//记录当前展开的任务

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
            for (int i = 0; i < _tasks.Count; i++)
            {
                var task = _tasks[i];
                if (task.IsCompleted) continue;
                
                float increment = UPDATE_INTERVAL / task.ExecutionTime;
                task.Progress = Mathf.Min(1f, task.Progress + increment);
                
                if (task.Progress >= 1f)
                {
                    task.IsCompleted = true;
                }
                anyUpdated = true;
            }
            
            // 更新所有 TaskItem 的进度
            if (anyUpdated)
            {
                for (int i = 0; i < _taskItems.Count && i < _tasks.Count; i++)
                {
                    _taskItems[i].UpdateProgress(_tasks[i].Progress);
                }
            }
        }

        private void InitializeTaskDescriptions()//初始详情字典
        {
            _taskDescriptions = new Dictionary<string, string>
            {
                { "寻找新区域", "探索未知区域，寻找周岚，获得招笑能量。\n推翻周岚暴政，世界属于三体\n" },
                { "科学考察", "没人知道每次探索之后能得到什么，但是好奇心总是驱使着人们出发。\n科学！一切都是为了科学！\n" },
            };
        }

        private void SetupCameraVisibility()//摄像头初始化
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

        private void SetupSlider()//滑块初始化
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

        private int GetExecutionTime(string taskType)//从字典获取时间，找不到默认为10
        {
            int baseTime = _taskExecutionTimes.TryGetValue(taskType, out var time) ? time : 10;
            
            float randomFactor = (float)(GD.Randf() * 2 - 1);//-1 到 1 之间的随机数
            float actualTime = baseTime + _timeDeviation * randomFactor;
            
            actualTime = Mathf.Max(1f, actualTime);//确保执行时间至少为1秒
            return Mathf.RoundToInt(actualTime);
        }

        private void UpdateExecutionTimeLabel()//更新执行时间的标签
        {
            string taskType = TaskTypeOption.GetItemText(TaskTypeOption.Selected);
            ExecutionTime.Text = GetExecutionTime(taskType).ToString();
        }

        private void OnTaskTypeOptionItemSelected(long index)//下拉框切换时触发
        {
            UpdateExecutionTimeLabel();
        }

        private void CreateTaskButton()//创建任务按钮
        {
            CreateTaskPanel.Visible = true;
            EmitSignal(SignalName.CreateTask);
            UpdateExecutionTimeLabel();
        }

        private void OnStartTaskButtonPressed()//开始任务按钮
        {
            string taskType = TaskTypeOption.GetItemText(TaskTypeOption.Selected);
            float crewCount = SliderControl.GetValue() * 100;
            int executionTime = GetExecutionTime(taskType);

            _taskCounter++;
            string taskName = $"#{_taskCounter} . {taskType}";
            string extraInfo = _taskDescriptions.GetValueOrDefault(taskType, "");
            string description = $"任务描述：\n{extraInfo}\n\n" +
                                 $"任务类型: {taskType}\n\n" +
                                 $"队伍人数: {crewCount:F0}\n\n" +
                                 $"执行时间: {executionTime}秒\n\n";

            AddTaskToList(taskName, 0f, taskType, executionTime, description);
            CreateTaskPanel.Visible = false;
        }
        //添加任务
        private void AddTaskToList(string taskName, float progress, string taskType, int executionTime, string description = "")
        {
            // 创建任务数据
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

            var taskItem = TaskItemScene.Instantiate<TaskItem>();
            taskItem.Setup(taskData);
            TaskContainer.AddChild(taskItem);
            _taskItems.Add(taskItem);
            taskItem.Toggled += OnTaskItemToggled;
        }
        private void OnTaskItemToggled(TaskData task, bool isExpanded)//任务展开管理
        {
            if (isExpanded)
            {
                //如果当前有其他任务展开，先收起它
                if (_currentExpandedItem != null && _currentExpandedItem != GetTaskItemByData(task))
                {
                    //收起之前展开的任务
                    _currentExpandedItem.Collapse();
                }
                
                //记录当前展开的任务
                _currentExpandedItem = GetTaskItemByData(task);
            }
            else
            {
                //如果当前任务收起了，清空记录
                if (_currentExpandedItem == GetTaskItemByData(task))
                {
                    _currentExpandedItem = null;
                }
            }
        }
        private TaskItem GetTaskItemByData(TaskData task)
        {
            foreach (var item in _taskItems)
            {
                if (item.GetTaskData() == task)
                {
                    return item;
                }
            }
            return null;
        }
    }
}