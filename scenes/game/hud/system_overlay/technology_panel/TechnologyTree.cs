using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
    public partial class TechnologyTree : Control
    {
        [Signal] public delegate void TechnologNodeCreatedEventHandler(TechnologyNode node);
        [Signal] public delegate void VisibleRectAdjustedEventHandler(Vector2 size);

        [Export] private PackedScene TechnologyNodeScene;
        [Export] private float ViewMargin;
        [Export] private float VerticalSpacing;
        [Export] private float HorizontalSpacing;
        [Export] private float ConnectLineWidth;
        [Export] private Color ConnectLineColor;

        private TechnologyService _technologyService;
        private readonly Dictionary<Technology, TechnologyNode> _technologyMap = [];
        private TechnologyNode _lastSelectedNode = null;
        private readonly List<Vector2> _connectLinePoints = [];

        // 入节点树时就开始生成科技树
        public override void _EnterTree()
        {
            _technologyService = ServiceFinder.FindService<TechnologyService>(this);
            DrawTechnologyTree();
        }

        // 绘制科技节点之间的连接线
        public override void _Draw()
        {
            DrawMultiline(_connectLinePoints.ToArray(), ConnectLineColor, ConnectLineWidth);
        }

        // 绘制科技树
        private void DrawTechnologyTree()
        {
            // 为每个科技资源实例化节点
            foreach (Technology resource in _technologyService.Technologies)
            {
                TechnologyNode scene = TechnologyNodeScene.Instantiate<TechnologyNode>();
                AddChild(scene);
                scene.Resource = resource;
                _technologyMap.Add(resource, scene);
                EmitSignal(SignalName.TechnologNodeCreated, scene);
            }

            // 实例化布局管理器并执行布局
            var layoutManager = new TreeLayoutManager(
                _connectLinePoints,
                _technologyMap,
                _technologyService.Technologies,
                VerticalSpacing,
                HorizontalSpacing
            );
            layoutManager.ApplyLayout();

            // 调整容器可视大小
            AdjustVisibaleRect();
        }

        // 根据科技树极值大小调整容器的可视大小和中心位置
        private void AdjustVisibaleRect()
        {
            List<TechnologyNode> nodes = _technologyMap.Values.ToList();

            Vector2 maxPosition = new(
                nodes.Max(node => node.Position.X),
                nodes.Max(node => node.Position.Y)
            );

            Vector2 minPosition = new(
                nodes.Min(node => node.Position.X),
                nodes.Min(node => node.Position.Y)
            );

            Vector2 marginSize = new Vector2(ViewMargin * 2, ViewMargin * 2);
            Vector2 visibleSize = maxPosition - minPosition + marginSize;

            EmitSignal(SignalName.VisibleRectAdjusted, visibleSize);

            Position = (visibleSize - maxPosition - minPosition) / 2;
        }

        /// <summary>
        /// 科技树布局管理器，负责计算和应用节点位置
        /// </summary>
        private class TreeLayoutManager
        {
            private readonly Dictionary<Technology, TechnologyNode> _technologyMap;
            private readonly List<Technology> _technologies;
            private readonly float _verticalSpacing;
            private readonly float _horizontalSpacing;
            private readonly float _nodeWidth;

            private readonly Dictionary<Technology, List<Technology>> _childrenMap = new();
            private readonly List<Technology> _roots = new();
            private readonly Dictionary<Technology, int> _depthMap = new();
            private readonly Dictionary<Technology, float> _orderMap = new(); // 节点序号（叶子为整数，内部为子节点平均值）
            private readonly Dictionary<Technology, Vector2> _positionMap = new();
            private List<Vector2> _connectLinePoints;

            public TreeLayoutManager(
                List<Vector2> connectLinePoints,
                Dictionary<Technology, TechnologyNode> technologyMap,
                List<Technology> technologies,
                float verticalSpacing,
                float horizontalSpacing)
            {
                _connectLinePoints = connectLinePoints;
                _technologyMap = technologyMap;
                _technologies = technologies;
                _verticalSpacing = verticalSpacing;
                _horizontalSpacing = horizontalSpacing;

                // 获取节点实际宽度，若无法获取则使用默认值
                float nodeWidth = 100f;
                if (technologyMap.Count > 0)
                {
                    var firstNode = technologyMap.Values.First();
                    if (firstNode.Size.X > 0)
                        nodeWidth = firstNode.Size.X;
                }
                _nodeWidth = nodeWidth;
            }

            public void ApplyLayout()
            {
                BuildHierarchy();
                CalculateDepths();
                CalculateOrders();
                CalculatePositions();
                ApplyPositionsAndLines();
            }

            private void BuildHierarchy()
            {
                foreach (Technology technology in _technologies)
                {
                    if (technology.FrontierTechnology == null)
                    {
                        _roots.Add(technology);
                    }
                    else
                    {
                        if (!_childrenMap.TryGetValue(technology.FrontierTechnology, out var children))
                        {
                            children = new List<Technology>();
                            _childrenMap[technology.FrontierTechnology] = children;
                        }
                        children.Add(technology);
                    }
                }
            }

            private void CalculateDepths()
            {
                // 从根开始广度优先设置深度
                Queue<Technology> queue = new();
                foreach (var root in _roots)
                {
                    _depthMap[root] = 0;
                    queue.Enqueue(root);
                }

                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    int currentDepth = _depthMap[current];

                    if (_childrenMap.TryGetValue(current, out var children))
                    {
                        foreach (var child in children)
                        {
                            _depthMap[child] = currentDepth + 1;
                            queue.Enqueue(child);
                        }
                    }
                }
            }

            private void CalculateOrders()
            {
                // 使用中序遍历为叶子节点分配递增序号，内部节点取子节点序号平均值
                int leafCounter = 0;
                foreach (var root in _roots)
                {
                    AssignOrder(root, ref leafCounter);
                }
            }

            private float AssignOrder(Technology node, ref int leafCounter)
            {
                if (!_childrenMap.TryGetValue(node, out var children) || children.Count == 0)
                {
                    // 叶子节点：分配序号并返回
                    _orderMap[node] = leafCounter;
                    leafCounter++;
                    return _orderMap[node];
                }

                // 内部节点：递归计算子节点序号，然后取平均值
                float sum = 0;
                foreach (var child in children)
                {
                    sum += AssignOrder(child, ref leafCounter);
                }
                float avg = sum / children.Count;
                _orderMap[node] = avg;
                return avg;
            }

            private void CalculatePositions()
            {
                int maxDepth = 0;
                foreach (var depth in _depthMap.Values)
                    maxDepth = Mathf.Max(maxDepth, depth);

                foreach (var technology in _technologies)
                {
                    int depth = _depthMap[technology];
                    float order = _orderMap[technology];

                    // X坐标：序号乘以单位宽度（节点宽度+水平间距），这样同一深度节点间隔基本均匀
                    float x = order * (_nodeWidth + _horizontalSpacing);

                    // Y坐标：根在底部，深度越大Y越小
                    float y = (maxDepth - depth) * _verticalSpacing;

                    _positionMap[technology] = new Vector2(x, y);
                }
            }

            private void ApplyPositionsAndLines()
            {
                foreach (var kvp in _technologyMap)
                {
                    Technology technology = kvp.Key;
                    TechnologyNode node = kvp.Value;

                    if (_positionMap.TryGetValue(technology, out Vector2 position))
                    {
                        node.Position = position;
                    }

                    if (technology.FrontierTechnology != null &&
                        _technologyMap.ContainsKey(technology.FrontierTechnology) &&
                        _positionMap.TryGetValue(technology.FrontierTechnology, out Vector2 parentPos))
                    {
                        _connectLinePoints.Add(position.MoveToward(parentPos, node.OutlineRadius));
                        _connectLinePoints.Add(parentPos.MoveToward(position, node.OutlineRadius));
                    }
                }
            }
        }
    }
}