using SunriseSunset;

namespace SunriseSunset
{
	public interface IGlobalService<T>
	{
		public static T Instance { get; private set; }
	}
}
