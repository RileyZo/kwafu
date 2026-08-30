using Godot;
using SunriseSunset;
using SunriseSunset.Definitions;

namespace SunriseSunset
{
	public partial class TechnologyContainer : ScrollContainer
	{
		[Signal] public delegate void NodeSelectedEventHandler(Technology technology);
		[Signal] public delegate void NodeSelectCancelEventHandler();


        private Vector2I _dragStartScroll;
        private TechnologyNode _currentSelectedNode = null;

        public void OnTechnologNodeCreated(TechnologyNode node)
		{
            node.SelectedStateChanged += (isSelect) =>
            {
                if (isSelect)
                {
                    // 选中时取消上一个节点的选中
                    if (_currentSelectedNode != null) _currentSelectedNode.IsSelected = false;
                    _currentSelectedNode = node;
                    EmitSignal(SignalName.NodeSelected, node.Resource);
                }
                else
                {
                    _currentSelectedNode = null;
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

        // 模拟材料交付
        public void OnDeliveredButtonPressed()
        {
            if (_currentSelectedNode != null)
            {
                Technology technology = _currentSelectedNode.Resource;
                if (technology.State == Technology.LockState.Unlockable)
                {
                    technology.StartUnlock();
                }

                if (technology.State == Technology.LockState.Unlocking)
                {
                    technology.DeliveryMaterials(technology.NextDeliveryMaterial);
                }
            }
        }

        // 关闭页面时取消选中
        public void OnPanelClosed() => EmitSignal(SignalName.NodeSelectCancel);
	}
}
