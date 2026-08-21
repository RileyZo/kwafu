using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset.Data
{
    public class Save
    {
        /// <summary>
        /// 存档唯一标识符
        /// </summary>
        public string SaveId { get; set; }

        /// <summary>
        /// 游戏总游玩时间（秒）
        /// </summary>
        public long TotalPlayTimeSeconds { get; set; }

        /// <summary>
        /// 存档创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 存档最后保存时间
        /// </summary>
        public DateTime LastSavedTime { get; set; }

        /// <summary>
        /// 游戏版本号
        /// </summary>
        public string GameVersion { get; set; }

        /// <summary>
        /// 存档版本号（用于存档迁移）
        /// </summary>
        public int SaveVersion { get; set; }

        /// <summary>
        /// 是否为自动存档
        /// </summary>
        public bool IsAutoSave { get; set; }

        /// <summary>
        /// 存档校验和
        /// </summary>
        public string Checksum { get; set; }

        /// <summary>
        /// 额外备注信息
        /// </summary>
        public string Notes { get; set; }

        /// <summary>
        /// 游戏数据
        /// </summary>
        public GameData GameData { get; set; }
    }
}
