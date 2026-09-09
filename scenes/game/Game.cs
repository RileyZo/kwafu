using Godot;
using SunriseSunset;

namespace SunriseSunset
{
    public partial class Game : Node, IServicesContainer
    {
        [Export] public Godot.Collections.Array<Node> Services { get; set; }
        public override void _Ready()
        {
            AudioService.Instance.PlayMusic(AudioID.gameBGM1, true);
        }
    }
}
