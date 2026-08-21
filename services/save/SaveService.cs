using Godot;
using SunriseSunset.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SunriseSunset
{
    public partial class SaveService : Node
    {
        public static SaveService Instance;

        // 委托定义，用于获取游戏数据
        public Func<GameData> GetGameData { get; set; }

        // 委托定义，用于应用加载的游戏数据
        public Action<GameData> ApplyGameData { get; set; }

        public GameData CurrentSave { get; private set; }

        public override void _Ready()
        {
            Instance = this;
            EnsureSaveDirectories();
        }

        /// <summary>
        /// 确保存档目录存在
        /// </summary>
        private void EnsureSaveDirectories()
        {
            DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(SaveConfig.AutoSavePath));
            DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(SaveConfig.ManualSavePath));
        }

        /// <summary>
        /// 保存游戏
        /// </summary>
        /// <param name="isAutoSave">是否为自动存档</param>
        /// <param name="notes">存档备注</param>
        /// <returns>保存是否成功</returns>
        public bool SaveGame(bool isAutoSave = false, string notes = "")
        {
            try
            {
                if (GetGameData == null)
                {
                    GD.PrintErr("GetGameData 委托未设置，无法获取游戏数据");
                    return false;
                }

                // 获取游戏数据
                var gameData = GetGameData();

                // 创建存档对象
                var save = new Save
                {
                    SaveId = Guid.NewGuid().ToString("N"),
                    TotalPlayTimeSeconds = GetTotalPlayTime(),
                    CreatedTime = DateTime.Now,
                    LastSavedTime = DateTime.Now,
                    GameVersion = SaveConfig.GameVersion,
                    SaveVersion = SaveConfig.SaveVersion,
                    IsAutoSave = isAutoSave,
                    Notes = notes,
                    GameData = gameData
                };

                // 序列化存档（不包含校验和）
                var json = JsonSerializer.Serialize(save, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
                });

                // 生成校验和
                save.Checksum = CalculateChecksum(json);

                // 重新序列化包含校验和的存档
                json = JsonSerializer.Serialize(save, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
                });

                // 生成文件名
                string fileName;
                string filePath;

                if (isAutoSave)
                {
                    fileName = $"{SaveConfig.AutoSaveFileName}{DateTime.Now:yyyyMMdd_HHmmss}_{save.SaveId}{SaveConfig.SaveFileExtension}";
                    filePath = Path.Combine(SaveConfig.AutoSavePath, fileName);
                }
                else
                {
                    fileName = $"{SaveConfig.ManualSaveFileName}{DateTime.Now:yyyyMMdd_HHmmss}_{save.SaveId}{SaveConfig.SaveFileExtension}";
                    filePath = Path.Combine(SaveConfig.ManualSavePath, fileName);
                }

                // 写入临时文件
                var tempFilePath = filePath + ".tmp";
                File.WriteAllText(ProjectSettings.GlobalizePath(tempFilePath), json);

                // 验证临时文件写入成功
                if (!File.Exists(ProjectSettings.GlobalizePath(tempFilePath)))
                {
                    GD.PrintErr("临时文件写入失败");
                    return false;
                }

                // 重命名临时文件为正式文件
                File.Move(ProjectSettings.GlobalizePath(tempFilePath), ProjectSettings.GlobalizePath(filePath));

                // 如果是自动保存，进行滚动保存
                if (isAutoSave)
                {
                    RollAutoSaves();
                }

                // 更新最后退出存档
                SaveLastExit(save);

                GD.Print($"游戏保存成功: {fileName}");
                return true;
            }
            catch (Exception ex)
            {
                GD.PrintErr($"保存游戏失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 加载游戏
        /// </summary>
        /// <param name="saveId">存档ID</param>
        /// <returns>加载是否成功</returns>
        public bool LoadGame(string saveId)
        {
            try
            {
                // 查找存档文件
                var filePath = FindSaveFile(saveId);
                if (string.IsNullOrEmpty(filePath))
                {
                    GD.PrintErr($"未找到存档: {saveId}");
                    return false;
                }

                // 读取存档内容
                var json = File.ReadAllText(ProjectSettings.GlobalizePath(filePath));
                var save = JsonSerializer.Deserialize<Save>(json, new JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
                });

                if (save == null)
                {
                    GD.PrintErr("存档反序列化失败");
                    return false;
                }

                // 验证校验和
                var checksum = save.Checksum;
                save.Checksum = null;
                var jsonWithoutChecksum = JsonSerializer.Serialize(save, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
                });
                var calculatedChecksum = CalculateChecksum(jsonWithoutChecksum);

                if (checksum != calculatedChecksum)
                {
                    GD.PrintErr("存档校验失败，存档可能已被篡改");
                    return false;
                }

                // 检查是否需要存档迁移
                if (save.SaveVersion < SaveConfig.SaveVersion)
                {
                    GD.Print($"检测到旧版本存档 (v{save.SaveVersion})，尝试迁移到 v{SaveConfig.SaveVersion}");
                    if (!MigrateSave(save))
                    {
                        GD.PrintErr("存档迁移失败");
                        return false;
                    }
                }

                // 应用游戏数据
                CurrentSave = save.GameData;
                if (ApplyGameData != null)
                {
                    ApplyGameData(CurrentSave);
                }

                GD.Print($"游戏加载成功: {saveId}");
                return true;
            }
            catch (Exception ex)
            {
                GD.PrintErr($"加载游戏失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 获取存档列表
        /// </summary>
        /// <returns>存档列表</returns>
        public List<Save> GetSaveList()
        {
            var saves = new List<Save>();

            try
            {
                // 获取上次退出存档
                var lastExitFile = Path.Combine(SaveConfig.AutoSavePath, SaveConfig.LastExitSaveFileName + SaveConfig.SaveFileExtension);
                if (File.Exists(ProjectSettings.GlobalizePath(lastExitFile)))
                {
                    var lastExitSave = LoadSaveMetadata(lastExitFile);
                    if (lastExitSave != null)
                    {
                        saves.Add(lastExitSave);
                    }
                }

                // 获取自动存档
                var autoSaves = LoadSavesFromDirectory(SaveConfig.AutoSavePath, true);
                saves.AddRange(autoSaves);

                // 获取手动存档
                var manualSaves = LoadSavesFromDirectory(SaveConfig.ManualSavePath, false);
                saves.AddRange(manualSaves);

                // 按保存时间排序
                saves = saves.OrderByDescending(s => s.LastSavedTime).ToList();
            }
            catch (Exception ex)
            {
                GD.PrintErr($"获取存档列表失败: {ex.Message}");
            }

            return saves;
        }

        /// <summary>
        /// 删除存档
        /// </summary>
        /// <param name="saveId">存档ID</param>
        /// <returns>删除是否成功</returns>
        public bool DeleteSave(string saveId)
        {
            try
            {
                var filePath = FindSaveFile(saveId);
                if (string.IsNullOrEmpty(filePath))
                {
                    GD.PrintErr($"未找到存档: {saveId}");
                    return false;
                }

                File.Delete(ProjectSettings.GlobalizePath(filePath));
                GD.Print($"存档删除成功: {saveId}");
                return true;
            }
            catch (Exception ex)
            {
                GD.PrintErr($"删除存档失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 计算校验和
        /// </summary>
        private string CalculateChecksum(string data)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(data + SaveConfig.Salt);
                var hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// 获取总游戏时间（秒）
        /// </summary>
        private long GetTotalPlayTime()
        {
            // 这里应该从某个地方获取总游戏时间
            // 暂时返回当前时间戳作为示例
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        /// <summary>
        /// 滚动自动存档
        /// </summary>
        private void RollAutoSaves()
        {
            try
            {
                var autoSaveFiles = Directory.GetFiles(ProjectSettings.GlobalizePath(SaveConfig.AutoSavePath),
                    $"*{SaveConfig.SaveFileExtension}")
                    .Where(f => !f.Contains(SaveConfig.LastExitSaveFileName))
                    .OrderByDescending(f => File.GetLastWriteTime(f))
                    .ToList();

                if (autoSaveFiles.Count > SaveConfig.ScrollSaveCount)
                {
                    // 删除最旧的存档
                    for (int i = SaveConfig.ScrollSaveCount; i < autoSaveFiles.Count; i++)
                    {
                        File.Delete(autoSaveFiles[i]);
                        GD.Print($"删除旧自动存档: {Path.GetFileName(autoSaveFiles[i])}");
                    }
                }
            }
            catch (Exception ex)
            {
                GD.PrintErr($"滚动自动存档失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 保存最后退出存档
        /// </summary>
        private void SaveLastExit(Save save)
        {
            try
            {
                var lastExitPath = Path.Combine(SaveConfig.AutoSavePath, SaveConfig.LastExitSaveFileName + SaveConfig.SaveFileExtension);

                // 创建最后退出存档的副本
                var lastExitSave = new Save
                {
                    SaveId = "LastExit",
                    TotalPlayTimeSeconds = save.TotalPlayTimeSeconds,
                    CreatedTime = save.CreatedTime,
                    LastSavedTime = DateTime.Now,
                    GameVersion = save.GameVersion,
                    SaveVersion = save.SaveVersion,
                    IsAutoSave = true,
                    Checksum = save.Checksum,
                    Notes = "最后退出自动存档",
                    GameData = save.GameData
                };

                // 重新生成校验和
                var json = JsonSerializer.Serialize(lastExitSave, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
                });
                lastExitSave.Checksum = CalculateChecksum(json);
                json = JsonSerializer.Serialize(lastExitSave, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
                });

                // 写入临时文件然后重命名
                var tempPath = lastExitPath + ".tmp";
                File.WriteAllText(ProjectSettings.GlobalizePath(tempPath), json);
                if (File.Exists(ProjectSettings.GlobalizePath(lastExitPath)))
                {
                    File.Delete(ProjectSettings.GlobalizePath(lastExitPath));
                }
                File.Move(ProjectSettings.GlobalizePath(tempPath), ProjectSettings.GlobalizePath(lastExitPath));
            }
            catch (Exception ex)
            {
                GD.PrintErr($"保存最后退出存档失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 查找存档文件
        /// </summary>
        private string FindSaveFile(string saveId)
        {
            // 在自动存档目录中查找
            var autoFiles = Directory.GetFiles(ProjectSettings.GlobalizePath(SaveConfig.AutoSavePath),
                $"*{SaveConfig.SaveFileExtension}");
            foreach (var file in autoFiles)
            {
                if (file.Contains(saveId))
                {
                    return ProjectSettings.LocalizePath(file);
                }
            }

            // 在手动存档目录中查找
            var manualFiles = Directory.GetFiles(ProjectSettings.GlobalizePath(SaveConfig.ManualSavePath),
                $"*{SaveConfig.SaveFileExtension}");
            foreach (var file in manualFiles)
            {
                if (file.Contains(saveId))
                {
                    return ProjectSettings.LocalizePath(file);
                }
            }

            return null;
        }

        /// <summary>
        /// 加载存档元数据（不包含游戏数据）
        /// </summary>
        private Save LoadSaveMetadata(string filePath)
        {
            try
            {
                var json = File.ReadAllText(ProjectSettings.GlobalizePath(filePath));
                var save = JsonSerializer.Deserialize<Save>(json, new JsonSerializerOptions
                {
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
                });

                if (save != null)
                {
                    // 清空游戏数据以节省内存
                    save.GameData = null;
                    save.Checksum = null;
                }

                return save;
            }
            catch (Exception ex)
            {
                GD.PrintErr($"加载存档元数据失败: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 从目录加载存档列表
        /// </summary>
        private List<Save> LoadSavesFromDirectory(string directoryPath, bool isAutoSave)
        {
            var saves = new List<Save>();
            var fullPath = ProjectSettings.GlobalizePath(directoryPath);

            if (!Directory.Exists(fullPath))
            {
                return saves;
            }

            var files = Directory.GetFiles(fullPath, $"*{SaveConfig.SaveFileExtension}")
                .Where(f => !f.Contains(SaveConfig.LastExitSaveFileName))
                .OrderByDescending(f => File.GetLastWriteTime(f));

            foreach (var file in files)
            {
                var save = LoadSaveMetadata(ProjectSettings.LocalizePath(file));
                if (save != null)
                {
                    saves.Add(save);
                }
            }

            return saves;
        }

        /// <summary>
        /// 存档迁移
        /// </summary>
        private bool MigrateSave(Save save)
        {
            try
            {
                // 这里实现存档迁移逻辑
                // 根据不同的版本号进行相应的数据迁移
                var originalVersion = save.SaveVersion;

                // 示例：从版本1迁移到版本2
                if (originalVersion < 2)
                {
                    // 执行版本1到版本2的迁移
                    GD.Print("执行存档版本1到版本2的迁移");
                }

                // 更新存档版本
                save.SaveVersion = SaveConfig.SaveVersion;
                save.GameVersion = SaveConfig.GameVersion;
                save.LastSavedTime = DateTime.Now;

                GD.Print($"存档迁移成功: v{originalVersion} -> v{SaveConfig.SaveVersion}");
                return true;
            }
            catch (Exception ex)
            {
                GD.PrintErr($"存档迁移失败: {ex.Message}");
                return false;
            }
        }
    }
}