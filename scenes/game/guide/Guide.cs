using Godot;
using SunriseSunset;
using System;
using System.Threading.Tasks;

namespace SunriseSunset
{
    public partial class Guide : Button
    {
        [Export] private Hud HUD;
        [Export] private Container InfoContainer;
        [Export] private Label Title;
        [Export] private Label Content;
        [Export] private Label Prompt;

        private CameraService _cameraService;
        private bool _isReady;
        private int _currentStep = 0;
        private bool _isSwitching;

        public override void _Ready()
        {
            _cameraService = ServiceFinder.FindService<CameraService>(this);
            _ = RunGuideSequence();
            Prompt.Modulate = Colors.Transparent;

            Pressed += async () =>
            {
                if (_isReady && !_isSwitching)
                {
                    Prompt.Modulate = Colors.Transparent;
                    _isSwitching = true;
                    await SwitchToNextStep();
                    _isSwitching = false;
                }
            };
        }

        private async Task RunGuideSequence()
        {
            await ShowPlanetIntroduction();
            _ = ShowPrompt();
            _isReady = true;
        }

        private async Task SwitchToNextStep()
        {
            _isReady = false;

            switch (_currentStep)
            {
                case 0:
                    await HidePlanetIntroduction();
                    _currentStep = 1;
                    await ShowEnvironmentIntroduction();
                    _ = ShowPrompt();
                    break;
                case 1:
                    await HideEnvironmentIntroduction();
                    _currentStep = 2;
                    await ShowCivilizationIntroduction();
                    _ = ShowPrompt();
                    break;
                case 2:
                    await HideCivilizationIntroduction();
                    _currentStep = 3;
                    await ShowStarMapIntroduction();
                    QueueFree();
                    break;
            }

            if (_currentStep < 3)
            {
                _isReady = true;
            }
        }

        private async Task ShowPrompt()
        {
            Tween tween = GetTree().CreateTween();
            tween.TweenInterval(1.0f);
            tween.TweenProperty(Prompt, PropertyName.Modulate.ToString(), Colors.White, 1.0f);
        }

        private async Task ShowPlanetIntroduction()
        {
            Title.Text = "迁徙星";
            Content.Text = """
			自转一圈，三百六十年
			阳光抵达之处，已是上一个世纪的余温
			没有昼夜交替，只有一场永不停歇的追赶
			万物向西而行——追逐的永远是尚未抵达的日落
			""";

            InfoContainer.Modulate = Colors.Transparent;
            Prompt.Modulate = Colors.Transparent;
            HUD.Modulate = Colors.Transparent;

            Tween tween = GetTree().CreateTween();
            tween.TweenProperty(InfoContainer, PropertyName.Modulate.ToString(), Colors.White, 3.0f);
            tween.Parallel().TweenCallback(Callable.From(() => _cameraService.SetCameraZoom(new Vector2(0.1f, 0.1f))));
            await ToSignal(tween, Tween.SignalName.Finished);
        }

        private async Task HidePlanetIntroduction()
        {
            Tween tween = GetTree().CreateTween();
            tween.TweenProperty(InfoContainer, PropertyName.Modulate.ToString(), Colors.Transparent, 1.0f);
            await ToSignal(tween, Tween.SignalName.Finished);
        }

        private async Task ShowEnvironmentIntroduction()
        {
            Title.Text = "迁徙树";
            Content.Text = """
			在日落线诞生，在日出线燃尽
			一生都在向西行走，却始终比天慢一步
			汇入树林是迟到的聚集，脱离树林是注定的掉队
			四百二十年，一场终究追不上日落的迁徙
			""";

            Tween tween = GetTree().CreateTween();
            tween.TweenProperty(InfoContainer, PropertyName.Modulate.ToString(), Colors.White, 3.0f);
            tween.Parallel().TweenCallback(Callable.From(() => _cameraService.ResetCameraZoom()));
            tween.Parallel().TweenCallback(Callable.From(() => _cameraService.LockTargetRotation()));
            tween.TweenCallback(Callable.From(() => Engine.TimeScale = 16.0f));
            await ToSignal(tween, Tween.SignalName.Finished);
        }

        private async Task HideEnvironmentIntroduction()
        {
            Engine.TimeScale = 1.0f;
            Tween tween = GetTree().CreateTween();
            tween.TweenProperty(InfoContainer, PropertyName.Modulate.ToString(), Colors.Transparent, 1.0f);
            await ToSignal(tween, Tween.SignalName.Finished);
        }

        private async Task ShowCivilizationIntroduction()
        {
            Title.Text = "迁徙文明";
            Content.Text = """
			人在树上建屋，在树间修路
			树向东漂移，人向西迁徙
			每棵树上的生活，都是对即将离开之地的延迟告别
			每条路上的脚步，都是对尚未抵达之处的提前回应
			整条迁徙路是一个巨大的时钟，每个群落是一个相位
			用距离丈量时间，用经度标记滞后
			""";

            Tween tween = GetTree().CreateTween();
            tween.TweenProperty(InfoContainer, PropertyName.Modulate.ToString(), Colors.White, 3.0f);
            tween.Parallel().TweenCallback(Callable.From(() => _cameraService.LockTargetShadow()));
            await ToSignal(tween, Tween.SignalName.Finished);
        }

        private async Task HideCivilizationIntroduction()
        {
            Tween tween = GetTree().CreateTween();
            tween.TweenProperty(InfoContainer, PropertyName.Modulate.ToString(), Colors.Transparent, 1.0f);
            await ToSignal(tween, Tween.SignalName.Finished);
        }

        private async Task ShowStarMapIntroduction()
        {
            _cameraService.SetCameraZoom(new Vector2(0.5f, 0.5f));
            Tween tween = GetTree().CreateTween();
            tween.TweenProperty(HUD, PropertyName.Modulate.ToString(), Colors.White, 3.0f);
            await ToSignal(tween, Tween.SignalName.Finished);
        }
    }
}