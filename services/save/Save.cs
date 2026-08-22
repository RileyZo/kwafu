using Godot;
using SunriseSunset;
using System;

namespace SunriseSunset.Data
{
    public class Save : IComparable<Save>
    {
        /// <summary>
        /// 存档唯一标识符
        /// </summary>
        public string SaveId { get; set; }

        /// <summary>
        /// 存档保存时间
        /// </summary>
        public DateTime SavedTime { get; set; }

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
        public string GameDataFilePath { get; set; }

        /// <summary>
        /// 与其它存档比存档时间。
        /// </summary>
        /// <param name="other">另一个存档</param>
        /// <returns>比较结果</returns>
        public int CompareTo(Save other)
        {
            return - SavedTime.CompareTo(other.SavedTime);
        }
    }
}
