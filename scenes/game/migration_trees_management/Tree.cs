using System;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class Tree : AnimatedSprite2D
	{
		public int Tree_ID; // 编号
		private bool TreeGrowth = true; // 树是否背阳迁徙
		private float _Speed; // 树速度
		private float _MaxSpeed = 0; // 行星速度
		private float _Radius = 0; // 行星半径
		private float _SunAndPlanetDistance; // 日地距离
		private Vector2 _SunPosition; // 太阳坐标
		private float _Angle = 0f; // 树角度
		private float _Timer = 0f; // 加速时间

		public override void _Ready()
		{
			
		}
		public override void _Process(double delta)
		{
			if (GlobalPosition.DistanceTo(_SunPosition) >= _SunAndPlanetDistance) // 背阳判定
			{if(!TreeGrowth){TreeGrowth=true;Play("Grow");}}
			else
			{if(TreeGrowth){TreeGrowth=false;_Speed = 0;Play("Hibernate");}}

			if(_Timer<5 && TreeGrowth){ // 5秒加速
				_Timer += (float)delta;
				_Speed = Mathf.Lerp(0,_MaxSpeed*0.8f,_Timer/5);
			}
			if(TreeGrowth){
    		_Angle += _Speed * (float)delta;
    		Position = Vector2.Right.Rotated(_Angle) * _Radius; // 移动
			Rotation = _Angle + Mathf.Pi / 2f;                  // 垂直地面
			}
		}


		public void SetTree(int ID,float PlanetRotationSpeed,float _PlanetRadius,float SunAndPlanetDistance,Vector2 SunPosition,float TreeAngle) // 编号，行星速度，行星半径，日地距离，太阳坐标，起始角度
		{
			Tree_ID = ID;
			_MaxSpeed = -PlanetRotationSpeed; // 取反，对抗自转
			_Radius = _PlanetRadius;
			_SunAndPlanetDistance = SunAndPlanetDistance;
			_SunPosition = SunPosition;
			_Angle = TreeAngle;
		}

    }
}
