using Godot;
using SunriseSunset.Definitions;
using System.Collections.Generic;

namespace SunriseSunset
{
    /// <summary>
    /// 迁徙队伍管理面板，负责显示队伍与区域相遇的UI，并支持物资交换。
    /// </summary>
    public partial class Migrationteam : HBoxContainer
    {
        [Export] private Label RegionNameLabel;
        [Export] private Label RegionInfoLabel;
        [Export] private ItemList RegionSuppliesList;
        [Export] private ItemList TeamSuppliesList;
        private TabContainer _tabContainer;
        private RegionsService _regionsService;
        private MigrationRegion _currentMeetingRegion;

        /// <summary>
        /// 队伍的物资字典。
        /// </summary>
        private readonly Dictionary<Good, int> _teamGoods = [];

        /// <summary>
        /// 区域物资列表中每个项对应的Good索引，用于点击时获取物资类型。
        /// </summary>
        private readonly List<Good> _regionGoodsByIndex = [];

        /// <summary>
        /// 队伍物资列表中每个项对应的Good索引，用于点击时获取物资类型。
        /// </summary>
        private readonly List<Good> _teamGoodsByIndex = [];

        public override void _Ready()
        {
            _tabContainer = GetParent<TabContainer>();
            _regionsService = ServiceFinder.FindService<RegionsService>(this);
            _regionsService.RegionMet += OnRegionMet;
            _regionsService.RegionLeft += OnRegionLeft;

            RegionSuppliesList.ItemClicked += OnRegionSupplyClicked;
            TeamSuppliesList.ItemClicked += OnTeamSupplyClicked;

            ClearRegionDisplay();
            UpdateTeamSuppliesList();
            HideTab();
        }

        public override void _ExitTree()
        {
            _regionsService.RegionMet -= OnRegionMet;
            _regionsService.RegionLeft -= OnRegionLeft;

            RegionSuppliesList.ItemClicked -= OnRegionSupplyClicked;
            TeamSuppliesList.ItemClicked -= OnTeamSupplyClicked;

            if (_currentMeetingRegion != null)
            {
                UnsubscribeCurrentRegion();
            }
        }

        /// <summary>
        /// 隐藏当前面板所在的Tab页。
        /// </summary>
        public void HideTab()
        {
            int tabIndex = _tabContainer.GetTabIdxFromControl(this);
            _tabContainer.SetTabHidden(tabIndex, true);
        }

        /// <summary>
        /// 显示当前面板所在的Tab页。
        /// </summary>
        public void ShowTab()
        {
            int tabIndex = _tabContainer.GetTabIdxFromControl(this);
            _tabContainer.SetTabHidden(tabIndex, false);
        }

        /// <summary>
        /// 当队伍与区域相遇时调用，显示相遇区域的信息和物资。
        /// </summary>
        /// <param name="regionId">相遇的区域ID</param>
        /// <param name="region">相遇的区域实例</param>
        private void OnRegionMet(int regionId, MigrationRegion region)
        {
            if (_currentMeetingRegion != null)
            {
                UnsubscribeCurrentRegion();
            }
            _currentMeetingRegion = region;
            _currentMeetingRegion.GoodsChanged += OnRegionGoodsChanged;

            RegionNameLabel.Text = region.RegionName;
            RegionInfoLabel.Text = $"人口: {region.Population}";

            UpdateRegionSuppliesList();
            UpdateTeamSuppliesList();
            ShowTab();
        }

        /// <summary>
        /// 当队伍与区域分离时调用，清空区域显示并取消订阅事件。
        /// </summary>
        /// <param name="regionId">分离的区域ID</param>
        /// <param name="region">分离的区域实例</param>
        private void OnRegionLeft(int regionId, MigrationRegion region)
        {
            UnsubscribeCurrentRegion();
            ClearRegionDisplay();
            HideTab();
        }

        /// <summary>
        /// 当相遇区域的物资发生变化时调用，更新区域物资列表显示。
        /// </summary>
        private void OnRegionGoodsChanged()
        {
            UpdateRegionSuppliesList();
        }

