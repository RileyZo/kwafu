using Godot;
using SunriseSunset;

namespace SunriseSunset
{
	public partial class PlanetTexture : Sprite2D
	{

        private ShaderMaterial _shaderMaterial;

        public override void _Ready()
        {
            _shaderMaterial = (ShaderMaterial)Material;
        }

        public void UpdateShaderAndLight(Vector2 sunPosition, Vector2 planetPosition, float planetRotation)
        {
            _shaderMaterial.SetShaderParameter("light_world_pos", sunPosition);
            _shaderMaterial.SetShaderParameter("satellite_world_pos", planetPosition);
            _shaderMaterial.SetShaderParameter("planet_rotation", planetRotation);
        }
    }
}
