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
		public void Generates(int BuildNumb,BuildAndRoadManager ParentNode)
		{
			_BuildNumb = BuildNumb;
			if(_BuildNumb<1)return;
			if(_BuildNumb<=20){KeepRemainder = _BuildNumb/5;}else{KeepRemainder = _BuildNumb/15;}
			// 计算行列
			while (_BuildNumb-KeepRemainder > _Row)
			{	
				if(_Row < _Column){_Row++;}else{_Column++;}
				Remainder = _BuildNumb%(_Row*_Column);
			}

			
			for(int i = 0; i < _Row; i++)
			{
				for(int j = 0; j < _Column; j++)
				{
					ParentNode.AddBuildToBuildPool(i,j);
				}
			}

			int[,] BuildArr = new int[_Row+2,_Column+2];
			for(int k = 0; k < Remainder; k++)
			{
				float Range = GD.Randf(); //GD.RandRange(f,f);
				int x,y;
				switch (Range)
				{
					case <0.3f: //左
						y=0;
						if ((_Row) % 2 == 1)
						{
							float _LRange = GD.Randf();
							float Probability = 0.4f;
							switch (Range)
							{
								case <Probability: //左

									break;
								case <0.6f: //右

									break;
								case <0.8f: //上

									break;
								case <=1f: //下

									break;
							}
							int y=_Row/2;
						}
						else{}
						break;
					case <0.6f: //右
						
						break;
					case <0.8f: //上
						
						break;
					case <=1f: //下
						
						break;
				}

			}




		}
	}
}
