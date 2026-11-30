#include "Palette.hlsl"
#include "RegionSampling.hlsl"
#undef OVERRIDE_MAIN
#define OVERRIDE_MAIN \
    ACC_REGION_MAIN \
    if (_ACCSourceLighting > 0.5) { \
        if (any(_ACCSourceTone != float4(0,1,1,1))) fd.col.rgb = lilToneCorrection(fd.col.rgb, _ACCSourceTone); \
    } else { LIL_APPLY_MAIN_TONECORRECTION } \
    fd.col *= _Color;
