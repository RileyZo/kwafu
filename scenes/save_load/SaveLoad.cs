using Godot;
using SunriseSunset;

namespace SunriseRunset
{
    public partial class SaveLoad : Control
    {
        [Signal] public delegate void EnterGameEventHandler();
        [Signal] public delegate void ButtonDisabledStateChangedEventHandler(bool isDisabled);
        [Signal] public delegate void CloedEventHandler();

        [Export] private PackedScene SaveItemScene;
        [Export] private Container ItemListContainer;

        private string _currentSelectSaveId = null;
        private Button _currentSelectButton = null;

        public override void _Ready()
        {
            UpdateList();
        }

        public void UpdateList()
        {
            _currentSelectButton = null;
            _currentSelectSaveId = null;
            foreach (var item in ItemListContainer.GetChildren()) item.QueueFree();
            EmitSignal(SignalName.ButtonDisabledStateChanged, true);

            var saves = SaveService.SaveList;

            foreach (var save in saves)
            {
                var item = SaveItemScene.Instantiate<SaveItem>();

                item.ApplyLabel(
                    savedTime: save.SavedTime.ToString(),
                    gameVersion: save.GameVersion,
                    saveType: save.IsAutoSave ? "自动存档" : "手动存档"
                );

                item.Button.Toggled += (isToggled) =>
                {
                    if (isToggled)
                    {
                        if (_currentSelectButton != null) _currentSelectButton.SetPressedNoSignal(false);
                        else EmitSignal(SignalName.ButtonDisabledStateChanged, false);
                        _currentSelectSaveId = save.SaveId;
                        _currentSelectButton = item.Button;
                    }
                    else
                    {
                        _currentSelectButton = null;
                        _currentSelectSaveId = null;
                        EmitSignal(SignalName.ButtonDisabledStateChanged, true);
                    }
                };

                ItemListContainer.AddChild(item);
            }
        }

        public async void OnLoadGameButtonPressed()
        {
            bool isSuccess = SaveService.LoadGame(_currentSelectSaveId, out string message);
            if (isSuccess)
            {
                EmitSignal(SignalName.EnterGame);
            }
            else
            {
                ShowPromptWindow("加载失败", message);
            }
        }

        public async void OnDeleteButtonPressed()
        {
            bool isSuccess = SaveService.DeleteSave(_currentSelectSaveId, out string message);
            ShowPromptWindow(isSuccess ? "删除成功" : "删除失败", message);
            UpdateList();
        }

        public void OnCloedButtonPressed() => EmitSignal(SignalName.Cloed);

        private void ShowPromptWindow(string title, string message)
        {
            var window = new AcceptDialog
            {
                Title = title,
                OkButtonText = "确定",
                DialogText = message,
                DialogAutowrap = true,
            };
            AddChild(window);
            window.Size = (Vector2I)(GetViewportRect().Size / 4);
            window.Position = (Vector2I)(GetViewportRect().Size / 2) + window.Size / 2;
            window.Show();
        }
    }
}