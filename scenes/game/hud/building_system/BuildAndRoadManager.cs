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
		private int _Order = 1; // 无序程度（严禁小于0）
		private int Separation = 3; // 开散程度（严禁小于0）
		private Build RootBuild;
		private int a=1;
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
			BuildBranch(Numb-1,Vec,RootBuild,1,0f);

			GetChildBuild();
			QueueRedraw();
		}
		public void BuildBranch(int Numb,Vector2 Vec,Build Parent,int Generation,float GenerationOffset) //Numb不包括自己，代表子节点数。GenerationOffset左负右正，继承代偏移。
		{
			if(Numb<1)return;
			Build _TheBuildNode;
			int BranchNumb = 0; //分支数
			int _Numb = Numb; // 总子节点
			int _RemainingNumb = Numb; // 可分配
			Vector2 _Vec = Vector2.Zero;
			float _Angle = 0;    // 下一节点的角度
			float _Distance = 0; // 下一节点的距离
			float _Interval = Interval;
            float _roll = (float)GD.RandRange(0f, 1f);
			// 规划分支个数
			if     (Generation == 1) {if (_roll < 0.2f){BranchNumb=2;} else                    {BranchNumb=3;} }                   // 初代
			else if(Generation == 2) {if (_roll < 0.7f){BranchNumb=1;} else if (_roll < 0.9f)  {BranchNumb=2;}else{BranchNumb=3;}} // 中代开始
			else if(Generation <= 4) {if (_roll < 0.8f){BranchNumb=1;} else if (_roll < 0.92f) {BranchNumb=2;}else{BranchNumb=3;}} // 中代结束，末枝开始
			else if(Generation <= 6) {if (_roll < 0.5f){BranchNumb=1;} else if (_roll < 0.9f)  {BranchNumb=2;}else{BranchNumb=3;}} // 末枝收尾
			else if(Generation <= 8) {if (_roll < 0.3f){BranchNumb=1;} else if (_roll < 0.7f)  {BranchNumb=2;}else{BranchNumb=3;}} // 限长
			else                     {if (_roll < 0.5f){BranchNumb=2;} else                    {BranchNumb=3;}} // 限长
			if (BranchNumb>_RemainingNumb){BranchNumb=_RemainingNumb;} // 防止分支超出可用节点
			_RemainingNumb -= BranchNumb; // 计算可分配
			_Interval /= BranchNumb;
			int[] ChildNumb = new int[BranchNumb];
			if (_RemainingNumb > 0)
			{
				int _TheRangeNumb; // 暂存随机数
				int _TheTotal=0;   // 暂存已有和
				switch (BranchNumb)
				{
					case 1:
						ChildNumb[0] = _RemainingNumb;
						break;
					case 2:
						if (_RemainingNumb <= 4)
						{
							ChildNumb[0] = GD.RandRange(0,_RemainingNumb);
							ChildNumb[1] = _RemainingNumb - ChildNumb[0];
						}
						else
						{
							ChildNumb[0] = GD.RandRange(_RemainingNumb/2 - _RemainingNumb/4,_RemainingNumb/2 + _RemainingNumb/4);
							ChildNumb[1] = _RemainingNumb - ChildNumb[0];
						}
						break;
					case 3:
						while (true)
						{
							_TheRangeNumb = GD.RandRange(0,BranchNumb-1);
							if(ChildNumb[_TheRangeNumb] > _RemainingNumb/BranchNumb + _RemainingNumb/4 + 1 + _Order){_TheRangeNumb = (_TheRangeNumb+1)%2;}
							if(ChildNumb[_TheRangeNumb] > _RemainingNumb/BranchNumb + _RemainingNumb/4 + 1 + _Order){_TheRangeNumb = (_TheRangeNumb+1)%2;}
							ChildNumb[_TheRangeNumb] += 1;
							_TheTotal++;
							if(_TheTotal >= _RemainingNumb)break;
						}
						break;
				}
			}

			for (int i=1;i<=BranchNumb;i++)
			{
				switch (BranchNumb)
				{
					case 1:
						_Angle = (float)GD.RandRange(
							(-float.Pi/12) -float.Pi/2  +GenerationOffset*float.Pi/12*Separation,
							(float.Pi/12) -float.Pi/2  +GenerationOffset*float.Pi/12*Separation); // 分配偏移角度 （区间，定向，扩距）
						break;
					case 2:
						_Angle = (float)GD.RandRange(
							(-float.Pi/12 * 3/2 +(i-1)*float.Pi/6)*(3/Generation+1) -float.Pi/2 +GenerationOffset*float.Pi/12*Separation,
							(-float.Pi/12 * 1/2 +(i-1)*float.Pi/6)*(3/Generation+1) -float.Pi/2 +GenerationOffset*float.Pi/12*Separation); // 分配偏移角度 （区间，定向，扩距）
						break;
					case 3:
						_Angle = (float)GD.RandRange(
							(-float.Pi/18 * 5/2 +(i-1)*float.Pi/9)*(3/Generation+1) -float.Pi/2  +GenerationOffset*float.Pi/12*Separation,
							(-float.Pi/18 * 3/2 +(i-1)*float.Pi/9)*(3/Generation+1) -float.Pi/2  +GenerationOffset*float.Pi/12*Separation); // 分配偏移角度 （区间，定向，扩距）
						break;
				}
				//_Angle = (float)GD.RandRange(
				//	str + _Interval*(i-1) - float.Pi/2 +float.Pi/8 +GenerationOffset*float.Pi/12*Separation,
				//	str + _Interval*i - float.Pi/2 -float.Pi/8 +GenerationOffset*float.Pi/12*Separation); // 分配偏移角度 （区间，定向，扩距）
				_Distance = GD.RandRange(200, 230); // 距离
				_Vec = new Vector2(Mathf.Cos(_Angle), Mathf.Sin(_Angle)) * _Distance; // 计算子位置
				_TheBuildNode = AddBuildToBuildPool(_Vec+Vec);
				Parent.NeighborBuild.Add(_TheBuildNode);
				_TheBuildNode.NeighborBuild.Add(Parent);
				float _TheBuildNodeOffset = GenerationOffset;
				if(BranchNumb==2){if(i==1)_TheBuildNodeOffset-=0.5f;else _TheBuildNodeOffset+=0.5f;}
				if(BranchNumb==3){if(i==1)_TheBuildNodeOffset-=1f;if(i==3)_TheBuildNodeOffset+=1f;}
				BuildBranch(ChildNumb[i-1],_Vec+Vec,_TheBuildNode,Generation+1,_TheBuildNodeOffset);
			}
		}
		public Build AddBuildToBuildPool(Vector2 Vec)
		{
			GD.Print(a++);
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
				foreach (Build neighbor in build.NeighborBuild)
				{
					Vector2 _Start = build.Position;
					Vector2 _End = neighbor.Position;
					Vector2 _Radius = (_End - _Start).Normalized() * build.IconRadius*1.41f;
					DrawLine(_Start + _Radius,_End - _Radius,new Color(1,1,1,0.5f), 2f, true);
				}
		    }
		}
	}
}
