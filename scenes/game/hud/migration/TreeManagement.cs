using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    /// <summary>
    /// 树木管理面板，负责管理所有区域的树木、队伍移动以及队伍与树木的相遇检测。
    /// </summary>
    public partial class TreeManagement : PanelContainer
    {
        [Export] private PackedScene TreeScene;

        [Export(PropertyHint.Range, "0,1,0.01")]
        private float SpawnYRatio = 0.5f;
        [Export] private float HorizontalMargin = 0f;

        /// <summary>
        /// 相遇判定阈值，当队伍与区域的位置差值小于此值时视为相遇。
        /// </summary>
        [Export(PropertyHint.Range, "0,10,0.5")]
        private float MeetThreshold = 2.0f;

        /// <summary>
        /// 队伍每帧移动速度（像素/秒）。
        /// </summary>
        [Export] private float TeamSpeed = 50f;

        /// <summary>
        /// 队伍精灵节点，用于可视化队伍位置。
        /// </summary>
        [Export] private Sprite2D TeamSprite;

        /// <summary>
        /// 存储所有区域ID与对应树的映射。
        /// </summary>
        private readonly Dictionary<int, Tree> _treesByRegionId = new();

        /// <summary>
        /// 树木生成时相对于右边界的初始偏移量。
        /// </summary>
        private float InitialSpawnOffset = 20f;

        /// <summary>
        /// 队伍的当前X坐标。
        /// </summary>
        private float _teamXPosition = 0f;

        /// <summary>
        /// 区域的左边界。
        /// </summary>
        private float _minX = 0f;

        /// <summary>
        /// 区域的右边界。
        /// </summary>
        private float _maxX = 0f;

        /// <summary>
        /// 区域的Y坐标。
        /// </summary>
        private float _spawnY = 0f;

        /// <summary>
        /// 区域管理服务的引用。
        /// </summary>
        private RegionsService _regionsService;

        public override void _Ready()
        {
            _regionsService = ServiceFinder.FindService<RegionsService>(this);

            Resized += OnPanelResized;
            CallDeferred(MethodName.OnPanelResized);
            // 初始化队伍位置到最左边
            _teamXPosition = 0f;
            TeamSprite.Position = new Vector2(_teamXPosition, Size.Y * SpawnYRatio);
        }

        public override void _Process(double delta)
        {
            // 队伍从左向右移动
            _teamXPosition += TeamSpeed * (float)delta;
            // 如果队伍超出右边界，重置到左边界
            if (_teamXPosition > _maxX)
            {
                _teamXPosition = 0f;
            }
            // 更新队伍位置
            TeamSprite.Position = new Vector2(_teamXPosition, _spawnY);
            // 检测所有树木与队伍的相遇状态
            CheckAllMeetings();
        }

        /// <summary>
        /// 为指定区域生成一棵树。
        /// </summary>
        /// <param name="region">要绑定树木的区域</param>
        /// <returns>生成的树实例。如果该区域已存在树，则返回已存在的树</returns>
        public Tree SpawnTree(MigrationRegion region)
        {
            if (_treesByRegionId.TryGetValue(region.Id, out var existingTree))
            {
                return existingTree;
            }

            var tree = TreeScene.Instantiate<Tree>();
            AddChild(tree);

            GetMovementBounds(out float minX, out float maxX, out float spawnY);

            float startX = maxX - InitialSpawnOffset;
            tree.Position = new Vector2(startX, spawnY);
            tree.SetBounds(minX, maxX);
            tree.BindRegion(region);

            _treesByRegionId[region.Id] = tree;

            return tree;
        }

        /// <summary>
        /// 根据区域ID获取对应的树。
        /// </summary>
        /// <param name="regionId">区域ID</param>
        /// <returns>对应的树实例；如果未找到则返回 null</returns>
        public Tree GetTreeByRegionId(int regionId)
        {
            _treesByRegionId.TryGetValue(regionId, out var tree);
            return tree;
        }

        /// <summary>
        /// 根据区域ID移除对应的树。
        /// </summary>
        /// <param name="regionId">要移除的区域ID</param>
        public void RemoveTreeByRegionId(int regionId)
        {
            _treesByRegionId.Remove(regionId, out var tree);
            tree.QueueFree();
        }

        /// <summary>
        /// 当面板大小变化时调用，更新所有树木的移动边界和位置。
        /// </summary>
        private void OnPanelResized()
        {
            GetMovementBounds(out float minX, out float maxX, out float spawnY);
            _minX = minX;
            _maxX = maxX;
            _spawnY = spawnY;

            foreach (var pair in _treesByRegionId)
            {
                Tree tree = pair.Value;
                tree.SetBounds(minX, maxX);
                tree.Position = new Vector2(Mathf.Clamp(tree.Position.X, minX, maxX), spawnY);
            }
			_teamXPosition = Mathf.Clamp(_teamXPosition, 0f, maxX);
			TeamSprite.Position = new Vector2(_teamXPosition, spawnY);
        }

        /// <summary>
        /// 计算树木的移动边界和生成位置。
        /// </summary>
        /// <param name="minX">树木移动的左边界</param>
        /// <param name="maxX">树木移动的右边界</param>
        /// <param name="spawnY">树木生成的Y坐标</param>
        private void GetMovementBounds(out float minX, out float maxX, out float spawnY)
        {
            minX = -HorizontalMargin;
            maxX = Size.X + HorizontalMargin;
            spawnY = Size.Y * SpawnYRatio;
        }

        /// <summary>
        /// 检测所有树木是否与队伍相遇，并通过 RegionsService 发送相遇/分离通知。
        /// </summary>
        private void CheckAllMeetings()
        {
            foreach (var kvp in _treesByRegionId)
            {
                int regionId = kvp.Key;
                Tree tree = kvp.Value;

                float treeX = tree.Position.X;
                bool isMeeting = Mathf.Abs(_teamXPosition - treeX) <= MeetThreshold;

                bool wasMeeting = _regionsService.IsRegionMeeting(regionId);

                if (isMeeting != wasMeeting)
                {
                    if (isMeeting)
                    {
                        _regionsService.NotifyRegionMet(regionId, tree.GetRegion());
                    }
                    else
                    {
                        _regionsService.NotifyRegionLeft(regionId, tree.GetRegion());
                    }
                }
            }
        }

        /// <summary>
        /// 手动设置队伍位置。
        /// </summary>
        /// <param name="x">新的X坐标</param>
        public void SetTeamPosition(float x)
        {
            _teamXPosition = Mathf.Clamp(x, 0f, _maxX);
            TeamSprite.Position = new Vector2(_teamXPosition, TeamSprite.Position.Y);
        }

        /// <summary>
        /// 重置队伍位置到起点，并清除所有相遇状态。
        /// </summary>
        public void ResetTeamPosition()
        {
            _teamXPosition = 0f;
            TeamSprite.Position = new Vector2(_teamXPosition, TeamSprite.Position.Y);
            _regionsService.ClearAllMeetings();
        }

        /// <summary>
        /// 获取队伍当前X坐标。
        /// </summary>
        /// <returns>队伍当前X坐标</returns>
        public float GetTeamPosition()
        {
            return _teamXPosition;
        }

        /// <summary>
        /// 绘制面板上的水平辅助线。
        /// </summary>
        public override void _Draw()
        {
            float yPos = Size.Y * 0.5f;
            DrawLine(new Vector2(0, yPos), new Vector2(Size.X, yPos), Colors.White, 1.0f);
        }
    }
}