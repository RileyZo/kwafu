using Godot;
using SunriseSunset;
using System;
using System.Collections.Generic;

namespace SunriseSunset
{
	public partial class ParallaxBackground : Control
	{
		[Export] public Godot.Collections.Dictionary<Parallax2D, TextureRect> ParallaxLayers = new();

		private List<Layer> _layers;

		private class Layer(Parallax2D parallax, TextureRect textrue)
		{
			public Parallax2D Parallax = parallax;
			public TextureRect Texture = textrue;
		}

        public override void _Ready()
        {
			_layers = new();

			foreach (var (parallax, texure) in ParallaxLayers)
				_layers.Add(new Layer(parallax, texure));

			UpdateBackgroundSize();
			Resized += UpdateBackgroundSize;
        }

		public void UpdateBackgroundSize()
		{
			foreach (var layer in _layers)
			{
				float y = Size.Y;
				float x = layer.Texture.Size.X / layer.Texture.Size.Y * y;
				layer.Texture.Size = new Vector2(x, y);
				layer.Parallax.RepeatTimes = (int)Math.Ceiling(Size.X / x) + 1;
                layer.Parallax.RepeatSize = new Vector2(x, 0);
			}
		}
	}
}
