using Godot;
using SunriseSunset.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SunriseSunset
{
    public static class SaveService
    {
        public static Func<MigrationPlanet> GetMigraionPlanet;
        public static Func<Region[]> GetRegions;
        public static Func<Dictionary<string, TechnologyData>> GetTechnologies;

        public static GameData CurrentSave { get; private set; }

        private static List<Save> _saveList;

        /// <summary>
        /// 存档列表（懒加载）
        /// </summary>
        public static List<Save> SaveList
        {
            get
            {
                if (_saveList == null) LoadSaveList();
                return _saveList;
            }
            private set => _saveList = value;
        }

        private static readonly JsonSerializerOptions _serializerOptions = new()
        {
            WriteIndented = true,
            IncludeFields = true,
            ReferenceHandler = ReferenceHandler.Preserve,
        };

        /// <summary>
        /// 保存游戏
        /// </summary>
        /// <param name="isAutoSave">是否为自动存档</param>
        /// <param name="notes">存档备注</param>
        /// <returns>保存是否成功</returns>
        public static bool SaveGame(out string message, bool isAutoSave = false, string notes = "")
        {
            try
            {
                // 获取游戏数据
                var gameData = new GameData
                {
                    MigrationPlanet = GetMigraionPlanet(),
                    Regions = GetRegions(),
                    Technologies = GetTechnologies(),
                };

                // 创建存档对象
                var save = new Save
                {
                    SaveId = Guid.NewGuid().ToString("N"),
                    SavedTime = DateTime.Now,
                    GameVersion = SaveConfig.GameVersion,
                    SaveVersion = SaveConfig.SaveVersion,
                    IsAutoSave = isAutoSave,
                    Notes = notes
                };

                // 确定存档路径
                string gameDataFileName = $"{save.SaveId}{SaveConfig.SaveFileExtension}";
                string gameDataFilePath = Path.Combine(SaveConfig.SaveDataPath, gameDataFileName);

                // 设置游戏数据文件路径
                save.GameDataFilePath = gameDataFilePath;

                // 序列化游戏数据
                var gameDataJson = JsonSerializer.Serialize(gameData, _serializerOptions);

                // 生成校验和
                save.Checksum = CalculateChecksum(gameDataJson);

                // 确保目录存在
                EnsureSaveDirectories();

                // 保存游戏数据到单独文件
                var gameDataFullPath = ProjectSettings.GlobalizePath(gameDataFilePath);
                File.WriteAllText(gameDataFullPath, gameDataJson);

                // 添加到存档列表
                SaveList.Add(save);
                SaveList.Sort();

                // 如果是自动保存，进行滚动保存
                if (isAutoSave)
                {
                    RollAutoSaves();
                }

                // 保存存档列表
                SaveSaveList();

                message = "保存成功";
                return true;
            }
            catch (Exception ex)
            {
                message = $"保存失败: {ex.Message}";
                GD.PrintErr(message);
                return false;
            }
        }

        /// <summary>
        /// 加载游戏
        /// </summary>
        /// <param name="saveId">存档ID</param>
        /// <returns>加载是否成功</returns>
        public static bool LoadGame(string saveId, out string message)
        {
            try
            {
                // 在存档列表中查找
                var save = SaveList.FirstOrDefault(s => s.SaveId == saveId);
                if (save == null)
                {
                    message = $"存档不存在";
                    GD.PrintErr(message);
                    return false;
                }

                // 读取游戏数据
                var gameDataFullPath = ProjectSettings.GlobalizePath(save.GameDataFilePath);
                if (!File.Exists(gameDataFullPath))
                {
                    message = "游戏数据文件不存在";
                    GD.PrintErr(message);
                    return false;
                }

                var gameDataJson = File.ReadAllText(gameDataFullPath);

                // 验证校验和
                var calculatedChecksum = CalculateChecksum(gameDataJson);
                if (save.Checksum != calculatedChecksum)
                {
                    message = "存档校验失败";
                    GD.PrintErr(message);
                    return false;
                }

                // 检查是否需要存档迁移
                if (save.SaveVersion < SaveConfig.SaveVersion)
                {
                    message = "存档版本过低";
                    GD.PrintErr(message);
                    return false;
                }

                // 反序列化游戏数据
                var gameData = JsonSerializer.Deserialize<GameData>(gameDataJson, _serializerOptions);
                if (gameData == null)
                {
                    message = "游戏数据反序列化失败";
                    GD.PrintErr(message);
                    return false;
                }

                // 应用游戏数据
                CurrentSave = gameData;

                message = $"游戏加载成功";
                return true;
            }
            catch (Exception ex)
            {
                message = $"加载游戏失败: {ex.Message}";
                GD.PrintErr(message);
                return false;
            }
        }

        /// <summary>
        /// 获取最新存档的ID
        /// </summary>
        /// <returns>最新存档的ID，如果没有则返回null</returns>
        public static string GetLatestAutoSaveId()
        {
            try
            {
                if (SaveList.Count == 0) return null;

                SaveList.Sort();
                return SaveList[0].SaveId;
            }
            catch (Exception ex)
            {
                GD.PrintErr($"获取最新存档ID失败: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 删除存档
        /// </summary>
        /// <param name="saveId">存档ID</param>
        /// <returns>删除是否成功</returns>
        public static bool DeleteSave(string saveId, out string message)
        {
            try
            {
                var save = SaveList.FirstOrDefault(s => s.SaveId == saveId);
                if (save == null)
                {
                    message = $"未找到存档";
                    GD.PrintErr(message);
                    return false;
                }

                // 删除游戏数据文件
                var gameDataFullPath = ProjectSettings.GlobalizePath(save.GameDataFilePath);
                if (File.Exists(gameDataFullPath))
                {
                    File.Delete(gameDataFullPath);
                }

                // 从列表中移除
                SaveList.Remove(save);

                // 保存存档列表
                SaveSaveList();

                message = $"存档删除成功";
                return true;
            }
            catch (Exception ex)
            {
                message = $"删除存档失败: {ex.Message}";
                GD.PrintErr(message);
                return false;
            }
        }

        /// <summary>
        /// 卸载存档
        /// </summary>
        public static void UninstallSave() => CurrentSave = null;

        /// <summary>
        /// 加载存档列表
        /// </summary>
        private static void LoadSaveList()
        {
            try
            {
                var saveListFullPath = ProjectSettings.GlobalizePath(SaveConfig.SaveListPath + SaveConfig.SaveListFileName + SaveConfig.SaveFileExtension);

                if (File.Exists(saveListFullPath))
                {
                    var json = File.ReadAllText(saveListFullPath);
                    var saves = JsonSerializer.Deserialize<List<Save>>(json, _serializerOptions);

                    if (saves != null)
                    {
                        SaveList = saves;
                    }
                    else
                    {
                        SaveList = new List<Save>();
                    }
                }
                else
                {
                    SaveList = new List<Save>();
                }
            }
            catch (Exception ex)
            {
                GD.PrintErr($"加载存档列表失败: {ex.Message}");
                SaveList = new List<Save>();
            }
        }

        /// <summary>
        /// 保存存档列表
        /// </summary>
        private static void SaveSaveList()
        {
            try
            {
                EnsureSaveDirectories();

                var saveListFullPath = ProjectSettings.GlobalizePath(SaveConfig.SaveListPath + SaveConfig.SaveListFileName + SaveConfig.SaveFileExtension);
                var json = JsonSerializer.Serialize(SaveList, _serializerOptions);

                File.WriteAllText(saveListFullPath, json);
            }
            catch (Exception ex)
            {
                GD.PrintErr($"保存存档列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 确保存档目录存在
        /// </summary>
        private static void EnsureSaveDirectories()
        {
            DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(SaveConfig.SaveListPath));
            DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(SaveConfig.SaveDataPath));
        }

        /// <summary>
        /// 计算校验和
        /// </summary>
        private static string CalculateChecksum(string data)
        {
            var bytes = Encoding.UTF8.GetBytes(data + SaveConfig.Salt);
            var hash = SHA256.HashData(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }

        /// <summary>
        /// 滚动自动存档
        /// </summary>
        private static void RollAutoSaves()
        {
            try
            {
                var autoSaves = SaveList.Where(s => s.IsAutoSave).OrderByDescending(s => s.SavedTime).ToList();

                if (autoSaves.Count > SaveConfig.ScrollSaveCount)
                {
                    // 删除最旧的存档
                    for (int i = SaveConfig.ScrollSaveCount; i < autoSaves.Count; i++)
                    {
                        var saveToDelete = autoSaves[i];

                        // 删除游戏数据文件
                        var gameDataFullPath = ProjectSettings.GlobalizePath(saveToDelete.GameDataFilePath);
                        if (File.Exists(gameDataFullPath))
                        {
                            File.Delete(gameDataFullPath);
                        }

                        // 从列表中移除
                        SaveList.Remove(saveToDelete);

                        GD.Print($"删除旧自动存档: {saveToDelete.SaveId}");
                    }
                }
            }
            catch (Exception ex)
            {
                GD.PrintErr($"滚动自动存档失败: {ex.Message}");
            }
        }
    }
}