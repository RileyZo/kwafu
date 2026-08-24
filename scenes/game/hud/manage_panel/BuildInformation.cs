using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class BuildInformation : VBoxContainer
	{
		[Export] public TextureRect BuildIcon;
		[Export] public Label BuildName;
		[Export] public RichTextLabel BuildBasics;
		[Export] public RichTextLabel BuildUpgrade;
		[Export] public RichTextLabel BuildNodeInformation;
		[Export] public Button BuildButtonUpgrade;
		[Export] public Button BuildButtonDemolish;
		private bool AllowUpgrade = false; // 满足所有条件才允许升级
		private Build _Build;

		public void WriteNodeInformation(Build build)
		{
			_Build = build;
			BuildBasics.Text = BasicsTextSynthesize(_Build);
		}
		public string BasicsTextSynthesize(Build build)
		{
			string Basicstext = "";
			Basicstext += "基础信息：\n";
			Basicstext += "	等级："+ build.building.TypeId +"\n";
			return Basicstext;
		}
	}
}
