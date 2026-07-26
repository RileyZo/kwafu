using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;

public partial class CelestialBody : Node2D
{
	[Signal]public delegate void 信号名EventHandler(参数列表);
	[Export] public float SunRadius = 10;
	[Export] public float RailRadius = 800;
	[Export] public float PlanetRadius = 10; 
	[Export] public float PlanetRevolution = 8f;  //公转速度
	[Export] public float PlanetRotation = 4f;    //自转速度
	[Export] public int TreesQuantity = 12; //树的数量
	private Sprite2D _Sun;
	private Sprite2D _Planet;
	private Line2D _Rail;
	private Line2D _Meridian;
	private Node2D _MigrationTrees;
	private float _RevolutionAngle = 0; //公转角度
	private float _RotationAngle = 0;   //自转角度
	private float _CycleAngle = 0;      //周期单位角度
	private ShaderMaterial _mat;		//星球光照着色器
	private Vector2 Rail;
	
	
	public override void _Ready()
	{
		_Sun = GetNode<Sprite2D>("CentralCelestialBody/sun");
		_Planet = GetNode<Sprite2D>("Planet/ThePlanet/Planet");
		_Rail = GetNode<Line2D>("Planet/PlanetRail");
		_Meridian = GetNode<Line2D>("Planet/ThePlanet/Planet/Meridian");
		_MigrationTrees = GetNode<Node2D>("Planet/ThePlanet/Planet/MigrationTrees");

        Rail = new (RailRadius, RailRadius);
		_Sun.Scale = new (SunRadius/10,SunRadius/10);
		_Planet.Scale = new (PlanetRadius/100,PlanetRadius/100);

		_mat = _Planet.Material as ShaderMaterial;
		_CycleAngle = 2 * Mathf.Pi / TreesQuantity;

		RailDraw();         // 绘制轨道
		GenerateMeridian(); // 经线和外圆绘制
		LightAndShadow();   // 星球光影(基础设置)
		
	}
	
    public override void _Process(double delta)
    {
		SetRevolutionAngle(delta); //行星公转
		SetRotationAngle(delta);   //行星自转
		SetLightAndShadow();       //光影变化
    }

	private void GoNextCycle()  // 周期快进
	{
		float rotationAngle;
		rotationAngle = Mathf.Abs(_RotationAngle);

	}
	private void SetRevolutionAngle(double delta) // 行星公转
	{
		_RevolutionAngle += PlanetRevolution/5000 * (float)delta;
    	float x = Mathf.Cos(_RevolutionAngle) * Rail.X;
    	float y = Mathf.Sin(_RevolutionAngle) * Rail.Y;
    	_Planet.Position = _Sun.Position + new Vector2(x,y);
	}
	private void SetRotationAngle(double delta)   // 行星自转
	{
		_RotationAngle += PlanetRotation/100 * (float)delta;
		_Planet.Rotation = _RotationAngle;

		if(_RotationAngle >= 2 * Mathf.Pi){_RotationAngle -= 2 * Mathf.Pi;}//自转角度简化，为周期快进服务
	}
	private void SetLightAndShadow()              // 光影变化
	{
		_mat.SetShaderParameter("light_world_pos", _Sun.Position);      //光源位置
    	_mat.SetShaderParameter("satellite_world_pos", _Planet.Position); //受体位置
		_mat.SetShaderParameter("planet_rotation", _RotationAngle);       //反转法线
	}
	private void LightAndShadow() 				  // 星球光影
	{
		_mat.SetShaderParameter("light_color", new Color(1f, 1f, 0.9f));    // 亮面
		_mat.SetShaderParameter("dark_color", new Color(0.2f, 0.2f, 0.4f));     // 暗面
		_mat.SetShaderParameter("ambient_strength", 0.5f);                      // 暗面最低亮度比
		_mat.SetShaderParameter("shadow_smoothness", 0.2f);                     // 更锐利的明暗交界(值小则锐)
		_mat.SetShaderParameter("light_intensity", 1f);                       // 整体亮度
	}
	private void RailDraw() 					  // 绘制轨道
	{
		int _pointCount = 120;
		Vector2[] points = new Vector2[_pointCount];
		for(int i=0; i<_pointCount; i++)
		{
			float angle = Mathf.Tau * i / _pointCount;
			float x = Mathf.Cos(angle) * Rail.X;
			float y = Mathf.Sin(angle) * Rail.Y;
			points[i] = _Sun.Position + new Vector2(x,y);
		}
		_Rail.Points = points;
		_Rail.Closed = true; //闭合椭圆
	}
	private void GenerateMeridian() 			  // 经线和外圆绘制
	{
    float radius = 50f;
    radius = _Planet.Texture.GetWidth()*0.5f;
    List<Vector2> points = new List<Vector2>();
    for (float angle = 0; angle <= 2 * Mathf.Pi; angle += float.Pi / 6)
    {
        Vector2 end = new Vector2(
            radius * Mathf.Sin(angle),
            radius * Mathf.Cos(angle)
        );
        points.Add(Vector2.Zero);
        points.Add(end);
    }
    int segments = 36;
    for (int i = 0; i <= segments; i++)
    {
        float angle = Mathf.Tau * i / segments;
        points.Add(
			new Vector2(
            	radius * Mathf.Sin(angle),
            	radius * Mathf.Cos(angle)
        	)
		);
    }
    _Meridian.Points = points.ToArray();
    _Meridian.Closed = false;
	}

}