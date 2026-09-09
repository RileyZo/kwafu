using Godot;

namespace SunriseSunset
{
    public partial class MainMenu : Control
    {
        [Signal] public delegate void RepeatCountChangedEventHandler(int count);
        [Signal] public delegate void ViewSizeChangedEventHandler(Vector2I size);

        [Export] private PackedScene GameScene;
        [Export] private Button ContinueButton;
        [Export] private Vector2 TextureSize;

        public override void _Ready()
        {
            AudioService.Instance.PlayMusic(AudioID.gameBGM, true);
        }

        public override void _EnterTree()
        {
            // 更改大小时调整SubViewport的大小和视差滚动背景层的重复次数
            Resized += () =>
            {
                int count = Mathf.CeilToInt(Size.X / TextureSize.X) + 1;
                EmitSignal(SignalName.RepeatCountChanged, count);
                EmitSignal(SignalName.ViewSizeChanged, new Vector2I((int)Size.X, (int)TextureSize.Y));
            };

            UpdateContinueButtonState();
        }

        // 更新继续按钮状态
        public void UpdateContinueButtonState()
        {
            string saveId = SaveService.GetLatestAutoSaveId();
            if (saveId != null)
            {
                ContinueButton.Show();
                ContinueButton.Pressed += () =>
                {
                    SaveService.LoadGame(saveId, out string _);
                    EnterGame();
                };
            }
        }

        public void EnterGame()
        {
            GetTree().ChangeSceneToPacked(GameScene);
        }

        public void NewGame()
        {
            SaveService.UninstallSave();
            EnterGame();
        }

        public void ExitGame()
        {
            GetTree().Quit();
        }
    }
}