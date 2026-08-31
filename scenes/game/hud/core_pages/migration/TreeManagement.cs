using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class TreeManagement : PanelContainer
    {
        [Export] private PackedScene TreeScene;
        [Export(PropertyHint.Range, "0,1,0.01")]
        private float SpawnYRatio = 0.5f;
        [Export] private float HorizontalMargin = 0f;
        [Export] private float TeamSpeed = 50f;
        [Export] private Sprite2D TeamSprite;
        [Export] private float MeetingDistance = 16f;
        private readonly Dictionary<int, Tree> _treesByRegionId = new();
        private float InitialSpawnOffset = 20f;
        private float _teamXPosition = 0f;
        private float _minX = 0f;
        private float _maxX = 0f;
        private float _spawnY = 0f;
        private RegionsService _regionsService;
        private bool _isMeeting = false;
        private Tree _currentMeetingTree = null;
        private Tree _releasedMeetingTree = null;
        /// <summary>
        /// 节点准备就绪时调用，初始化服务和组件。
        /// </summary>
        public override void _Ready()
        {
            _regionsService = ServiceFinder.FindService<RegionsService>(this);
            _regionsService.TreeManagement = this;

            Resized += OnPanelResized;
            CallDeferred(MethodName.OnPanelResized);
            _teamXPosition = 0f;
            TeamSprite.Position = new Vector2(_teamXPosition, Size.Y * SpawnYRatio);
        }
        /// <summary>
        /// 节点退出场景树时调用，取消事件订阅。
        /// </summary>
        public override void _ExitTree()
        {
            Resized -= OnPanelResized;
        }
        /// <summary>
        /// 每帧调用，更新队伍位置和检测碰撞。
        /// </summary>
        /// <param name="delta">帧间隔时间（秒）</param>
        public override void _Process(double delta)
        {
            float frameDelta = (float)delta;
            
            if (!_isMeeting)
            {
                MoveTeamRight(frameDelta);
            }
            else
            {
                FollowMeetingTree();
            }
            
            TeamSprite.Position = new Vector2(_teamXPosition, _spawnY);
            CheckCollisions();
        }
        /// <summary>
        /// 正常状态下让队伍向右移动。
        /// </summary>
        /// <param name="delta">帧间隔时间（秒）</param>
        private void MoveTeamRight(float delta)
        {
            _teamXPosition += TeamSpeed * delta;
            if (_teamXPosition > _maxX)
            {
                _teamXPosition = 0f;
            }
        }
        /// <summary>
        /// 相遇时让队伍跟随树的当前位置。
        /// </summary>
        private void FollowMeetingTree()
        {
            _teamXPosition = _currentMeetingTree.Position.X;
        }
        /// <summary>
        /// 继续迁徙，结束当前相遇状态。
        /// </summary>
        public void ContinueMigration()
        {
            _isMeeting = false;
            _releasedMeetingTree = _currentMeetingTree;
            _currentMeetingTree = null;
            _regionsService.ClearAllMeetings();
        }
        /// <summary>
        /// 检测队伍与所有树木的碰撞。
        /// </summary>
        private void CheckCollisions()
        {
            if (_isMeeting)
            {
                return;
            }
            UpdateReleasedTreeState();
            foreach (var pair in _treesByRegionId)
            {
                int regionId = pair.Key;
                Tree tree = pair.Value;

                if (tree == _releasedMeetingTree)
                {
                    continue;
                }
                float distance = Mathf.Abs(_teamXPosition - tree.Position.X);
                if (distance <= MeetingDistance)
                {
                    StartMeeting(regionId, tree);
                    return;
                }
            }
        }
        /// <summary>
        /// 更新刚刚结束相遇的树的状态，当其距离足够远时允许重新触发相遇。
        /// </summary>
        private void UpdateReleasedTreeState()
        {
            if (_releasedMeetingTree == null)
            {
                return;
            }

            float distance = Mathf.Abs(_teamXPosition - _releasedMeetingTree.Position.X);
            if (distance > MeetingDistance * 2f)
            {
                _releasedMeetingTree = null;
            }
        }
        /// <summary>
        /// 开始与指定树相遇。
        /// </summary>
        /// <param name="regionId">区域ID</param>
        /// <param name="tree">相遇的树节点</param>
        private void StartMeeting(int regionId, Tree tree)
        {
            _isMeeting = true;
            _currentMeetingTree = tree;
            _teamXPosition = tree.Position.X;
            TeamSprite.Position = new Vector2(_teamXPosition, _spawnY);
            _regionsService.NotifyRegionMet(regionId, tree.GetRegion());
        }
        /// <summary>
        /// 结束与指定树的相遇。
        /// </summary>
        /// <param name="regionId">区域ID</param>
        /// <param name="tree">结束相遇的树节点</param>
        private void EndMeeting(int regionId, Tree tree)
        {
            _isMeeting = false;
            _currentMeetingTree = null;
            _releasedMeetingTree = tree;
            _regionsService.NotifyRegionLeft(regionId, tree.GetRegion());
        }
        /// <summary>
        /// 为指定区域生成一棵树。
        /// </summary>
        /// <param name="region">区域实例</param>
        /// <returns>生成的树节点，如果已存在则返回已有节点</returns>
        public Tree SpawnTree(MigrationRegion region)
        {
            if (_treesByRegionId.TryGetValue(region.Id, out Tree existingTree))
            {
                return existingTree;
            }
            Tree tree = TreeScene.Instantiate<Tree>();
            AddChild(tree);
            tree.TreeReachedLeftBoundary += OnTreeReachedLeftBoundary;
            GetMovementBounds(out float minX, out float maxX, out float spawnY);
            float startX = maxX - InitialSpawnOffset;
            tree.Position = new Vector2(startX, spawnY);
            tree.BindRegion(region);
            tree.SetBounds(minX, maxX);
            _treesByRegionId[region.Id] = tree;
            return tree;
        }
        /// <summary>
    /// 当树到达左边界时调用，清理相关状态。
    /// </summary>
    /// <param name="tree">到达左边界的树</param>
        private void OnTreeReachedLeftBoundary(Tree tree)
        {
            int regionId = tree.RegionId;
            if (_treesByRegionId.ContainsKey(regionId))
            {
                _treesByRegionId.Remove(regionId);
            }
            if (_isMeeting && _currentMeetingTree == tree)
            {
                _isMeeting = false;
                _currentMeetingTree = null;
                _regionsService.ClearAllMeetings();
            }
            if (_releasedMeetingTree == tree)
            {
                _releasedMeetingTree = null;
            }
        }

        /// <summary>
        /// 根据区域ID获取对应的树。
        /// </summary>
        /// <param name="regionId">区域ID</param>
        /// <returns>树节点，如果不存在则返回 null</returns>
        public Tree GetTreeByRegionId(int regionId)
        {
            _treesByRegionId.TryGetValue(regionId, out Tree tree);
            return tree;
        }
        /// <summary>
        /// 根据区域ID移除对应的树。
        /// </summary>
        /// <param name="regionId">区域ID</param>
        public void RemoveTreeByRegionId(int regionId)
        {
            Tree tree = _treesByRegionId[regionId];
            tree.TreeReachedLeftBoundary -= OnTreeReachedLeftBoundary;
            
            if (_isMeeting && _currentMeetingTree == tree)
            {
                EndMeeting(regionId, tree);
            }

            if (_releasedMeetingTree == tree)
            {
                _releasedMeetingTree = null;
            }

            _treesByRegionId.Remove(regionId);
            tree.QueueFree();
        }
        /// <summary>
        /// 面板尺寸变化时更新所有树的边界和位置。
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
                tree.Position = new Vector2(Mathf.Clamp(tree.Position.X, minX, maxX),spawnY);
            }
            _teamXPosition = Mathf.Clamp(_teamXPosition, 0f, _maxX);
            TeamSprite.Position = new Vector2(_teamXPosition, _spawnY);
        }
        /// <summary>
        /// 获取队伍和树的移动边界。
        /// </summary>
        /// <param name="minX">最小X坐标</param>
        /// <param name="maxX">最大X坐标</param>
        /// <param name="spawnY">生成Y坐标</param>
        private void GetMovementBounds(out float minX, out float maxX, out float spawnY)
        {
            minX = -HorizontalMargin;
            maxX = Size.X + HorizontalMargin;
            spawnY = Size.Y * SpawnYRatio;
        }
        /// <summary>
        /// 设置队伍位置。
        /// </summary>
        /// <param name="x">目标X坐标</param>
        public void SetTeamPosition(float x)
        {
            _teamXPosition = Mathf.Clamp(x, 0f, _maxX);
            TeamSprite.Position = new Vector2(_teamXPosition, _spawnY);
        }
        /// <summary>
        /// 重置队伍位置到起点。
        /// </summary>
        public void ResetTeamPosition()
        {
            _teamXPosition = 0f;
            if (_isMeeting)
            {
                _isMeeting = false;
                _releasedMeetingTree = _currentMeetingTree;
                _currentMeetingTree = null;
                _regionsService.ClearAllMeetings();
            }
            TeamSprite.Position = new Vector2(_teamXPosition, _spawnY);
        }
        /// <summary>
        /// 获取队伍当前位置。
        /// </summary>
        /// <returns>队伍的X坐标</returns>
        public float GetTeamPosition()
        {
            return _teamXPosition;
        }
        /// <summary>
        /// 获取当前是否正在相遇。
        /// </summary>
        /// <returns>正在相遇返回 true，否则返回 false</returns>
        public bool IsMeeting()
        {
            return _isMeeting;
        }
    }
}