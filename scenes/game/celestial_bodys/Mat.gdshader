shader_type canvas_item;

void vertex() {
	// Called for every vertex the material is visible on.
}
uniform vec2 light_world_pos;
uniform vec2 satellite_world_pos;

uniform vec3 light_color : source_color = vec3(1.0, 1.0, 0.9); // 亮面颜色
uniform vec3 dark_color : source_color = vec3(0.2, 0.2, 0.4);  // 暗面颜色
uniform float ambient_strength = 0.5;  //背光最低亮度
uniform float shadow_smoothness = 0.3;  // 明暗过渡平滑度，值小则锐
uniform float light_intensity = 1.0;  //整体亮度
uniform float planet_rotation = 0; //自转修复

void fragment()
{
    vec4 tex_color = texture(TEXTURE, UV);
    vec2 light_dir = normalize(light_world_pos - satellite_world_pos);// 光源方向
    vec2 normal_2d = normalize(UV * 2.0 - 1.0);// 球体法线
	float cos_rot = cos(-planet_rotation);
    float sin_rot = sin(-planet_rotation);
	vec2 world_normal = vec2(normal_2d.x * cos_rot + normal_2d.y * sin_rot,
        -normal_2d.x * sin_rot + normal_2d.y * cos_rot);
    world_normal = normalize(world_normal);
    float diff = dot(world_normal, light_dir);// 光照强度（-1 到 1）
    float shadow_mask = smoothstep(-shadow_smoothness, shadow_smoothness, diff);// 使用 smoothstep 控制过渡
    shadow_mask = shadow_mask * (1.0 - ambient_strength) + ambient_strength;
    vec3 mixed_color = mix(dark_color, light_color, shadow_mask);// 混合亮面和暗面颜色
    vec3 final_color = tex_color.rgb * mixed_color * light_intensity;
    COLOR = vec4(final_color, tex_color.a);// 应用纹理
}
// 在 C# 中调整这些参数
/*_mat.SetShaderParameter("light_color", new Color(1.0f, 0.9f, 0.8f));   // 暖色阳光
_mat.SetShaderParameter("dark_color", new Color(0.1f, 0.1f, 0.3f));     // 冷色暗面
_mat.SetShaderParameter("ambient_strength", 0.2f);                      // 暗面更亮
_mat.SetShaderParameter("shadow_smoothness", 0.3f);                     // 更锐利的明暗交界
_mat.SetShaderParameter("light_intensity", 1.2f);                       // 整体更亮
*/
//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
