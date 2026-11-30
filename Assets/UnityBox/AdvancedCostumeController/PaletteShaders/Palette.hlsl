// Slot-local material selector. Animation property blocks are shared by all
// slots on a renderer, so the shell and trim need distinct color uniforms.
float _ACCDetailSlot;
float _ACCSourceLighting;
float4 _ACCSourceShadow;
float4 _ACCSourceShadow3;
float4 _ACCSourceTone;
// Native-source groups may replace colors otherwise baked by a build optimizer.
#define OVERRIDE_MAIN \
    LIL_GET_MAIN_TEX \
    if (_ACCSourceLighting > 0.5) { \
        if (any(_ACCSourceTone != float4(0,1,1,1))) fd.col.rgb = lilToneCorrection(fd.col.rgb, _ACCSourceTone); \
    } else { LIL_APPLY_MAIN_TONECORRECTION } \
    fd.col *= _Color;
// Legacy palettes keep their authored lighting until the new bank is enabled.
#define _ShadowColor lerp(_ShadowColor, _ACCSourceShadow, _ACCSourceLighting)
#define _Shadow3rdColor lerp(_Shadow3rdColor, _ACCSourceShadow3, _ACCSourceLighting)
float _ACCLayout;
float _ACCBaked;
float4 _ACCNativeSecond;
float4 _ACCNativeThird;
#undef _Color2nd
#define _Color2nd _ACCNativeSecond
#undef _Color3rd
#define _Color3rd _ACCNativeThird
float4 _ACCChannels;
float4 _ACCShellColor;
float4 _ACCDetailColor;
float4 _ACCShellOutlineColor;
float4 _ACCDetailOutlineColor;
float4 _ACCShellShadow2ndColor;
float4 _ACCDetailShadow2ndColor;
float4 _ACCShellBacklightColor;
float4 _ACCDetailBacklightColor;
float4 _ACCShellRimColor;
float4 _ACCDetailRimColor;
float4 _ACCShellRimShadeColor;
float4 _ACCDetailRimShadeColor;
float4 _ACCSecond;
float4 _ACCThird;
TEXTURE2D(_ACCMasks);
#undef _Color
#define _Color lerp(_ACCShellColor, _ACCDetailColor, _ACCDetailSlot)
#undef _OutlineColor
#define _OutlineColor lerp(_ACCShellOutlineColor, _ACCDetailOutlineColor, _ACCDetailSlot)
#undef _Shadow2ndColor
#define _Shadow2ndColor lerp(_ACCShellShadow2ndColor, _ACCDetailShadow2ndColor, _ACCDetailSlot)
#undef _BacklightColor
#define _BacklightColor lerp(_ACCShellBacklightColor, _ACCDetailBacklightColor, _ACCDetailSlot)
#undef _RimColor
#define _RimColor lerp(_ACCShellRimColor, _ACCDetailRimColor, _ACCDetailSlot)
#undef _RimShadeColor
#define _RimShadeColor lerp(_ACCShellRimShadeColor, _ACCDetailRimShadeColor, _ACCDetailSlot)

// Keep the author's order: dye the second layer, then the third. Their
// masks overlap at some seams. Alpha of the source albedo gates both layers.
void ACCApplyRegions(inout lilFragData fd)
{
    if (_ACCDetailSlot < 0.5) return;
    float4 masks = LIL_SAMPLE_2D(_ACCMasks, sampler_MainTex, fd.uvMain);
    if (_ACCBaked > 0.5)
    {
        fd.col.rgb *= lerp(1.0, _ACCSecond.rgb, dot(masks, _ACCChannels));
        return;
    }
    float2 weights = lerp(masks.rg, masks.ba, _ACCLayout);
    float4 albedo = LIL_SAMPLE_2D(_MainTex, sampler_MainTex, fd.uvMain);
    fd.col.rgb = lerp(fd.col.rgb, albedo.rgb * _ACCSecond.rgb,
                      weights.x * albedo.a * _ACCSecond.a);
    fd.col.rgb = lerp(fd.col.rgb, albedo.rgb * _ACCThird.rgb,
                      weights.y * albedo.a * _ACCThird.a);
}
#define BEFORE_MAIN2ND ACCApplyRegions(fd);
