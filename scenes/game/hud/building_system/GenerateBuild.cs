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
					ParentNode.AddBuildToBuildPool(j,i);
				}
			}
			int[,] BuildArr = new int[_Column+2,_Row+2];
			for(int k = 0; k < Remainder; k++)
			{
				float Range = GD.Randf(); //GD.RandRange(f,f);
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
			// 右和下线绘制
			for(int i = 0; i < _Row -1; i++) // 实际坐标
			{
				for(int j = 0; j < _Column -1; j++)
				{
					Build _Build = ParentNode.GivePositionToBuild(j,i);
					float Range = GD.Randf();
					if(Range>0.5){
						Build RBuild = ParentNode.GivePositionToBuild(j+1,i);
						ParentNode.AddRoadToRoadPool(_Build,RBuild);
					}
					Range = GD.Randf();
					if(Range>0.5){
						Build DBuild = ParentNode.GivePositionToBuild(j,i+1);
						ParentNode.AddRoadToRoadPool(_Build,DBuild);
					}
					if (j == 0)
					{
						Range = GD.Randf();
						if(Range>0.65){
							Build RDBuild = ParentNode.GivePositionToBuild(j+1,i+1);
							ParentNode.AddRoadToRoadPool(_Build,RDBuild);
							BuildArr[j,i]=1;
						}
					}
					else
					{
						Range = GD.Randf();
						if(Range>0.5 && BuildArr[j-1,i]==0){
							Build LDBuild = ParentNode.GivePositionToBuild(j-1,i+1);
							ParentNode.AddRoadToRoadPool(_Build,LDBuild);
						}
						Range = GD.Randf();
						if(Range>0.65){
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
				float Range = GD.Randf();
				if(Range>0.5){
					Build DBuild = ParentNode.GivePositionToBuild(j,i+1);
					ParentNode.AddRoadToRoadPool(_Build,DBuild);
				}
			}
			for(int j = 0; j < _Column -1; j++) // 最下层
			{
				int i = _Row -1;
				Build _Build = ParentNode.GivePositionToBuild(j,i);
				float Range = GD.Randf();
				if(Range>0.5){
					Build RBuild = ParentNode.GivePositionToBuild(j+1,i);
					ParentNode.AddRoadToRoadPool(_Build,RBuild);
				}
			}
			foreach (Vector2I pos in PositionToBuild)
			{
				if (pos.X < 0) // 左
				{
					//if(pos.Y < 0)
				}
				if (pos.X > _Column-1) // 右
				{
					
				}
				if (pos.Y < 0) // 上
				{
					
				}
				if (pos.Y > _Row-1) // 下
				{
					
				}
			}

			
		}
	}
}
