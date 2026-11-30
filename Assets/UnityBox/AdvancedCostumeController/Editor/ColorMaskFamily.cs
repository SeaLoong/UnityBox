using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnityBox.AdvancedCostumeController
{
  // A family is all choices for the same renderer slot, in ACC selection order.
  internal sealed class ColorMaskFamily
  {
    internal static readonly string[] Colors = { "Color", "OutlineColor", "Shadow2ndColor", "BacklightColor", "RimColor", "RimShadeColor" };
    readonly Material[] choices;
    readonly Material original;
    readonly List<(Texture, Texture)> layouts = new List<(Texture, Texture)>();
    readonly Dictionary<Texture,(Color tint,int channel)> dyes = new Dictionary<Texture,(Color,int)>();
    readonly byte[][] planes = new byte[4][];
    Texture maskSource;
    bool baked, layered, nativeLayers;
    internal bool Detail => baked || layered;
    internal string Reason { get; private set; }
    internal ColorMaskFamily(Material original, Material[] choices) { this.original = original; this.choices = choices; }
    bool Reject(string reason) { Reason = reason; return false; }

    static bool SameSampling(Texture a, Texture b) => a is Texture2D && b is Texture2D &&
      a.width == b.width && a.height == b.height && a.wrapModeU == b.wrapModeU &&
      a.wrapModeV == b.wrapModeV && a.filterMode == b.filterMode && a.mipmapCount == b.mipmapCount;

    internal static string PaletteName(Shader shader)
    {
      switch (shader ? shader.name : "")
      {
        case "lilToon": return "UnityBox/ACC/Color Palette Opaque";
        case "Hidden/lilToonOutline": return "UnityBox/ACC/Color Palette Outline";
        case "Hidden/lilToonCutout": return "UnityBox/ACC/Color Palette Cutout";
        case "Hidden/lilToonCutoutOutline": return "UnityBox/ACC/Color Palette Cutout Outline";
        case "Hidden/lilToonTransparent": return "UnityBox/ACC/Color Palette Transparent";
        case "Hidden/lilToonTransparentOutline": return "UnityBox/ACC/Color Palette Transparent Outline";
        case "Hidden/lilToonOnePassTransparent": return "UnityBox/ACC/Color Palette Transparent OnePass";
        case "Hidden/lilToonOnePassTransparentOutline": return "UnityBox/ACC/Color Palette Transparent OnePass Outline";
        case "Hidden/lilToonTwoPassTransparent": return "UnityBox/ACC/Color Palette Transparent TwoPass";
        case "Hidden/lilToonTwoPassTransparentOutline": return "UnityBox/ACC/Color Palette Transparent TwoPass Outline";
        default: return null;
      }
    }

    internal bool Analyze(bool preserveLayers)
    {
      if (!original || PaletteName(original.shader) == null) return Reject("unsupported shader");
      var materials = choices.Append(original).Distinct().ToArray();
      var shader = original.shader;
      if (materials.Any(m => !m || m.shader != shader)) return Reject("different source shaders");
      var main = original.GetTexture("_MainTex");
      if (!(main is Texture2D)) return Reject("missing albedo");
      baked = materials.Any(m => m && m.GetTexture("_MainTex") != main);
      layered = original.GetFloat("_UseMain2ndTex") != 0 || original.GetFloat("_UseMain3rdTex") != 0;
      // For baked albedos, lilToon still evaluates its authored overlay layers after dyeing.
      if (baked) layered = false;
      nativeLayers = preserveLayers;
      if (nativeLayers && baked) return Reject("different author albedos");
      if (nativeLayers && (original.GetFloat("_MainGradationStrength") != 0 ||
          materials.Any(m => m && m.GetVector("_MainTexHSVG") != new Vector4(0,1,1,1) && m.GetTexture("_MainColorAdjustMask"))))
        return Reject("gradation or masked main color correction");
      if (nativeLayers) layered = false;
      if (baked && (original.GetVector("_MainTexHSVG") != new Vector4(0,1,1,1) || original.GetFloat("_MainGradationStrength") != 0))
        return Reject("color adjustment changes baked dye reconstruction");
      if ((layered || baked) && (original.GetTextureOffset("_MainTex") != Vector2.zero || original.GetTextureScale("_MainTex") != Vector2.one ||
          original.GetVector("_MainTex_ScrollRotate") != Vector4.zero)) return Reject("transformed albedo UV");
      var baseline = new SerializedObject(original);
      foreach (var m in materials)
      {
        if (!NativeMaterialColors.SameRenderState(original, baseline, m)) return Reject("different shader or render state");
        for (int n = 0; n < shader.GetPropertyCount(); n++)
        {
          var key = shader.GetPropertyName(n);
          switch (shader.GetPropertyType(n))
          {
            case ShaderPropertyType.Texture:
              if (m.GetTextureScale(key) != original.GetTextureScale(key) || m.GetTextureOffset(key) != original.GetTextureOffset(key)) return Reject(key+" UV");
              if (m.GetTexture(key) == original.GetTexture(key)) break;
              if (layered && (key=="_Main2ndBlendMask" || key=="_Main3rdBlendMask")) break;
              if (baked && (key=="_MainTex" || key=="_BaseMap" || key=="_BaseColorMap") && m.GetTexture(key)==m.GetTexture("_MainTex")) break;
              return Reject(key+" texture differs");
            case ShaderPropertyType.Color:
              if (m.GetColor(key)==original.GetColor(key) || Colors.Any(c=>"_"+c==key) || key=="_BaseColor" ||
                  ((layered || baked || nativeLayers) && (key=="_Color2nd" || key=="_Color3rd")) ||
                  (nativeLayers && (key=="_ShadowColor" || key=="_Shadow3rdColor" || key=="_MainTexHSVG"))) break;
              return Reject(key+" differs");
            case ShaderPropertyType.Vector:
              if (nativeLayers && key=="_MainTexHSVG") break;
              if (m.GetVector(key)!=original.GetVector(key)) return Reject(key+" differs");
              break;
            case ShaderPropertyType.Int:
              if (m.GetInteger(key) != original.GetInteger(key)) return Reject(key+" differs");
              break;
            default:
              if (m.GetFloat(key)!=original.GetFloat(key)) return Reject(key+" differs");
              break;
          }
        }
        if (layered && !ReadLayout(m)) return false;
      }
      if (baked) return InferMasks(main, materials);
      return true;
    }

    bool ReadLayout(Material m)
    {
      var main = m.GetTexture("_MainTex");
      foreach (var layer in new[]{"2nd","3rd"})
      {
        string k = "_Main"+layer, tex = k+"Tex";
        if (m.GetFloat("_UseMain"+layer+"Tex") != 1 || m.GetTexture(tex)!=main ||
            m.GetTextureOffset(tex)!=Vector2.zero || m.GetTextureScale(tex)!=Vector2.one ||
            m.GetFloat(k+"EnableLighting")!=1 || m.GetVector(k+"DissolveParams").x!=0 || m.GetVector(k+"DistanceFade").w!=0 ||
            m.GetVector(tex+"_ScrollRotate")!=Vector4.zero ||
            new[]{"BlendMode","Angle","_UVMode","IsDecal","IsMSDF","AlphaMode","_Cull","IsLeftOnly","IsRightOnly","ShouldCopy","ShouldFlipCopy","ShouldFlipMirror"}.Any(s=>m.GetFloat(tex+s)!=0))
          return Reject("unsupported "+layer+" paint layer");
      }
      var pair = (m.GetTexture("_Main2ndBlendMask"),m.GetTexture("_Main3rdBlendMask"));
      if (!maskSource) maskSource = pair.Item1;
      if (!maskSource || !SameSampling(maskSource,pair.Item1) || !SameSampling(maskSource,pair.Item2)) return Reject("incompatible mask dimensions or sampling");
      if (!layouts.Contains(pair)) layouts.Add(pair);
      return layouts.Count<=2 || Reject("more than two paint layouts");
    }

    bool InferMasks(Texture main, Material[] materials)
    {
      maskSource = main;
      var reference = ColorMaskPixels.Read(main);
      dyes[main] = (Color.white,-1);
      int used = 0;
      foreach (var texture in materials.Select(m=>m.GetTexture("_MainTex")).Distinct().Where(t=>t!=main))
      {
        if (!SameSampling(main,texture)) return Reject("incompatible albedo sampling");
        var variant = ColorMaskPixels.Read(texture);
        // Even one alpha code can move the cutout silhouette across the threshold.
        if (original.GetTag("RenderType", false) != "Opaque")
          for (int i = 0; i < reference.Length; i++)
            if (reference[i].a != variant[i].a) return Reject("different coverage in source alpha");
        if (!ColorMaskPixels.Fit(reference,variant,out var tint,out var weights))
          return Reject("pixel reconstruction exceeds tolerance or alpha differs");
        int index = Array.FindIndex(planes,p=>p!=null && ColorMaskPixels.Reconstructs(reference,variant,tint,p));
        if (index<0)
        {
          if (used==4) return Reject("more than four independent inferred masks");
          index=used++; planes[index]=weights;
        }
        dyes.Add(texture,(tint,index));
      }
      return true;
    }

    internal Material Save(string path, Shader shader)
    {
      var m = new Material(original){shader=shader,renderQueue=original.renderQueue};
      m.SetFloat("_ACCDetailSlot",Detail?1:0);
      m.SetFloat("_ACCBaked",baked?1:0);
      m.SetFloat("_ACCSourceLighting",nativeLayers?1:0);
      if (nativeLayers) m.SetVector("_MainTexHSVG",new Vector4(0,1,1,1));
      if (layered)
        for (int i=0;i<layouts.Count;i++)
        {
          planes[2*i]=ColorMaskPixels.Red(layouts[i].Item1); planes[2*i+1]=ColorMaskPixels.Red(layouts[i].Item2);
        }
      if (Detail) m.SetTexture("_ACCMasks",ColorMaskPixels.Save(path+" Mask.png",maskSource,planes));
      if (!baked && !nativeLayers) { m.SetFloat("_UseMain2ndTex",0); m.SetFloat("_UseMain3rdTex",0); }
      if (!baked && !nativeLayers)
        foreach (var k in new[]{"_Main2ndTex","_Main3rdTex","_Main2ndBlendMask","_Main3rdBlendMask"}) m.SetTexture(k,null);
      Values(original, (k,c)=>m.SetColor(k,c), (k,v)=>m.SetFloat(k,v), (k,v)=>m.SetVector(k,v));
      AssetDatabase.CreateAsset(m,path+".mat");
      return m;
    }

    void Values(Material source, Action<string,Color> color, Action<string,float> scalar, Action<string,Vector4> vector)
    {
      foreach (var key in Colors) color((Detail?"_ACCDetail":"_ACCShell")+key,source.GetColor("_"+key));
      if (layered)
      {
        color("_ACCSecond",source.GetColor("_Color2nd")); color("_ACCThird",source.GetColor("_Color3rd"));
        scalar("_ACCLayout",layouts.IndexOf((source.GetTexture("_Main2ndBlendMask"),source.GetTexture("_Main3rdBlendMask"))));
      }
      if (nativeLayers)
      {
        vector("_ACCSourceTone",source.GetVector("_MainTexHSVG"));
        color("_ACCSourceShadow",source.GetColor("_ShadowColor"));
        color("_ACCSourceShadow3",source.GetColor("_Shadow3rdColor"));
      }
      if (nativeLayers || baked)
      {
        if (source.GetFloat("_UseMain2ndTex")!=0) color("_ACCNativeSecond",source.GetColor("_Color2nd"));
        if (source.GetFloat("_UseMain3rdTex")!=0) color("_ACCNativeThird",source.GetColor("_Color3rd"));
        if (!baked) return;
        var dye=dyes[source.GetTexture("_MainTex")]; color("_ACCSecond",dye.tint);
        var channels=Vector4.zero; if(dye.channel>=0) channels[dye.channel]=1;
        vector("_ACCChannels",channels);
      }
    }

    internal void Write(int i, AnimationClip clip, EditorCurveBinding slot, Material switched = null)
    {
      void Set(string property,float value) => AnimationUtility.SetEditorCurve(clip,
        EditorCurveBinding.FloatCurve(slot.path,slot.type,"material."+property),AnimationCurve.Constant(0,1f/60,value));
      Values(choices[i], (k,c)=>{for(int j=0;j<4;j++) Set(k+"."+"rgba"[j],c[j]);},
        Set,(k,v)=>{for(int j=0;j<4;j++) Set(k+"."+"xyzw"[j],v[j]);});
      AnimationUtility.SetObjectReferenceCurve(clip,slot,switched ? new[]{new ObjectReferenceKeyframe{time=0,value=switched}} : null);
    }
  }
}
