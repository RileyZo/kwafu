using Godot;
using SunriseSunset.Definitions;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class Migrationteam : VBoxContainer
    {
        [Export] private Label RegionNameLabel;
        [Export] private Label RegionInfoLabel;
        [Export] private ItemList RegionSuppliesList;
        [Export] private ItemList TeamSuppliesList;
        [Export] private Button _continueButton;
        [Export] private PackedScene SliderPopupScene;
        private TabContainer _tabContainer;
        private RegionsService _regionsService;
        private MigrationRegion _currentMeetingRegion;
        private TreeManagement _treeManagement;
        private Good _selectedGood;
        private TransferDirection _currentDirection;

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

        private enum TransferDirection
        {
            RegionToTeam,
            TeamToRegion
        }

        public override void _Ready()
        {
            _tabContainer = GetParent<TabContainer>();
            _regionsService = ServiceFinder.FindService<RegionsService>(this);
            _regionsService.RegionMet += OnRegionMet;
            _regionsService.RegionLeft += OnRegionLeft;

            RegionSuppliesList.ItemClicked += OnRegionSupplyClicked;
            TeamSuppliesList.ItemClicked += OnTeamSupplyClicked;
            _regionsService.TreeManagementReady += OnTreeManagementReady;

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

        private void OnTreeManagementReady(TreeManagement treeManagement)
        {
            _treeManagement = treeManagement;
        }

        /// <summary>
        /// 继续迁徙按钮点击处理
        /// </summary>
        private void OnContinueButtonPressed()
        {
            _treeManagement.ContinueMigration();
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
        private void OnRegionMet(int regionId, MigrationRegion region)
        {
            if (_currentMeetingRegion != null)
            {
                UnsubscribeCurrentRegion();
            }
            _currentMeetingRegion = region;
            _currentMeetingRegion.GoodsChanged += OnRegionGoodsChanged;

            RegionNameLabel.Text = $"区域：{region.Id} {region.RegionName}";
            RegionInfoLabel.Text = $"人口: {region.MaxPopulation}";

            UpdateRegionSuppliesList();
            UpdateTeamSuppliesList();
            ShowTab();
        }

        /// <summary>
        /// 当队伍与区域分离时调用，清空区域显示并取消订阅事件。
        /// </summary>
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
        /// 当点击区域物资列表项时调用，弹出滑块选择数量。
        /// </summary>
        private void OnRegionSupplyClicked(long index, Vector2 atPosition, long mouseButtonIndex)
        {
            _selectedGood = _regionGoodsByIndex[(int)index];
            _currentDirection = TransferDirection.RegionToTeam;

            int maxAmount = _currentMeetingRegion.Goods[_selectedGood];
            ShowSliderPopup(_selectedGood.Name, maxAmount);
        }

        /// <summary>
        /// 当点击队伍物资列表项时调用，弹出滑块选择数量。
        /// </summary>
        private void OnTeamSupplyClicked(long index, Vector2 atPosition, long mouseButtonIndex)
        {
            _selectedGood = _teamGoodsByIndex[(int)index];
            _currentDirection = TransferDirection.TeamToRegion;

            int maxAmount = _teamGoods[_selectedGood];
            ShowSliderPopup(_selectedGood.Name, maxAmount);
        }

        /// <summary>
        /// 显示滑块弹窗。
        /// </summary>
        private void ShowSliderPopup(string title, int maxAmount)
        {
            SliderPopup popup = SliderPopupScene.Instantiate<SliderPopup>();
            popup.Confirmed += OnSliderConfirmed;
            popup.Canceled += OnSliderCanceled;
            GetTree().Root.AddChild(popup);
            popup.ShowPopup(title, maxAmount);
        }

        /// <summary>
        /// 滑块确认回调，执行物资交换。
        /// </summary>
        private void OnSliderConfirmed(int amount)
        {
            if (_currentDirection == TransferDirection.RegionToTeam)
            {
                _currentMeetingRegion.TryRemoveGood(_selectedGood, amount);
                AddTeamGood(_selectedGood, amount);
            }
            else
            {
                TryRemoveTeamGood(_selectedGood, amount);
                _currentMeetingRegion.AddGood(_selectedGood, amount);
            }

            _selectedGood = null;
        }

        /// <summary>
        /// 滑块取消回调。
        /// </summary>
        private void OnSliderCanceled()
        {
            _selectedGood = null;
        }

        /// <summary>
        /// 更新区域物资列表的显示。
        /// </summary>
        private void UpdateRegionSuppliesList()
        {
            RegionSuppliesList.Clear();
            _regionGoodsByIndex.Clear();

            foreach (KeyValuePair<Good, int> pair in _currentMeetingRegion.Goods)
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
        private void AddTeamGood(Good good, int amount)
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
        private bool TryRemoveTeamGood(Good good, int amount)
        {
            int currentAmount = _teamGoods[good];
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