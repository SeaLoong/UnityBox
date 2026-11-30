using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UnityBox.AdvancedCostumeController
{
  // Each DXT5 block contains sixteen RGBA texels. A zero address keeps the base block.
  // All other addresses point to original compressed blocks, including their original alpha.
  internal sealed class AlbedoRegionAtlas
  {
    internal sealed class Route
    {
      internal Texture2D Map;
      internal Vector4 Tail;
    }

    readonly struct Block : IEquatable<Block>
    {
      readonly ulong alpha, color;
      internal Block(byte[] bytes, int offset)
      {
        alpha = BitConverter.ToUInt64(bytes, offset);
        color = BitConverter.ToUInt64(bytes, offset + 8);
      }
      public bool Equals(Block other) => alpha == other.alpha && color == other.color;
      public override bool Equals(object obj) => obj is Block other && Equals(other);
      public override int GetHashCode() => unchecked(alpha.GetHashCode() * 397 ^ color.GetHashCode());
    }

    internal Texture2D Base, Patterns, LodGuide;
    internal int Columns;
    internal readonly Dictionary<Texture2D,Route> Routes = new Dictionary<Texture2D,Route>();

    internal static bool Compatible(Texture2D t, int size) =>
      t && t.width == size && t.height == size && size >= 16 && Mathf.IsPowerOfTwo(size) &&
      t.format == TextureFormat.DXT5 && t.isReadable && t.isDataSRGB &&
      t.mipmapCount == 1 + Mathf.RoundToInt(Mathf.Log(size,2)) &&
      t.wrapModeU == TextureWrapMode.Repeat && t.wrapModeV == TextureWrapMode.Repeat &&
      t.anisoLevel <= 1 && t.filterMode == FilterMode.Bilinear && t.mipMapBias == 0;

    internal static Texture2D CreateLodGuide(string label)
    {
      var guide = new Texture2D(16,16,TextureFormat.RFloat,true,true){name=label+" mip filter",anisoLevel=0};
      guide.ignoreMipmapLimit=true;
      for (int mip=0;mip<guide.mipmapCount;mip++)
      {
        int size=16>>mip;
        guide.SetPixelData(Enumerable.Repeat((float)mip,size*size).ToArray(),mip);
      }
      guide.Apply(false,true);
      return guide;
    }

    internal static AlbedoRegionAtlas Build(Texture2D[] inputs, string label)
    {
      if (inputs.Length < 2 || !inputs[0] || !inputs.All(t=>Compatible(t,inputs[0].width))) return null;
      var basis = inputs[0];
      var baseBytes = basis.GetRawTextureData();
      var addresses = new Dictionary<Block,int>();
      var patterns = new List<byte>();
      var result = new AlbedoRegionAtlas{Base=basis};
      var maps = new Dictionary<Texture2D,List<Color32[]>>();
      long mapBytes = 0;
      foreach (var source in inputs.Skip(1))
      {
        var bytes = source.GetRawTextureData();
        if (bytes.Length != baseBytes.Length) return null;
        var route = new Route();
        var levels = new List<Color32[]>();
        int offset = 0;
        for (int mip=0; mip<source.mipmapCount; mip++)
        {
          int size = Mathf.Max(1,source.width >> mip);
          int blocks = Mathf.Max(1,size / 4);
          var map = new Color32[blocks*blocks];
          for (int i=0; i<map.Length; i++,offset+=16)
          {
            var key = new Block(bytes,offset);
            if (key.Equals(new Block(baseBytes,offset))) continue;
            if (!addresses.TryGetValue(key,out int address))
            {
              address = addresses.Count+1;
              if (address > 0xffffff) return null;
              addresses.Add(key,address);
              for (int j=0;j<16;j++) patterns.Add(bytes[offset+j]);
            }
            map[i] = new Color32((byte)address,(byte)(address>>8),(byte)(address>>16),0);
            if (size < 4) route.Tail[2-size] = address;
          }
          if (size >= 4) { levels.Add(map); mapBytes += map.Length*4; }
        }
        if (offset != bytes.Length) return null;
        result.Routes.Add(source,route);
        maps.Add(source,levels);
      }
      if (addresses.Count == 0) return null;
      int columns = Mathf.CeilToInt(Mathf.Sqrt(addresses.Count));
      int rows = (addresses.Count+columns-1)/columns;
      const int guideBytes = (16*16 + 8*8 + 4*4 + 2*2 + 1)*sizeof(float);
      if (4*Mathf.Max(columns,rows)>SystemInfo.maxTextureSize ||
          (long)columns*rows*16 + mapBytes + guideBytes >= (long)(inputs.Length-1)*baseBytes.Length) return null;
      // The platform sampler can interpolate mip levels even on nominally bilinear textures.
      // Constant mip values let the shader read the actual filtering decision.
      result.LodGuide = CreateLodGuide(label);
      result.Columns = columns;
      var payload = new byte[columns*rows*16];
      patterns.CopyTo(payload);
      result.Patterns = new Texture2D(columns*4,rows*4,TextureFormat.DXT5,false,false)
        {name=label+" patterns",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp,anisoLevel=0};
      result.Patterns.LoadRawTextureData(payload);
      result.Patterns.Apply(false,true);
      foreach (var pair in maps)
      {
        var map = new Texture2D(basis.width/4,basis.height/4,TextureFormat.RGBA32,true,true)
          {name=label+" mask "+pair.Key.name,filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp,anisoLevel=0};
        for (int i=0;i<pair.Value.Count;i++) map.SetPixels32(pair.Value[i],i);
        map.ignoreMipmapLimit = true;
        map.Apply(false,true);
        result.Routes[pair.Key].Map=map;
      }
      Debug.Log($"[ACC regions] {label}: {inputs.Length} albedos, {addresses.Count} distinct pattern blocks, base {baseBytes.Length} + patterns {payload.Length} + masks {mapBytes} + mip guide {guideBytes} bytes.");
      return result;
    }
  }
}
