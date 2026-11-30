// D3D11 windows build only. Bilinear sampling decodes sRGB before interpolation.
#if defined(SHADER_API_D3D11)
TEXTURE2D(_ACCRegionMap);
TEXTURE2D(_ACCRegionGuide);
TEXTURE2D(_ACCRegionPatterns);
float4 _ACCRegionInfo, _ACCRegionTail;

uint ACCBlockAt(uint2 pixel, uint size, uint level)
{
    if (size < 4) return (uint)(size == 2 ? _ACCRegionTail.x : _ACCRegionTail.y);
    uint3 rgb = (uint3)round(_ACCRegionMap.Load(int3(pixel >> 2, level)).rgb * 255);
    return rgb.x | (rgb.y << 8) | (rgb.z << 16);
}
float4 ACCTexel(uint2 p, uint size, uint level, uint baseLevel)
{
    uint a = ACCBlockAt(p, size, level);
    if (a == 0) return _MainTex.Load(int3(p, baseLevel));
    uint columns = (uint)_ACCRegionInfo.z;
    --a;
    uint2 pos = uint2(a % columns, a / columns) * 4 + (p & 3);
    return _ACCRegionPatterns.Load(int3(pos, 0));
}
float4 ACCRegionLevel(float2 uv, uint level, uint skipped)
{
    uint baseLevel = level-skipped;
    uint size = max(1u,(uint)_ACCRegionInfo.x >> level);
    float2 p = frac(uv) * size - 0.5;
    int2 lo = (int2)floor(p);
    uint2 a = (uint2)lo & (size-1), b = (uint2)(lo+1) & (size-1);
    float2 weight = frac(p);
    // Samples contained in a single compression block use the hardware bilinear sampler.
    if (size >= 4 && all(b >= a) && all((a >> 2) == (b >> 2)))
    {
        uint route = ACCBlockAt(a,size,level);
        if (!route) return _MainTex.SampleLevel(sampler_MainTex,uv,baseLevel);
        uint columns = (uint)_ACCRegionInfo.z;
        --route;
        uint2 tile = uint2(route % columns, route / columns) * 4;
        return _ACCRegionPatterns.SampleLevel(sampler_MainTex,(tile+(a & 3)+weight+0.5)*float2(0.25 / columns, _ACCRegionInfo.w),0);
    }
    return lerp(lerp(ACCTexel(a,size,level,baseLevel), ACCTexel(uint2(b.x,a.y),size,level,baseLevel), weight.x),
                lerp(ACCTexel(uint2(a.x,b.y),size,level,baseLevel), ACCTexel(b,size,level,baseLevel), weight.x), weight.y);
}
float4 ACCRegionSample(float2 uv)
{
    uint width, height;
    _MainTex.GetDimensions(width, height);
    uint skipped = (uint)round(log2(_ACCRegionInfo.x / width));
    float2 dx = ddx(uv)*width, dy = ddy(uv)*width;
    float approximate = 0.5*log2(max(1.0,max(dot(dx,dx),dot(dy,dy))));
    float anchor = clamp(floor(approximate)-1,0,max(0,_ACCRegionInfo.y-skipped-4));
    float scale = exp2(-anchor)/16;
    float lod = min(_ACCRegionInfo.y,skipped+anchor+_ACCRegionGuide.SampleGrad(sampler_MainTex,0.5,dx*scale,dy*scale).r);
    uint lower = (uint)floor(lod);
    float4 result = ACCRegionLevel(uv,lower,skipped);
    float blend=frac(lod);
    if (blend>0.0001) result=lerp(result,ACCRegionLevel(uv,lower+1,skipped),blend);
    return result;
}
#define ACC_REGION_MAIN fd.col = ACCRegionSample(fd.uvMain);
#else
#define ACC_REGION_MAIN LIL_GET_MAIN_TEX
#endif
