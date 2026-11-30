using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UnityBox.AdvancedCostumeController.Tests
{
  public class AlbedoRegionTests
  {
    [TestCase("Hidden/UnityBox/ACC/Region Native Pass")]
    [TestCase("Hidden/UnityBox/ACC/Region Palette Pass")]
    [Category("UnityBoxGraphics")]
    public void RegionShaderResolvesSiblingIncludes(string name)
    {
      if (!Shader.Find("Hidden/lilToonOutline")) Assert.Ignore("Requires lilToon.");
      var shader = Shader.Find(name);
      Assert.That(shader, Is.Not.Null);
      var material = new Material(shader);
      try
      {
        int pass = material.FindPass("FORWARD");
        Assert.That(pass, Is.GreaterThanOrEqualTo(0));
        UnityEditor.ShaderUtil.CompilePass(material, pass, true);
        Assert.That(UnityEditor.ShaderUtil.ShaderHasError(shader), Is.False);
      }
      finally { Object.DestroyImmediate(material); }
    }

    const BindingFlags Fields = BindingFlags.NonPublic|BindingFlags.Instance;
    static object Pack(Texture2D a,Texture2D b)
    {
      var type=typeof(Generator).Assembly.GetType("UnityBox.AdvancedCostumeController.AlbedoRegionAtlas",true);
      return type.GetMethod("Build",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{new[]{a,b},"ACC region test"});
    }

    static Texture2D Source(byte[] bytes)
    {
      var t=new Texture2D(64,64,TextureFormat.DXT5,true,false){filterMode=FilterMode.Bilinear,anisoLevel=1};
      if (bytes!=null) t.LoadRawTextureData(bytes);
      t.Apply(false,false);
      return t;
    }

    [Test]
    public void AlphaOnlyBlockAndBothTailMipsKeepTheirAddresses()
    {
      var a=Source(null);
      var bytes=new byte[a.GetRawTextureData().Length];
      a.LoadRawTextureData(bytes);a.Apply(false,false);
      bytes[16]=157;bytes[bytes.Length-32]=71;bytes[bytes.Length-16]=197;
      var b=Source(bytes);
      Texture2D patterns=null, map=null, guide=null;
      try
      {
        var atlas=Pack(a,b);Assert.That(atlas,Is.Not.Null);
        var routes=(IDictionary)atlas.GetType().GetField("Routes",Fields).GetValue(atlas);
        var route=routes[b];
        patterns=(Texture2D)atlas.GetType().GetField("Patterns",Fields).GetValue(atlas);
        guide=(Texture2D)atlas.GetType().GetField("LodGuide",Fields).GetValue(atlas);
        map=(Texture2D)route.GetType().GetField("Map",Fields).GetValue(route);
        var tail=(Vector4)route.GetType().GetField("Tail",Fields).GetValue(route);
        Assert.That(patterns.format,Is.EqualTo(TextureFormat.DXT5));
        Assert.That(map.width,Is.EqualTo(16));
        Assert.That(map.isDataSRGB,Is.False);
        Assert.That(tail.x,Is.Positive);
        Assert.That(tail.y,Is.Positive);
        Assert.That(tail.x,Is.Not.EqualTo(tail.y));
      }
      finally
      {
        Object.DestroyImmediate(a);Object.DestroyImmediate(b);
        if(patterns) Object.DestroyImmediate(patterns);
        if(map) Object.DestroyImmediate(map);
        if(guide) Object.DestroyImmediate(guide);
      }
    }

    [Test]
    public void KeepsOriginalWhenTheAddressMapCostsMoreOrFilteringDiffers()
    {
      var a=Source(null);var bytes=new byte[a.GetRawTextureData().Length];
      a.LoadRawTextureData(bytes);a.Apply(false,false);
      new System.Random(137).NextBytes(bytes);
      var b=Source(bytes);
      try
      {
        Assert.That(Pack(a,b),Is.Null);
        b.filterMode=FilterMode.Trilinear;
        Assert.That(Pack(a,b),Is.Null);
      }
      finally {Object.DestroyImmediate(a);Object.DestroyImmediate(b);}
    }
  }
}
