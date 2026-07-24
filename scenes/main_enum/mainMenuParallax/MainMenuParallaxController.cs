using Godot;
using System.Collections.Generic;

namespace SunriseSunset
{
    public partial class MainMenuParallaxController : Node2D
    {
        [Export] public Sprite2D Layer11;
        [Export] public Sprite2D Layer10;
        [Export] public Sprite2D Layer9;
        [Export] public Sprite2D Layer8;
        [Export] public Sprite2D Layer7;
        [Export] public Sprite2D Layer6;
        [Export] public Sprite2D Layer5;
        [Export] public Sprite2D Layer4;
        [Export] public Sprite2D Layer3;
        [Export] public Sprite2D Layer2;
        [Export] public Sprite2D Layer1;
        [Export] public Sprite2D Layer0;

        [Export] public float OverscanX = 1.05f;
        [Export] public float OverscanY = 1.05f;

        private readonly List<ParallaxLayerData> _layers = new();
        private float _time = 0f;
        private Vector2 _baseCenterPosition = Vector2.Zero;
        private Vector2 _baseScale = Vector2.One;

        public override void _Ready()
        {
            BuildLayerList();
            FitLayersToScreen();
            GetViewport().SizeChanged += OnViewportSizeChanged;
        }

        public override void _ExitTree()
        {
            if (GetViewport() != null)
                GetViewport().SizeChanged -= OnViewportSizeChanged;
        }

        public override void _Process(double delta)
        {
            _time += (float)delta;

            foreach (var layer in _layers)
            {
                if (layer.Sprite == null)
                    continue;

                float xOffset = Mathf.Sin(_time * layer.Speed) * layer.Amplitude;

                layer.Sprite.Position = new Vector2(
                    _baseCenterPosition.X + xOffset,
                    _baseCenterPosition.Y
                );
            }
        }

        private void OnViewportSizeChanged()
        {
            FitLayersToScreen();
        }

        private void BuildLayerList()
        {
            _layers.Clear();

            // 数字越大越远：11 最远，0 最近
            AddLayer(Layer0, 4f, 0.08f);
            AddLayer(Layer1, 6f, 0.10f);
            AddLayer(Layer2, 8f, 0.12f);
            AddLayer(Layer3, 10f, 0.14f);
            AddLayer(Layer4, 12f, 0.16f);
            AddLayer(Layer5, 14f, 0.18f);
            AddLayer(Layer6, 18f, 0.20f);
            AddLayer(Layer7, 22f, 0.22f);
            AddLayer(Layer8, 26f, 0.26f);
            AddLayer(Layer9, 30f, 0.30f);
            AddLayer(Layer10, 36f, 0.34f);
            AddLayer(Layer11, 42f, 0.40f);
        }

        private void AddLayer(Sprite2D sprite, float amplitude, float speed)
        {
            if (sprite == null)
                return;

            _layers.Add(new ParallaxLayerData
            {
                Sprite = sprite,
                Amplitude = amplitude,
                Speed = speed
            });
        }

        private void FitLayersToScreen()
        {
            if (_layers.Count == 0)
                return;

            Sprite2D referenceLayer = FindReferenceLayer();
            if (referenceLayer == null || referenceLayer.Texture == null)
                return;

            Vector2 viewportSize = GetViewportRect().Size;
            Vector2 textureSize = referenceLayer.Texture.GetSize();

            if (textureSize.X <= 0 || textureSize.Y <= 0)
                return;

            float scaleX = (viewportSize.X / textureSize.X) * OverscanX;
            float scaleY = (viewportSize.Y / textureSize.Y) * OverscanY;

            _baseScale = new Vector2(scaleX, scaleY);
            _baseCenterPosition = viewportSize / 2f;

            foreach (var layer in _layers)
            {
                if (layer.Sprite == null)
                    continue;

                layer.Sprite.Centered = true;
                layer.Sprite.Position = _baseCenterPosition;
                layer.Sprite.Scale = _baseScale;
            }
        }

        private Sprite2D FindReferenceLayer()
        {
            foreach (var layer in _layers)
            {
                if (layer.Sprite != null && layer.Sprite.Texture != null)
                    return layer.Sprite;
            }

            return null;
        }

        private class ParallaxLayerData
        {
            public Sprite2D Sprite;
            public float Amplitude;
            public float Speed;
        }
    }
}
