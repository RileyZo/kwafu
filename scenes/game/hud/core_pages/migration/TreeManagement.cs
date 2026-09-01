using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class TreeManagement : PanelContainer
    {
        [Signal] public delegate void TreeManagementReadyEventHandler();

        [Export] private PackedScene TreeScene;
        [Export] private SubViewport MigrationViewport;
        [Export] private Node2D MigrationWorld;
        [Export(PropertyHint.Range, "0,1,0.01")]
        private float SpawnYRatio = 0.32f;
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
        private bool _isReady = false;
        private bool _isTeamMoving = false;

        public override void _Ready()
        {
            _regionsService = ServiceFinder.FindService<RegionsService>(this);
            _regionsService.TreeManagement = this;

            MigrationViewport.SizeChanged += OnViewportSizeChanged;
            CallDeferred(MethodName.OnViewportSizeChanged);

            _teamXPosition = 0f;
            TeamSprite.Position = new Vector2(_teamXPosition, _spawnY);
            TeamSprite.Visible = false;
        }

        public override void _ExitTree()
        {
            MigrationViewport.SizeChanged -= OnViewportSizeChanged;
        }

        public override void _Process(double delta)
        {
            if (!_isTeamMoving)
            {
                return;
            }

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
        private void MoveTeamRight(float delta)
        {
            _teamXPosition += TeamSpeed * delta;

            if (_teamXPosition > _maxX)
            {
                _teamXPosition = 0f;
                _isTeamMoving = false;
                TeamSprite.Visible = false;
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
        private void EndMeeting(int regionId, Tree tree)
        {
            _isMeeting = false;
            _currentMeetingTree = null;
            _releasedMeetingTree = tree;
            _regionsService.NotifyRegionLeft(regionId, tree.GetRegion());
        }

        /// <summary>
        /// 启动迁徙队伍。
        /// </summary>
        public void StartTeamMovement()
        {
            if (_isTeamMoving)
            {
                return;
            }
            _teamXPosition = 0f;
            _isTeamMoving = true;
            TeamSprite.Visible = true;
            TeamSprite.Position = new Vector2(_teamXPosition, _spawnY);
        }

        /// <summary>
        /// 为指定区域生成一棵树。
        /// </summary>
        public Tree SpawnTree(MigrationRegion region)
        {
            if (_treesByRegionId.TryGetValue(region.Id, out Tree existingTree))
            {
                return existingTree;
            }

            Tree tree = TreeScene.Instantiate<Tree>();
            MigrationWorld.AddChild(tree);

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
        /// 当树到达左边界时调用，清理相关状态并启动迁徙队伍。
        /// </summary>
        private void OnTreeReachedLeftBoundary(Tree tree)
        {
            int regionId = tree.RegionId;
            MigrationRegion region = tree.GetRegion();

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

            OnRegionLifetimeEnded(region);

            StartTeamMovement();
        }

        /// <summary>
        /// 当树对应区域的生命周期结束时调用。
        /// </summary>
        private void OnRegionLifetimeEnded(MigrationRegion region)
        {
        }

        /// <summary>
        /// 根据区域ID获取对应的树。
        /// </summary>
        public Tree GetTreeByRegionId(int regionId)
        {
            _treesByRegionId.TryGetValue(regionId, out Tree tree);
            return tree;
        }

        /// <summary>
        /// 根据区域ID移除对应的树。
        /// </summary>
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
        /// 子视口尺寸变化时更新所有树的边界和位置。
        /// </summary>
        private void OnViewportSizeChanged()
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

            _teamXPosition = Mathf.Clamp(_teamXPosition, 0f, _maxX);
            TeamSprite.Position = new Vector2(_teamXPosition, _spawnY);

            if (!_isReady && MigrationViewport.Size.X > 100)
            {
                _isReady = true;
                EmitSignal(SignalName.TreeManagementReady);
            }
        }

        /// <summary>
        /// 获取队伍和树的移动边界。
        /// </summary>
        private void GetMovementBounds(out float minX, out float maxX, out float spawnY)
        {
            Vector2 viewportSize = MigrationViewport.Size;

            minX = -HorizontalMargin;
            maxX = viewportSize.X + HorizontalMargin;
            spawnY = viewportSize.Y * SpawnYRatio;
        }

        /// <summary>
        /// 设置队伍位置。
        /// </summary>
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
            _isTeamMoving = false;
            TeamSprite.Visible = false;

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
        public float GetTeamPosition()
        {
            return _teamXPosition;
        }

        /// <summary>
        /// 获取当前是否正在相遇。
        /// </summary>
        public bool IsMeeting()
        {
            return _isMeeting;
        }

        /// <summary>
        /// 获取队伍是否正在移动。
        /// </summary>
        public bool IsTeamMoving()
        {
            return _isTeamMoving;
        }

        /// <summary>
        /// 检查 TreeManagement 是否已就绪。
        /// </summary>
        public bool IsTreeManagementReady()
        {
            return _isReady;
        }
    }
}