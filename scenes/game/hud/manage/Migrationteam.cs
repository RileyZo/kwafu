using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    /// <summary>
    /// 迁徙队伍管理面板，负责显示队伍与区域相遇的UI。
    /// </summary>
    public partial class Migrationteam : HBoxContainer
    {
        /// <summary>
        /// 显示区域名称的标签。
        /// </summary>
        [Export] private Label RegionNameLabel;

        /// <summary>
        /// 显示区域信息的标签。
        /// </summary>
        [Export] private Label RegionInfoLabel;

        private RegionsService _regionsService;

        /// <summary>
        /// 当前相遇的区域ID。
        /// </summary>
        private int _currentMeetingRegionId = -1;


        public override void _Ready()
        {
            _regionsService = ServiceFinder.FindService<RegionsService>(this);
			_regionsService.RegionMet += OnRegionMet;
			_regionsService.RegionLeft += OnRegionLeft;
        }

        /// <summary>
        /// 当队伍与区域相遇时调用。
        /// </summary>
        /// <param name="regionId">区域ID</param>
        /// <param name="region">区域实例</param>
        private void OnRegionMet(int regionId, MigrationRegion region)
        {
            _currentMeetingRegionId = regionId;

            // 更新区域信息
            RegionNameLabel.Text = $"区域 {regionId}";
            RegionInfoLabel.Text = $"人口: {region.Population}\n";
            
            GD.Print($"[Migrationteam] 显示区域 {regionId} 面板");
        }

        /// <summary>
        /// 当队伍与区域分离时调用。
        /// </summary>
        /// <param name="regionId">区域ID</param>
        /// <param name="region">区域实例</param>
        private void OnRegionLeft(int regionId, MigrationRegion region)
        {
            if (_currentMeetingRegionId == regionId)
            {
                _currentMeetingRegionId = -1;
                GD.Print($"[Migrationteam] 隐藏区域 {regionId} 面板");
            }
        }
    }
}