using System;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildAndRoadManager : Control
	{
		
		[Export]public BuildPool BuildPool;
		private int BuildNumb = -1; // 要生成的建造节点总数
		private Vector2 _InitialBuildNodePosition = Vector2.Zero;
		public Godot.Collections.Array<Build> ChildBuild=[];
		private float str = -float.Pi * 3 / 8;
		private float end = float.Pi * 3 / 8;
		private float Interval;
		private int _Order = 0; // 无序程度（严禁小于0）
		private Build RootBuild;
		public override void _Ready()
		{
			BuildPool = GetNode<BuildPool>("BuildPool");
			Interval = end-str;
		}
		public void CreateBuild(int Numb,Vector2 Vec)
		{
			BuildNumb = Numb;
			_InitialBuildNodePosition = Vec;
			RootBuild = AddBuildToBuildPool(Vec);
			BuildBranch(Numb,Vec,RootBuild);

			GetChildBuild();
		}
		public void BuildBranch(int Numb,Vector2 Vec,Build Parent) //Numb包括自己，即使用时要减1。
		{
			if(Numb<2)return;
			Build _TheBuildNode;
			int BranchNumb = 0; //分支数
			int _Numb = Numb - 1;
			int _RemainingNumb = Numb - 1;
			Vector2 _Vec = Vector2.Zero;
			float _Angle = 0;    // 下一节点的角度
			float _Distance = 0; // 下一节点的距离
			float _Interval = Interval;
            float _roll = (float)GD.RandRange(0f, 1f);
			if (_roll < 0.5f){BranchNumb=1;}else if (_roll < 0.8f){BranchNumb=2;}else{BranchNumb=3;} // 规划分支个数
			if (BranchNumb>_RemainingNumb){BranchNumb=_RemainingNumb;} // 防止分支超出可用节点
			_Interval /= BranchNumb;
			int[] ChildNumb = new int[BranchNumb];
			int _TheRangeNumb; // 暂存随机数
			int _TheTotal=0;   // 暂存已有和
			int _NumberOfTimes = 0;
			while (true)
			{
				_TheRangeNumb = GD.RandRange(0,BranchNumb-1);
				if(ChildNumb[_TheRangeNumb] > _Numb/BranchNumb + _Numb/4 + _Order){if(_NumberOfTimes++>8000){ChildNumb[0]+=_Numb-_TheTotal;break;}continue;}
				ChildNumb[_TheRangeNumb] += 1;
				_TheTotal++;
				if(_TheTotal >= _Numb)break;
				
			}
			for (int i=1;i<=BranchNumb;i++)
			{
				_Angle = (float)GD.RandRange(str + _Interval*(i-1) - float.Pi/2, str + _Interval*i - float.Pi/2); // 分配偏移角度
				_Distance = GD.RandRange(200, 210); // 距离
				_Vec = new Vector2(Mathf.Cos(_Angle), Mathf.Sin(_Angle)) * _Distance; // 计算子位置
				_TheBuildNode = AddBuildToBuildPool(_Vec+Vec);
				Parent.NeighborBuild.Add(_TheBuildNode);
				_TheBuildNode.NeighborBuild.Add(Parent);
				BuildBranch(ChildNumb[i-1],_Vec+Vec,_TheBuildNode);
			}
		}
		public Build AddBuildToBuildPool(Vector2 Vec)
		{
			return BuildPool.AddBuildNode(Vec);
		}
		public void GetChildBuild()
		{
			ChildBuild = BuildPool.GiveChildBuild();
		}
		public override void _Draw()
		{
			foreach (Build build in ChildBuild)
			{
    			if (build == null) continue;
				DrawCircle(build.Position, build.IconRadius*1.41f , new Color(1,1,1,1), false, 1.5f, true);// 圆心 半径 颜色 填充 线条宽度 抗锯齿
		        //if (child.Focus){DrawCircle(child.Position, child.IconRadius*1.71f , new Color(0.314f, 0.655f, 1.0f,1), false, 3f, true);}
				
		    }
		}
	}
}
