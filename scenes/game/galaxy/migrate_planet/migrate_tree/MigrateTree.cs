using Godot;
using System;

namespace SunriseSunset
{
    public partial class MigrateTree : Node2D
    {
        [Export] private Sprite2D Sprite;
        [Export] private Godot.Collections.Dictionary<State, Texture2D> StateToTextureMap = [];

        /// <summary>
        /// 迁徙树状态。
        /// </summary>
        public enum State
        {
            Infant,
            Adult,
            Elder,
            Dead,
        }

        /// <summary>
        /// 经度，是旋转值的归一化，值域为[0, 2 * PI)。
        /// </summary>
        public float Longitude
        {
            get => Rotation % (float.Pi * 2);
            set => Rotation = value;
        }

        /// <summary>
        /// 将迁徙树的贴图抬升到地表高度的位置，但是迁徙树的本体依然在地心。
        /// </summary>
        /// <param name="surfaceHeight">地表高度</param>
        public void ApplySurfaceHeight(float surfaceHeight)
        {
            Sprite.Position = new Vector2(surfaceHeight, 0);
        }

        /// <summary>
        /// 设置迁徙树状态。
        /// </summary>
        /// <param name="state"></param>
        public void SetState(State state)
        {
            Sprite.Texture = StateToTextureMap[state];
        }
    }
}