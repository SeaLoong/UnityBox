using System.Collections.Generic;
using System.Linq;
using nadena.dev.ndmf;
using nadena.dev.ndmf.animator;
using UnityEditor;
using UnityEngine;

[assembly: ExportsPlugin(typeof(UnityBox.AdvancedCostumeController.AlbedoRegionPlugin))]
namespace UnityBox.AdvancedCostumeController
{
  internal sealed class AlbedoRegionPlugin : Plugin<AlbedoRegionPlugin>
  {
    public override string QualifiedName => "top.sealoong.acc.albedo-regions";
    public override string DisplayName => "ACC Shared Albedo Regions";
    protected override void Configure()
    {
      InPhase(BuildPhase.Optimizing)
        .AfterPlugin("dev.limitex.avatar-compressor.texture")
        .BeforePlugin("com.anatawa12.avatar-optimizer")
        .WithRequiredExtensions(new[]{typeof(AnimatorServicesContext)}, s=>s.Run("Pack shared albedo regions",Build));
    }

    static void Build(BuildContext ctx)
    {
      foreach (var group in ctx.AvatarRootObject.GetComponentsInChildren<ACCAlbedoRegionGroup>(true))
      {
        if (EditorUserBuildSettings.activeBuildTarget==BuildTarget.StandaloneWindows64 &&
            PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64).All(api=>api==UnityEngine.Rendering.GraphicsDeviceType.Direct3D11 || api==UnityEngine.Rendering.GraphicsDeviceType.Direct3D12))
          Pack(ctx,group);
        Object.DestroyImmediate(group);
      }
    }

    static void Pack(BuildContext ctx, ACCAlbedoRegionGroup group)
    {
      var anim = ctx.Extension<AnimatorServicesContext>();
      if (group.Targets==null) return;
      var targets = group.Targets.Where(r=>r && r.transform.IsChildOf(ctx.AvatarRootObject.transform)).Distinct().ToArray();
      int slot = group.MaterialSlot;
      if (slot < 0 || targets.Length == 0 || targets.Any(r=>slot >= r.sharedMaterials.Length)) return;
      var materials = new List<Material>();
      var curves = new List<(VirtualClip clip, EditorCurveBinding binding)>();
      foreach (var renderer in targets)
      {
        materials.Add(renderer.sharedMaterials[slot]);
        string path = anim.ObjectPathRemapper.GetVirtualPathForObject(renderer.gameObject);
        string property = $"m_Materials.Array.data[{slot}]";
        foreach (var clip in anim.AnimationIndex.GetClipsForObjectPath(path))
        {
          // A texture animated independently from the material must continue using its original sampler.
          if (clip.GetObjectCurveBindings().Any(b=>b.path==path && b.propertyName.StartsWith("material."))) return;
          if (clip.GetFloatCurveBindings().Any(b=>b.path==path && (b.propertyName=="material._ACCDetailSlot" ||
              b.propertyName=="material._UseMain2ndTex" || b.propertyName=="material._UseMain3rdTex" || b.propertyName=="material._UseParallax"))) return;
          foreach (var binding in clip.GetObjectCurveBindings().Where(b=>b.path==path && b.propertyName==property && b.type.IsAssignableFrom(renderer.GetType())))
          {
            curves.Add((clip,binding));
            materials.AddRange(clip.GetObjectCurve(binding).Select(k=>k.value as Material));
          }
        }
      }
      var native = Shader.Find("UnityBox/ACC/Region Native Outline");
      var palette = Shader.Find("UnityBox/ACC/Region Palette Outline");
      if (!native || !palette || !native.isSupported || !palette.isSupported ||
          ShaderUtil.ShaderHasError(native) || ShaderUtil.ShaderHasError(palette))
      { Debug.LogWarning("[ACC regions] Shader unavailable; keeping original albedos.",group); return; }
      var unique=materials.Where(m=>m).Distinct().ToArray();
      if (unique.Any(m=>!SupportedMaterial(m))) { Debug.LogWarning("[ACC regions] Unsupported albedo sampler or shader; keeping the group.",group); return; }
      var inputs=unique.Select(m=>m.GetTexture("_MainTex") as Texture2D).Distinct().ToArray();
      if (inputs.Length<2 || !inputs[0]) return;
      var atlas=AlbedoRegionAtlas.Build(inputs,group.gameObject.name);
      if (atlas==null)
      {
        Debug.Log("[ACC regions] Original textures retained: "+string.Join(", ",inputs.Select(t=>t ? t.name+"/"+t.format+"/"+t.isReadable : "null")),group);
        return;
      }
      var clones=new Dictionary<Material,Material>();
      foreach (var source in unique)
      {
        var original=(Texture2D)source.GetTexture("_MainTex");
        if (!atlas.Routes.TryGetValue(original,out var route)) continue;
        var shader=source.shader.name=="Hidden/lilToonOutline" ? native : palette;
        var m=new Material(source){shader=shader,renderQueue=source.renderQueue,name=source.name+" (ACC regions)"};
        foreach (string alias in new[]{"_MainTex","_BaseMap","_BaseColorMap"})
          if (m.HasProperty(alias) && source.GetTexture(alias)==original) m.SetTexture(alias,atlas.Base);
        m.SetTexture("_ACCRegionPatterns",atlas.Patterns);
        m.SetTexture("_ACCRegionGuide",atlas.LodGuide);
        m.SetTexture("_ACCRegionMap",route.Map);
        m.SetVector("_ACCRegionTail",route.Tail);
        m.SetVector("_ACCRegionInfo",new Vector4(original.width,original.mipmapCount-1,atlas.Columns,1f/atlas.Patterns.height));
        clones.Add(source,m);
      }
      foreach (var r in targets)
      {
        var array=r.sharedMaterials;
        if (array[slot] && clones.TryGetValue(array[slot],out var replace)) { array[slot]=replace; r.sharedMaterials=array; }
      }
      foreach (var (clip,binding) in curves.Distinct())
      {
        var keys=clip.GetObjectCurve(binding);
        for (int i=0;i<keys.Length;i++)
          if (keys[i].value is Material m && clones.TryGetValue(m,out var replace)) keys[i].value=replace;
        clip.SetObjectCurve(binding,keys);
      }
      Debug.Log($"[ACC regions] Replaced {clones.Count} material variants on {targets.Length} renderers ({curves.Count} animated curves).",group);
    }

    static bool SupportedMaterial(Material m)
    {
      bool native=m.shader.name=="Hidden/lilToonOutline";
      if (!native && (m.shader.name!="UnityBox/ACC/Color Palette Outline" || m.GetFloat("_ACCDetailSlot")!=0)) return false;
      if (m.GetFloat("_UseMain2ndTex")!=0 || m.GetFloat("_UseMain3rdTex")!=0 || m.GetFloat("_UseParallax")!=0) return false;
      var main=m.GetTexture("_MainTex");
      return main && m.GetTexturePropertyNames().All(p=>p=="_MainTex" || p=="_BaseMap" || p=="_BaseColorMap" || m.GetTexture(p)!=main);
    }
  }
}
