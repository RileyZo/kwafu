using Godot;
using SunriseSunset;

namespace SunriseSunset
{
    public static class ServiceFinder
    {
        public static T FindService<T>(Node node) where T : Node
        {
            var currentNode = node;
            while (currentNode != null)
            {
                if (currentNode is IServicesContainer servicesContainer)
                {
                    var service = servicesContainer.GetService<T>();
                    if (service != null)
                    {
                        return service;
                    }
                }
                currentNode = currentNode.GetParent();
            }
            return null;
        }
    }
}
