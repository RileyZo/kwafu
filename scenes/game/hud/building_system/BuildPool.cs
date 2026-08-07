using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildPool : Control
	{
		[Export] public Godot.Collections.Array<Build> ChildBuild=[];
		private int _BuildNodeNumb;
		private PackedScene _BuildScene = GD.Load<PackedScene>("res://scenes/game/hud/building_system/Build.tscn");

		public void SetBuildNode(Vector2 _Vector,float _Weight)
		{
			_BuildNodeNumb++;
			Build NewBuild = _BuildScene.Instantiate<Build>();
			AddChild(NewBuild);
			NewBuild.Position = _Vector;
			NewBuild.Weight = _Weight;

			ChildBuild.Add(NewBuild);
		}
		public override void _Draw()
		{
			foreach (Tech child in GetChildren())
		    {
		        if (child.Focus){
					if (child.Complete){
						DrawCircle(child.Position, child.IconRadius*1.41f , new Color(1,1,1,1), false, 1.5f, true); // 圆心 半径 颜色 填充 线条宽度 抗锯齿
						DrawCircle(child.Position, child.IconRadius*1.71f , new Color(0.314f, 0.655f, 1.0f,1), false, 3f, true);
					}else{
						DrawCircle(child.Position, child.IconRadius*1.41f , new Color(1,1,1,0.4f), false, 1.5f, true);
						DrawCircle(child.Position, child.IconRadius*1.71f , new Color(0.314f, 0.655f, 1.0f,1), false, 3f, true);
					}

				}else{
					if (child.Complete){
						DrawCircle(child.Position, child.IconRadius*1.41f , new Color(1,1,1,1), false, 1.5f, true);
					}else{
						DrawCircle(child.Position, child.IconRadius*1.41f , new Color(1,1,1,0.4f), false, 1.5f, true);
					}
				}
		    }
		}
	}
}