        /// <summary>
        /// 当点击区域物资列表项时调用，将物资从区域转移到队伍。
        /// </summary>
        /// <param name="index">点击的列表项索引</param>
        /// <param name="atPosition">点击位置</param>
        /// <param name="mouseButtonIndex">鼠标按键索引</param>
        private void OnRegionSupplyClicked(long index, Vector2 atPosition, long mouseButtonIndex)
        {
            Good selectedGood = _regionGoodsByIndex[(int)index];
            if (!_currentMeetingRegion.TryRemoveGood(selectedGood, 1))
            {
                return;
            }
            AddTeamGood(selectedGood, 1);
        }

        /// <summary>
        /// 当点击队伍物资列表项时调用，将物资从队伍转移到区域。
        /// </summary>
        /// <param name="index">点击的列表项索引</param>
        /// <param name="atPosition">点击位置</param>
        /// <param name="mouseButtonIndex">鼠标按键索引</param>
        private void OnTeamSupplyClicked(long index, Vector2 atPosition, long mouseButtonIndex)
        {
            Good selectedGood = _teamGoodsByIndex[(int)index];
            if (!TryRemoveTeamGood(selectedGood, 1))
            {
                return;
            }
            _currentMeetingRegion.AddGood(selectedGood, 1);
        }

        /// <summary>
        /// 更新区域物资列表的显示。
        /// </summary>
        private void UpdateRegionSuppliesList()
        {
            RegionSuppliesList.Clear();
            _regionGoodsByIndex.Clear();

            foreach (KeyValuePair<Good, int> pair in _currentMeetingRegion._goods)
            {
                _regionGoodsByIndex.Add(pair.Key);
                RegionSuppliesList.AddItem($"{pair.Key.Name}: {pair.Value}");
            }
        }

        /// <summary>
        /// 更新队伍物资列表的显示。
        /// </summary>
        private void UpdateTeamSuppliesList()
        {
            TeamSuppliesList.Clear();
            _teamGoodsByIndex.Clear();

            foreach (KeyValuePair<Good, int> pair in _teamGoods)
            {
                _teamGoodsByIndex.Add(pair.Key);
                TeamSuppliesList.AddItem($"{pair.Key.Name}: {pair.Value}");
            }
        }

        /// <summary>
        /// 向队伍添加物资。
        /// </summary>
        /// <param name="good">要添加的物资类型</param>
        /// <param name="amount">添加的数量，默认为1</param>
        private void AddTeamGood(Good good, int amount = 1)
        {
            if (_teamGoods.ContainsKey(good))
            {
                _teamGoods[good] += amount;
            }
            else
            {
                _teamGoods.Add(good, amount);
            }

            UpdateTeamSuppliesList();
        }

        /// <summary>
        /// 尝试从队伍移除物资。
        /// </summary>
        /// <param name="good">要移除的物资类型</param>
        /// <param name="amount">移除的数量，默认为1</param>
        /// <returns>移除成功返回true，否则返回false</returns>
        private bool TryRemoveTeamGood(Good good, int amount = 1)
        {
            if (!_teamGoods.TryGetValue(good, out int currentAmount) || currentAmount < amount)
            {
                return false;
            }

            int remainingAmount = currentAmount - amount;
            if (remainingAmount == 0)
            {
                _teamGoods.Remove(good);
            }
            else
            {
                _teamGoods[good] = remainingAmount;
            }

            UpdateTeamSuppliesList();
            return true;
        }

        /// <summary>
        /// 取消订阅当前相遇区域的事件。
        /// </summary>
        private void UnsubscribeCurrentRegion()
        {
            _currentMeetingRegion.GoodsChanged -= OnRegionGoodsChanged;
            _currentMeetingRegion = null;
        }

        /// <summary>
        /// 清空区域显示内容，恢复为未相遇状态。
        /// </summary>
        private void ClearRegionDisplay()
        {
            RegionNameLabel.Text = "未相遇区域";
            RegionInfoLabel.Text = "人口: 0";

            RegionSuppliesList.Clear();
            _regionGoodsByIndex.Clear();
        }
    }
}