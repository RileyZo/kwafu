using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class TechnologyContainer : ScrollContainer
	{
		[Signal] public delegate void NodeSelectedEventHandler(Technology technology);
		[Signal] public delegate void NodeSelectCancelEventHandler();

        [Export(PropertyHint.None, "suffix:ms")] public ulong CancelSelectTime;

        private Vector2I _dragStartScroll;
        private TechnologyNode _lastSelectedNode = null;
        private ulong _clickStartTime;

        public void OnTechnologNodeCreated(TechnologyNode node)
		{
            node.SelectedStateChanged += (isSelect) =>
            {
                if (isSelect)
                {
                    // 选中时取消上一个节点的选中
                    if (_lastSelectedNode != null) _lastSelectedNode.IsSelected = false;
                    _lastSelectedNode = node;
                    EmitSignal(SignalName.NodeSelected, node.Resource);
                }
                else
                {
                    _lastSelectedNode = null;
                    EmitSignal(SignalName.NodeSelectCancel);
                }
            };
        }

        // 开始拖动时记录初始位置
        public void OnDragStart()
        {
            _dragStartScroll = new(
                ScrollHorizontal,
                ScrollVertical
            );
        }

        // 拖动时根据初始位置和偏移量计算当前位置
        public void OnDragMove(Vector2 offset)
        {
            ScrollHorizontal = _dragStartScroll.X - (int)offset.X;
            ScrollVertical = _dragStartScroll.Y - (int)offset.Y;
        }

        // 点击视野按钮时记录开始点击的时间
        public void OnViewButtonDown()
        {
            _clickStartTime = Time.GetTicksMsec();
        }

        // 松开视野按钮时判断是否发出取消选中信号
        public void OnViewButtonUp()
        {
            //ulong time = Time.GetTicksMsec() - _clickStartTime;
            //if (time < CancelSelectTime)
            //{
            //    if (_lastSelectedNode != null) _lastSelectedNode.IsSelected = false;
            //    EmitSignal(SignalName.NodeSelectCancel);
            //}
        }
	}
}
