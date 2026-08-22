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
        [Signal] public delegate void SaveLoadCompletedEventHandler();

        public static SaveService Instance;
        public Func<GameData> GetGameData { get; set; }
        public GameData CurrentSave { get; private set; }

        private readonly JsonSerializerOptions _serializerOptions = new()
        {
            WriteIndented = true,
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve
        };

        public override void _Ready()
        {
            Instance = this;
            EnsureSaveDirectories();
        }

        /// <summary>
        /// 保存游戏
        /// </summary>
        /// <param name="isAutoSave">是否为自动存档</param>
        /// <param name="notes">存档备注</param>
        /// <returns>保存是否成功</returns>
        public bool SaveGame(out string message, bool isAutoSave = false, string notes = "")
        {
            try
            {
                // 获取游戏数据
                var gameData = GetGameData();

                // 创建存档对象
                var save = new Save
                {
                    SaveId = Guid.NewGuid().ToString("N"),
                    SavedTime = DateTime.Now,
                    GameVersion = SaveConfig.GameVersion,
                    SaveVersion = SaveConfig.SaveVersion,
                    IsAutoSave = isAutoSave,
                    Notes = notes,
                    GameData = gameData
                };

                // 序列化存档（不包含校验和）
                var json = JsonSerializer.Serialize(save, _serializerOptions);

                // 生成校验和
                save.Checksum = CalculateChecksum(json);

                // 重新序列化包含校验和的存档
                json = JsonSerializer.Serialize(save, _serializerOptions);

                // 生成文件名
                string fileName;
                string filePath;

                if (isAutoSave)
                {
                    fileName = $"{SaveConfig.AutoSaveFileName}{save.SaveId}{SaveConfig.SaveFileExtension}";
                    filePath = Path.Combine(SaveConfig.AutoSavePath, fileName);
                }
                else
                {
                    fileName = $"{SaveConfig.ManualSaveFileName}{save.SaveId}{SaveConfig.SaveFileExtension}";
                    filePath = Path.Combine(SaveConfig.ManualSavePath, fileName);
                }

                // 写入临时文件
                var tempFilePath = filePath + ".tmp";
                File.WriteAllText(ProjectSettings.GlobalizePath(tempFilePath), json);

                // 验证临时文件写入成功
                if (!File.Exists(ProjectSettings.GlobalizePath(tempFilePath)))
                {
                    message = "文件保存中断";
                    GD.PrintErr(message);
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

                message = "保存成功";
                return true;
            }
            catch
            {
                message = $"保存失败";
                GD.PrintErr(message);
                return false;
            }
        }

        /// <summary>
        /// 加载游戏
        /// </summary>
        /// <param name="saveId">存档ID</param>
        /// <returns>加载是否成功</returns>
        public bool LoadGame(string saveId, out string message)
        {
            try
            {
                // 查找存档文件
                var filePath = FindSaveFile(saveId);
                if (string.IsNullOrEmpty(filePath))
                {
                    message = $"存档不存在";
                    GD.PrintErr(message);
                    return false;
                }

                // 读取存档内容
                var json = File.ReadAllText(ProjectSettings.GlobalizePath(filePath));
                var save = JsonSerializer.Deserialize<Save>(json, _serializerOptions);

                if (save == null)
                {
                    message = "存档反序列化失败";
                    GD.PrintErr(message);
                    return false;
                }

                // 验证校验和
                var checksum = save.Checksum;
                save.Checksum = null;
                var jsonWithoutChecksum = JsonSerializer.Serialize(save, _serializerOptions);
                var calculatedChecksum = CalculateChecksum(jsonWithoutChecksum);

                if (checksum != calculatedChecksum)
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

                // 应用游戏数据
                CurrentSave = save.GameData;

                message = $"游戏加载成功";
                return true;
            }
            catch
            {
                message = $"加载游戏失败";
                GD.PrintErr(message);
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
                var autoSaves = LoadSavesFromDirectory(SaveConfig.AutoSavePath);
                saves.AddRange(autoSaves);

                // 获取手动存档
                var manualSaves = LoadSavesFromDirectory(SaveConfig.ManualSavePath);
                saves.AddRange(manualSaves);

                // 按保存时间排序
                saves = saves.OrderByDescending(s => s.SavedTime).ToList();
            }
            catch
            {
                GD.PrintErr($"获取存档列表失败");
            }

            return saves;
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
                var filePath = FindSaveFile(saveId);
                if (string.IsNullOrEmpty(filePath))
                {
                    message = $"未找到存档";
                    GD.PrintErr(message);
                    return false;
                }

                File.Delete(ProjectSettings.GlobalizePath(filePath));
                message = $"存档删除成功";
                return true;
            }
            catch (Exception)
            {
                message = $"删除存档失败";
                GD.PrintErr(message);
                return false;
            }
        }


        /// <summary>
        /// 确保存档目录存在
        /// </summary>
        private static void EnsureSaveDirectories()
        {
            DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(SaveConfig.AutoSavePath));
            DirAccess.MakeDirRecursiveAbsolute(ProjectSettings.GlobalizePath(SaveConfig.ManualSavePath));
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
                    SavedTime = DateTime.Now,
                    GameVersion = save.GameVersion,
                    SaveVersion = save.SaveVersion,
                    IsAutoSave = true,
                    Checksum = save.Checksum,
                    Notes = "最后退出自动存档",
                    GameData = save.GameData
                };

                // 重新生成校验和
                var json = JsonSerializer.Serialize(lastExitSave, _serializerOptions);
                lastExitSave.Checksum = CalculateChecksum(json);
                json = JsonSerializer.Serialize(lastExitSave, _serializerOptions);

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
        private static string FindSaveFile(string saveId)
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
                var save = JsonSerializer.Deserialize<Save>(json, _serializerOptions);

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
        private List<Save> LoadSavesFromDirectory(string directoryPath)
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
    }
}