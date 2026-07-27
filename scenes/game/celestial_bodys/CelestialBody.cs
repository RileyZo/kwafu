using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;

public partial class CelestialBody : Node2D
{
	[Signal]public delegate void OnSimulationAccelerationEndedEventHandler();  //周期快进结束信号
	[Signal]public delegate void OnMigrationTreeReachedCriticalEventHandler(float _CycleNumber);  //周期结束信号
	[Signal]public delegate void OnStartAddTreeEventHandler();  //开始生成迁徙树信号，只发往 MigrationTrees 脚本
	[Export] public float SunRadius = 10;
	[Export] public float RailRadius = 800;
	[Export] public float PlanetRadius = 10; 
	[Export] public float PlanetRevolution = 8f;  //公转速度
	[Export] public float PlanetRotation = 4f;    //自转速度(外设,未转化,不是直接速度)
			public float _PlanetRotation;         //自转速度(可调用)
	[Export] public int TreesQuantity = 12; //树的数量
	private Sprite2D _Sun;
	private Sprite2D _Planet;
	private Line2D _Rail;
	private Line2D _Meridian;
	private Node2D _MigrationTrees;
	private float _RevolutionAngle = 0; // 公转角度
	private float _RotationAngle = 0;   // 自转角度
	private bool FastForwardIng = false;
	private float _CycleAngle = 0;                 // 周期单位角度
	private float SimulationAddMagnification = 9f; // 模拟倍率提升速度(数字为参考，有实际作用，但无实际意义，公式：最高速度=基础*SimulationAddMagnification)
	public int _CycleNumber = 0;                   // 结算周期计数 ( 初始为 0 ,结算加 1 ) , 外部可读取(不建议)。
	private float a; // 已转动绝对值
	private float b; // 下一节点的角度
	private float c; // 中点
	private ShaderMaterial _mat;		// 星球光照着色器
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

		_PlanetRotation = PlanetRotation/100;

		RailDraw();         // 绘制轨道
		GenerateMeridian(); // 经线和外圆绘制
		LightAndShadow();   // 星球光影(基础设置)
		SetRevolutionAngle(0); // 初始绘制，用于取值计算
		EmitSignal(SignalName.OnStartAddTree);
	}
	
    public override void _Process(double delta)
    {
		SetRevolutionAngle(delta); //行星公转
		SetRotationAngle(delta);   //行星自转
		SetLightAndShadow();       //光影变化
		if(FastForwardIng){GoNextCycleProcess();} // 快进
		if(Mathf.Abs(_RotationAngle) >= ((_CycleNumber % TreesQuantity) +1 ) * _CycleAngle ){CycleSettleUp();} // 周期结算
    }
	private void CycleSettleUp() // 周期结算，以及信号发出
    {
		_CycleNumber++;
        EmitSignal(SignalName.OnMigrationTreeReachedCritical,_CycleNumber);
	}
	private void GoNextCycle()  // 周期快进初始化()  接受快进信号处 
	{
		if(FastForwardIng)return;
		FastForwardIng = true;
		a = Mathf.Abs(_RotationAngle); // 已转动绝对值
		b = ((_CycleNumber % TreesQuantity) +1 ) * _CycleAngle; // 下一节点的角度
		c = (b - a)/2; // 中点 (应该快进的中点)
	}
	private void GoNextCycleProcess() // 快进帧函数
	{
		if(Mathf.Abs(_RotationAngle) < a + c)
		{
			Engine.TimeScale = Mathf.Lerp(2, 4*SimulationAddMagnification, Mathf.Clamp( (Mathf.Abs(_RotationAngle)-a) / c, 0, 1));
        }
        else if(Mathf.Abs(_RotationAngle) >= a + c && Mathf.Abs(_RotationAngle) < b)
		{
			Engine.TimeScale = Mathf.Lerp(4*SimulationAddMagnification, 2, Mathf.Clamp( (Mathf.Abs(_RotationAngle)-a-c) / c, 0, 1));
		}
		if(Mathf.Abs(_RotationAngle) >= b)
		{
			FastForwardIng = false;
			EmitSignal(SignalName.OnSimulationAccelerationEnded); // 快进结束信号
			Engine.TimeScale = 1;
		}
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
		_RotationAngle += _PlanetRotation * (float)delta;
		_Planet.Rotation = _RotationAngle;

		if(_RotationAngle >= 2 * Mathf.Pi && !FastForwardIng){_RotationAngle -= 2 * Mathf.Pi;}//自转角度简化，为周期快进服务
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