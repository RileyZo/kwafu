using Godot;
using Godot.Collections;
using SunriseSunset;

namespace SunriseSunset
{
	public interface IServicesContainer
	{
        [Export] public Array<Node> Services { get; set; }

		public T GetService<T>() where T : Node
        {
            foreach (var service in Services)
            {
                if (service is T typedService)
                {
                    return typedService;
                }
            }
            return null;
        }
    }
}
