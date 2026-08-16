using System.Collections.Generic;
using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class GenerateBuild
	{
		private int _BuildNumb = 0;
		private int _Row = 1;    // 行
		private int _Column = 1; // 列(先增)
		private int Remainder = 0; // 余数
		private int KeepRemainder = 0; // 保留余数，最少拥有的游离节点
		private readonly List<Vector2I> PositionToBuild = []; // 只储存游离节点（大量节省计算开支）
		private Dictionary<Build, int> BuildConnect = [];
		public void GeneratesBd(int BuildNumb,BuildAndRoadManager ParentNode)
		{
			_BuildNumb = BuildNumb;
			if(_BuildNumb<4)return;
			if(_BuildNumb<=20){KeepRemainder = _BuildNumb/5;}else{KeepRemainder = _BuildNumb/15;}
			Remainder = _BuildNumb; // 全游离
			while (Remainder-KeepRemainder >= _Row) // 计算最大行列
			{	
				if(_Row < _Column){_Row++;}else{_Column++;}
				Remainder = _BuildNumb-(_Row*_Column);
			}
			for(int i = 0; i < _Row; i++)
			{
				for(int j = 0; j < _Column; j++)
				{
					Build _Build = ParentNode.AddBuildToBuildPool(j,i);
					BuildConnect.Add(_Build, 1);
				}
			}
			int[,] BuildArr = new int[_Column+2,_Row+2];
			for(int k = 0; k < Remainder; k++)
			{
				float Range = GD.Randf();
				int x=0,y=0; // 建造节点坐标（不可直接传）
				int Offset = 0; // 偏移
				float _LRange = GD.Randf(); // 选位随机数
				int _TheLength = 0; // 记录长或宽
				int _XorY = 0; // 记录x或y
				switch (Range)
				{
					case <0.6f: //左and右
						x=0;
						if(Range>0.3f){x = _Column+1;}
						_TheLength=_Row;
						break;

					case <=1f: //上and下
						y=0;
						if(Range>0.8f){y = _Row+1;}
						_TheLength=_Column;
						break;
				}
				if (_TheLength % 2 == 1)
				{
					int Location = _TheLength/2 +1;
					float Probability = 0.4f;
					while (_LRange>Probability)
					{
						Offset++;
						_LRange-=Probability;
						if(Offset==1){Probability = (1 - Probability)/2;}
						else if(Location>Offset){Probability = Probability/2;}
					}
					_LRange = GD.Randf();
					if(_LRange>0.5f){Offset = -Offset;}
					_XorY = Location+Offset;
				}
				else{
					int Location = _TheLength/2;
					float Probability = 0.5f;
					while (_LRange>Probability)
					{
						Offset++;
						_LRange-=Probability;
						if(Offset==1){Probability = (1 - Probability)/2;}
						else if(Location>Offset){Probability = Probability/2;}
					}
					_LRange = GD.Randf();
					Location = Location-Offset;
					if(_LRange>0.5f){Location = _TheLength+1-Location;}
					_XorY = Location;
				}
				switch (Range)
				{
					case <0.6f: //左and右
						y=_XorY;
						break;

					case <=1f: //上and下
						x=_XorY;
						break;
				}
				int Offset_x = 0;
				int Offset_y = 0;
				if (BuildArr[x, y] > 0)
				{
					switch (Range)
					{
						case <0.3f: //左
							Offset_x-=BuildArr[x, y];
							break;
						case <0.6f: //右
							Offset_x+=BuildArr[x, y];
							break;
						case <0.8f: //上
							Offset_y-=BuildArr[x, y];
							break;
						case <=1f: //下
							Offset_y+=BuildArr[x, y];
							break;
					}
				}
				
				BuildArr[x,y]+=1;
				ParentNode.AddBuildToBuildPool(x-1+Offset_x,y-1+Offset_y);
				PositionToBuild.Add(new Vector2I(x-1+Offset_x,y-1+Offset_y));
			}
		}
		public void GeneratesRd(BuildAndRoadManager ParentNode)
		{
			int[,] BuildArr = new int[_Column,_Row-1]; //暂存状态，0=无右斜线，1=右斜线
			float Range;
			// 右和下线绘制
			for(int i = 0; i < _Row -1; i++) // 实际坐标
			{
				for(int j = 0; j < _Column -1; j++)
				{
					Build _Build = ParentNode.GivePositionToBuild(j,i);
					Range = GD.Randf();
					if(Range < 0.6){
						Build RBuild = ParentNode.GivePositionToBuild(j+1,i);
						ParentNode.AddRoadToRoadPool(_Build,RBuild);
					}
					Range = GD.Randf();
					if(Range < 0.6){
						Build DBuild = ParentNode.GivePositionToBuild(j,i+1);
						ParentNode.AddRoadToRoadPool(_Build,DBuild);
					}
					if (j == 0)
					{
						Range = GD.Randf();
						if(Range < 0.35){
							Build RDBuild = ParentNode.GivePositionToBuild(j+1,i+1);
							ParentNode.AddRoadToRoadPool(_Build,RDBuild);
							BuildArr[j,i]=1;
						}
					}
					else
					{
						Range = GD.Randf();
						if(Range < 0.5 && BuildArr[j-1,i]==0){
							Build LDBuild = ParentNode.GivePositionToBuild(j-1,i+1);
							ParentNode.AddRoadToRoadPool(_Build,LDBuild);
						}
						Range = GD.Randf();
						if(Range < 0.35){
							Build RDBuild = ParentNode.GivePositionToBuild(j+1,i+1);
							ParentNode.AddRoadToRoadPool(_Build,RDBuild);
							BuildArr[j,i]=1;
						}
					}
				}// && BuildArr[j-1,i]!=1
			}
			for(int i = 0; i < _Row -1; i++) // 最右层
			{
				int j = _Column -1;
				Build _Build = ParentNode.GivePositionToBuild(j,i);
				Range = GD.Randf();
				if(Range>0.5){
					Build DBuild = ParentNode.GivePositionToBuild(j,i+1);
					ParentNode.AddRoadToRoadPool(_Build,DBuild);
				}
			}
			for(int j = 0; j < _Column -1; j++) // 最下层
			{
				int i = _Row -1;
				Build _Build = ParentNode.GivePositionToBuild(j,i);
				Range = GD.Randf();
				if(Range>0.5){
					Build RBuild = ParentNode.GivePositionToBuild(j+1,i);
					ParentNode.AddRoadToRoadPool(_Build,RBuild);
				}
			}
			// 游离 
			foreach (Vector2I pos in PositionToBuild)
			{
				Build _Build = ParentNode.GivePositionToBuild(pos.X,pos.Y);
				Build Build;
				if (pos.X < 0) // 左
				{
					if(pos.Y < 0)
					{
						if(pos.Y == -1)
						{
							if(pos.X == -1){Build = ParentNode.GivePositionToBuild(pos.X+1,pos.Y+1);}
							else{Build = ParentNode.GivePositionToBuild(pos.X+1,pos.Y);}
						}
						else
						{
							Build = ParentNode.GivePositionToBuild(pos.X,pos.Y+1);
						}
					}
					else if(pos.Y > _Row - 1 )
					{
						if(pos.Y == _Row)
						{
							if(pos.X == -1){Build = ParentNode.GivePositionToBuild(pos.X+1,pos.Y-1);}
							else{Build = ParentNode.GivePositionToBuild(pos.X+1,pos.Y);}
						}
						else
						{
							Build = ParentNode.GivePositionToBuild(pos.X,pos.Y-1);
						}
					}
					else{Build = ParentNode.GivePositionToBuild(pos.X+1,pos.Y);}
                    ParentNode.AddRoadToRoadPool(_Build, Build);
					continue;
				}
				if (pos.X > _Column-1) // 右
				{
					if(pos.Y < 0)
					{
						if(pos.Y == -1)
						{
							if(pos.X == _Column){Build = ParentNode.GivePositionToBuild(pos.X-1,pos.Y+1);}
							else{Build = ParentNode.GivePositionToBuild(pos.X-1,pos.Y);}
						}
						else
						{
							Build = ParentNode.GivePositionToBuild(pos.X,pos.Y+1);
						}
					}
					else if(pos.Y > _Row - 1 )
					{
						if(pos.Y == _Row)
						{
							if(pos.X == _Column){Build = ParentNode.GivePositionToBuild(pos.X-1,pos.Y-1);}
							else{Build = ParentNode.GivePositionToBuild(pos.X-1,pos.Y);}
						}
						else
						{
							Build = ParentNode.GivePositionToBuild(pos.X,pos.Y-1);
						}
					}
					else{Build = ParentNode.GivePositionToBuild(pos.X-1,pos.Y);}
					ParentNode.AddRoadToRoadPool(_Build,Build);
					continue;
				}
				if (pos.Y < 0) // 上
				{
					Build = ParentNode.GivePositionToBuild(pos.X,pos.Y+1);
					ParentNode.AddRoadToRoadPool(_Build,Build);
					continue;
				}
				if (pos.Y > _Row-1) // 下
				{
					Build = ParentNode.GivePositionToBuild(pos.X,pos.Y-1);
					ParentNode.AddRoadToRoadPool(_Build,Build);
					continue;
				}
			}
		}
		public void PollingConnectAsync(BuildAndRoadManager ParentNode)
		{
			bool Pass = false;
			bool AddARoad = false;
			Build _Build = ParentNode.GivePositionToBuild(0,0);
			BuildConnect[_Build] = 0;
			while (!Pass)
			{
				foreach (var kv in BuildConnect)
				{
					BuildConnect[kv.Key] = 1;
				}
				BuildConnect[_Build] = 0;
				CheckConnect(_Build);
				Pass = true;
				AddARoad = false;
				foreach (var kv in BuildConnect) // 取自BuildConnect一定在方阵范围内
				{
					int _Key = kv.Value;
					if (_Key != 0) // 不连结
					{
						Pass = false;
						Build Build = kv.Key;
						for(int i = Build.Coordinates.X-1; i <= Build.Coordinates.X+1; i+=2) // 左右取线
						{
							int j=Build.Coordinates.Y;
							if (ParentNode.IsPositionToBuild(i,j)) // 当点存在
							{
								Build build = ParentNode.GivePositionToBuild(i,j);
								if(PhalanxRestrictions(build) && BuildConnect[build] == 0) //判断该点是否在方阵内且为已连结点
								{
									ParentNode.AddRoadToRoadPool(build,Build); // 与之连结
									AddARoad = true;
								}
							}
							if(AddARoad)break;
						}
						for(int j = Build.Coordinates.Y-1; j <= Build.Coordinates.Y+1; j+=2) // 上下取线
						{
							int i=Build.Coordinates.X;
							if (ParentNode.IsPositionToBuild(i,j)) // 当点存在
							{
								Build build = ParentNode.GivePositionToBuild(i,j);
								if(PhalanxRestrictions(build) && BuildConnect[build] == 0) //判断该点是否在方阵内且为已连结点
								{
									ParentNode.AddRoadToRoadPool(build,Build); // 与之连结
									AddARoad = true;
								}
							}
							if(AddARoad)break;
						}
					}
    				if(AddARoad)break;
		    	}
			}
			
		}
		private void CheckConnect(Build _Build)
		{
			int k = _Build.NeighborBuild.Count;
			foreach (Build build in _Build.NeighborBuild)
			{
				if(PhalanxRestrictions(build))
				{
					if(BuildConnect[build] == 0)continue;
					BuildConnect[build] = 0;
					CheckConnect(build);
				}
			}
		}
		private bool PhalanxRestrictions(Build Build)
		{
			if(Build.Coordinates.X>=0 && Build.Coordinates.X<=_Column-1 && Build.Coordinates.Y>=0 && Build.Coordinates.Y<=_Row-1)return true;
			return false;
		}
		public void SetBearWeight(BuildAndRoadManager ParentNode)
		{
			int Range;
			float HalfColumn;
			float Disturbance;
			if(_Column%2==1){
				HalfColumn=_Column/2+1;
				for(int i = 0; i < _Row; i++)
				{
					for(int j = 0; j < _Column; j++)
					{
						Build _Build = ParentNode.GivePositionToBuild(i,j);
						Disturbance = (15*i/_Row)+(15*(HalfColumn-Mathf.Abs(j-HalfColumn))/HalfColumn);
						Range = (int)GD.RandRange(0+Disturbance,70+Disturbance+1); // 0~70，30~100
						_Build.GetBearWeight(Range);
					}
				}
			}
			else
			{
				for(int i = 0; i < _Row; i++)
				{
					for(int j = 0; j < _Column; j++)
					{
						Build _Build = ParentNode.GivePositionToBuild(i,j);
						if(j<_Column/2){HalfColumn=_Column/2-1;}else{HalfColumn=_Column/2;}
						Disturbance = (15*i/_Row)+(15*(HalfColumn-Mathf.Abs(j-HalfColumn))/HalfColumn);
						Range = (int)GD.RandRange(0+Disturbance,70+Disturbance+1); // 0~70，30~100
						_Build.GetBearWeight(Range);
					}
				}
			}
			foreach (Vector2I pos in PositionToBuild)
			{
				Build _Build = ParentNode.GivePositionToBuild(pos.X,pos.Y);
				Range = (int)GD.RandRange(0f,60f);
				_Build.GetBearWeight(Range);
			}
		}
	

	}
}
