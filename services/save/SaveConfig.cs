using Godot;
using SunriseSunset;

namespace SunriseSunset
{
    public abstract class SaveConfig
    {
        public const string GameVersion = "0.1.0";
        public const int SaveVersion = 1;
        public const string AutoSaveFileName = "AutoSave_";
        public const string ManualSaveFileName = "ManualSave_";
        public const string LastExitSaveFileName = "LastExit";
        public const string SaveFileExtension = ".sss";
        public const int ScrollSaveCount = 5;
        public const string AutoSavePath = "user://save/auto/";
        public const string ManualSavePath = "user://save/manual/";
        public const string Salt = "我们不需要做出能否防住有能力反编译出这个字符串的玩家的存档加密强度";
    }
}
