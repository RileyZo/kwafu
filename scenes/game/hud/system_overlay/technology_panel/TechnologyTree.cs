using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;
using System.Collections.Generic;
using System.Linq;

namespace SunriseSunset
{
    public partial class TechnologyTree : Control
    {
        [Signal] public delegate void VisibleRectAdjustedEventHandler(Vector2 size);
        [Signal] public delegate void SelectedTechnologyNodeEventHandler(Technology technology);
        [Signal] public delegate void SelectedCancelEventHandler();

        [Export] private PackedScene TechnologyNodeScene;
        [Export] private float VerticalSpacing;
        [Export] private float HorizontalSpacing;
        [Export] private float ConnectLineWidth;
        [Export] private Color ConnectLineColor;

        private TechnologyService _technologyService;
        private readonly Dictionary<Technology, TechnologyNode> _technologyMap = [];
        private TechnologyNode _lastSelectedNode = null;
        private readonly List<Vector2> _connectLinePoints = [];

        public override void _EnterTree()
        {
            _technologyService = ServiceFinder.FindService<TechnologyService>(this);
            DrawTechnologyTree();
        }

        public override void _Draw()
        {
            DrawMultiline(_connectLinePoints.ToArray(), ConnectLineColor, ConnectLineWidth);
        }

        private void DrawTechnologyTree()
        {
            // 为每个科技资源实例化节点
            foreach (Technology resource in _technologyService.Technologies)
            {
                TechnologyNode scene = TechnologyNodeScene.Instantiate<TechnologyNode>();
                AddChild(scene);
                scene.ApplyTechnologyRescource(resource);
                scene.SelectedStateChanged += (isSelect) =>
                {
                    if (isSelect)
                    {
                        if (_lastSelectedNode != null) _lastSelectedNode.IsSelected = false;
                        _lastSelectedNode = scene;
                        EmitSignal(SignalName.SelectedTechnologyNode, resource);
                    }
                    else
                    {
                        _lastSelectedNode = null;
                        EmitSignal(SignalName.SelectedCancel);
                    }
                };
                _technologyMap.Add(resource, scene);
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

            AdjustVisibaleRect();
        }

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

            Vector2 screenSize = GetViewportRect().Size;
            Vector2 visibleRect = maxPosition - minPosition + screenSize;

            EmitSignal(SignalName.VisibleRectAdjusted, visibleRect);

            Position = (visibleRect - maxPosition - minPosition) / 2;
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

            private readonly Dictionary<Technology, List<Technology>> _childrenMap = [];
            private readonly List<Technology> _roots = [];
            private readonly Dictionary<Technology, float> _subtreeWidthMap = [];
            private readonly Dictionary<Technology, Vector2> _positionMap = [];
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
            }

            public void ApplyLayout()
            {
                BuildHierarchy();
                CalculateSubtreeWidths();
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
                        if (!_childrenMap.TryGetValue(technology.FrontierTechnology, out List<Technology> value))
                        {
                            value = new List<Technology>();
                            _childrenMap[technology.FrontierTechnology] = value;
                        }

                        value.Add(technology);
                    }
                }
            }

            private void CalculateSubtreeWidths()
            {
                foreach (Technology root in _roots)
                {
                    CalculateSubtreeWidth(root);
                }
            }

            private float CalculateSubtreeWidth(Technology node)
            {
                if (!_childrenMap.TryGetValue(node, out List<Technology> value) || value.Count == 0)
                {
                    // 叶子节点
                    _subtreeWidthMap[node] = 1.0f;
                    return 1.0f;
                }

                float totalWidth = 0;
                foreach (Technology child in value)
                {
                    totalWidth += CalculateSubtreeWidth(child);
                }

                // 添加子节点之间的间距
                totalWidth += (value.Count - 1) * 0.5f;

                _subtreeWidthMap[node] = totalWidth;
                return totalWidth;
            }

            private void CalculatePositions()
            {
                // 找到最大深度
                int maxDepth = GetMaxDepth();

                // 为每个根节点分配水平空间的起始位置
                float currentX = 0;
                foreach (Technology root in _roots)
                {
                    PositionSubtree(root, currentX, 0, maxDepth);
                    currentX += _subtreeWidthMap[root] + _horizontalSpacing;
                }
            }

            private void PositionSubtree(Technology node, float startX, int depth, int maxDepth)
            {
                // 计算节点X坐标（子树中心）
                float nodeX;

                if (!_childrenMap.ContainsKey(node) || _childrenMap[node].Count == 0)
                {
                    // 叶子节点
                    nodeX = startX;
                }
                else
                {
                    // 计算子节点的中心位置
                    float totalChildrenWidth = 0;

                    foreach (Technology child in _childrenMap[node])
                    {
                        totalChildrenWidth += _subtreeWidthMap[child];
                    }

                    // 节点位于子节点范围的中间
                    nodeX = startX + (totalChildrenWidth - 1.0f) / 2.0f;

                    // 递归定位子节点
                    float currentChildX = startX;
                    foreach (Technology child in _childrenMap[node])
                    {
                        PositionSubtree(child, currentChildX, depth + 1, maxDepth);
                        currentChildX += _subtreeWidthMap[child] + 0.5f;
                    }
                }

                // Y坐标：从底部向上
                float y = (maxDepth - depth) * _verticalSpacing;

                _positionMap[node] = new Vector2(nodeX * _horizontalSpacing, y);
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
                        _positionMap.TryGetValue(technology.FrontierTechnology, out Vector2 aimPosition))
                    {
                        _connectLinePoints.Add(position.MoveToward(aimPosition, node.OutlineRadius));
                        _connectLinePoints.Add(aimPosition.MoveToward(position, node.OutlineRadius));
                    }
                }
            }

            private int GetMaxDepth()
            {
                int maxDepth = 0;

                foreach (Technology root in _roots)
                {
                    maxDepth = Mathf.Max(maxDepth, GetDepth(root, 0));
                }

                return maxDepth;
            }

            private int GetDepth(Technology node, int currentDepth)
            {
                if (!_childrenMap.TryGetValue(node, out List<Technology> value) || value.Count == 0)
                {
                    return currentDepth;
                }

                int maxChildDepth = currentDepth;
                foreach (Technology child in value)
                {
                    maxChildDepth = Mathf.Max(maxChildDepth,
                        GetDepth(child, currentDepth + 1));
                }

                return maxChildDepth;
            }
        }
    }
}