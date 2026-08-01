using System;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Tech : Control
	{
		private TextureRect _Icon;
		private float _IconRadius = 0f;
		private int TechID;
		public override void _Ready()
		{
			_Icon = GetNode<TextureRect>("Icon");
			_IconRadius = _Icon.Texture.GetWidth()*0.5f;

			
		}

        public override void _Process(double delta)
		{
			
		}

        public override void _Draw()
		{
			DrawCircle(Vector2.Zero, _IconRadius*1.41f , new Color(1,1,1,1), false, 1.5f / 1, true);//圆心 半径 颜色 填充 线条宽度 抗锯齿
		}

	}
}
