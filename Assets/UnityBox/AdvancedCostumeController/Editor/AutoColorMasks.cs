using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace UnityBox.AdvancedCostumeController
{
  internal static class AutoColorMasks
  {
    sealed class Slot
    {
      internal Renderer Renderer;
      internal int Index;
      internal EditorCurveBinding Binding;
    }

    sealed class Family
    {
      internal Material Original;
      internal Material[] Choices;
      internal ColorMaskFamily Analysis;
      internal Shader Palette;
      internal string[] NativeColors;
      internal readonly List<SourceGroup> Groups = new List<SourceGroup>();
      internal bool Partial => Groups.Count != 0;
      internal bool DetailBank => !Partial && Analysis.Detail;
      internal string Label => Original.name+" ["+string.Join(", ",Slots.Select(s=>s.Renderer.name+"/"+s.Index))+"]";
      internal readonly List<Slot> Slots = new List<Slot>();
    }

    sealed class SourceGroup
    {
      internal List<Material> Members = new List<Material>();
      internal ColorMaskFamily Analysis;
      internal Material Generated;
    }

    // Some authors mix baked graphics and tints in the same menu. Retain the native
    // swaps at each incompatible choice and share only exact texture/render layouts.
    static bool Analyze(Family family)
    {
      string paletteName = ColorMaskFamily.PaletteName(family.Original.shader);
      family.Palette = paletteName == null ? null : Shader.Find(paletteName);
      bool hasPalette = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null && family.Palette && family.Palette.isSupported && !ShaderUtil.ShaderHasError(family.Palette);
      if (hasPalette && family.Analysis.Analyze(false)) return true;
      // Renderer-wide color curves can also affect slots outside this category.
      if (family.Slots.All(s => s.Renderer.sharedMaterials.Length == 1) &&
          NativeMaterialColors.TryAnalyze(family.Original, family.Choices, out family.NativeColors))
        return true;
      if (!hasPalette) return false;
      var groups = new List<SourceGroup>();
      foreach (var source in family.Choices.Append(family.Original).Distinct())
      {
        if (!source || source.shader != family.Original.shader) continue;
        var group = groups.FirstOrDefault(g => g.Members[0].GetTexture("_MainTex") == source.GetTexture("_MainTex") &&
            new ColorMaskFamily(g.Members[0], new[]{source}).Analyze(true));
        if (group == null) groups.Add(group = new SourceGroup());
        group.Members.Add(source);
      }
      foreach (var group in groups.Where(g => g.Members.Count >= 2))
      {
        if (group.Members.Contains(family.Original))
        {
          group.Members.Remove(family.Original);
          group.Members.Insert(0, family.Original);
        }
        group.Analysis = new ColorMaskFamily(group.Members[0], group.Members.ToArray());
        if (group.Analysis.Analyze(true)) family.Groups.Add(group);
      }
      return family.Partial;
    }

    static void SetSlot(Renderer renderer,int slot,Material material)
    {
      Undo.RecordObject(renderer,"Generate ACC color masks");
      var slots=renderer.sharedMaterials;
      slots[slot]=material;
      renderer.sharedMaterials=slots;
      PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
    }

    internal static void Restore(ACCChoiceProfile profile)
    {
      if (profile.GeneratedSlots.Count==0) return;
      Undo.RecordObject(profile,"Restore ACC source material slots");
      foreach (var slot in profile.GeneratedSlots)
        if (slot.Renderer && slot.Slot>=0 && slot.Slot<slot.Renderer.sharedMaterials.Length &&
            slot.Renderer.sharedMaterials[slot.Slot]==slot.Generated)
          SetSlot(slot.Renderer,slot.Slot,slot.Original);
      profile.GeneratedSlots.Clear();
      PrefabUtility.RecordPrefabInstancePropertyModifications(profile);
    }

    internal static void Generate(ACCChoiceProfile profile, AnimatorController controller,string folder,bool mixer)
    {
      if (mixer)
      {
        Debug.LogWarning("[ACC masks] Using original material animation: Custom Mixer enabled",profile);
        return;
      }
      var tree=AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(controller)).OfType<BlendTree>().Single(t=>t.name=="Outfit Switching");
      var clips=tree.children.Select(c=>(AnimationClip)c.motion).ToArray();
      if (clips.Length<2) return;
      var otherBindings=controller.animationClips.Except(clips).SelectMany(c=>AnimationUtility.GetObjectReferenceCurveBindings(c)
        .Concat(AnimationUtility.GetCurveBindings(c))).Where(b=>typeof(Renderer).IsAssignableFrom(b.type)).ToArray();
      var families=new List<Family>();
      foreach (var binding in AnimationUtility.GetObjectReferenceCurveBindings(clips[0]))
      {
        const string prefix="m_Materials.Array.data[";
        if (!binding.propertyName.StartsWith(prefix,StringComparison.Ordinal)||
            !int.TryParse(binding.propertyName.Substring(prefix.Length).TrimEnd(']'),out int index)) continue;
        var renderer=AnimationUtility.GetAnimatedObject(profile.gameObject,binding) as Renderer;
        if (!renderer || index<0 || index>=renderer.sharedMaterials.Length || otherBindings.Any(b=>b.path==binding.path)) continue;
        var keys=clips.Select(c=>AnimationUtility.GetObjectReferenceCurve(c,binding)).ToArray();
        if (keys.Any(k=>k==null || k.Length!=1 || !(k[0].value is Material))) continue;
        var materials=keys.Select(k=>(Material)k[0].value).ToArray();
        var original=renderer.sharedMaterials[index];
        if (materials.Distinct().Count()<2 || !original) continue;
        // Authored property curves have priority. Replacing their shader would invalidate them.
        if (clips.Any(c=>AnimationUtility.GetCurveBindings(c).Concat(AnimationUtility.GetObjectReferenceCurveBindings(c)).Any(b=>b.path==binding.path &&
            typeof(Renderer).IsAssignableFrom(b.type) && b.propertyName.StartsWith("material.")))) continue;
        var family=families.Find(f=>f.Original==original && f.Choices.SequenceEqual(materials));
        if (family==null)
        {
          family=new Family{ Original=original, Choices=materials, Analysis=new ColorMaskFamily(original,materials) };
          families.Add(family);
        }
        family.Slots.Add(new Slot{Renderer=renderer,Index=index,Binding=binding});
      }
      var valid=new List<Family>();
      foreach (var f in families)
      {
        if (Analyze(f)) valid.Add(f);
        else Debug.LogWarning($"[ACC masks] {f.Label}: {f.Analysis.Reason ?? "no matching palette or source-shader color-only layout"}; keeping source material choices.",profile);
      }
      // Renderer animation properties affect every slot. Two different palettes may share a
      // renderer only if the shader reads different property banks for those materials.
      var conflicts=valid.SelectMany(f=>f.Slots.Select(s=>(family:f,renderer:s.Renderer)))
        .GroupBy(v=>v.renderer).Where(g=>g.Select(v=>v.family).Distinct().Count()>1 &&
          (g.Any(v=>v.family.Partial) || g.Select(v=>v.family).Distinct().GroupBy(f=>f.DetailBank).Any(bank=>bank.Count()>1)))
        .SelectMany(g=>g.Select(v=>v.family)).ToHashSet();
      Undo.RecordObject(profile,"Store ACC source material slots");
      int serial=0;
      var sourceMaterials = new Dictionary<Material, Material>();
      foreach (var f in valid)
      {
        if (conflicts.Contains(f))
        {
          Debug.LogWarning("[ACC masks] Conflicting renderer color properties: "+f.Original.name,profile);
          continue;
        }
        if (f.NativeColors != null)
        {
          var shared = NativeMaterialColors.Prepare(f.Original, f.NativeColors, folder + "/Native Color " + (++serial) + ".mat");
          foreach (var slot in f.Slots)
          {
            if (shared != f.Original)
            {
              SetSlot(slot.Renderer, slot.Index, shared);
              profile.GeneratedSlots.Add(new ACCChoiceProfile.GeneratedSlot
                { Renderer = slot.Renderer, Slot = slot.Index, Original = f.Original, Generated = shared });
            }
            for (int i = 0; i < clips.Length; i++)
              NativeMaterialColors.Write(f.Choices[i], f.NativeColors, clips[i], slot.Binding);
          }
          Debug.Log($"[ACC masks] {f.Label}: shared source material ({f.Original.shader.name}) with {string.Join(", ", f.NativeColors)}.", profile);
          continue;
        }
        if (f.Partial)
        {
          foreach (var group in f.Groups)
          {
            var source = group.Members[0];
            if (!sourceMaterials.TryGetValue(source,out group.Generated))
              sourceMaterials[source] = group.Generated = group.Analysis.Save(folder+"/Palette "+(++serial),f.Palette);
          }
          foreach (var slot in f.Slots)
          {
            var atRest = f.Groups.Find(g=>g.Members.Contains(f.Original));
            if (atRest != null)
            {
              SetSlot(slot.Renderer,slot.Index,atRest.Generated);
              profile.GeneratedSlots.Add(new ACCChoiceProfile.GeneratedSlot{Renderer=slot.Renderer,Slot=slot.Index,Original=f.Original,Generated=atRest.Generated});
            }
            for (int i=0; i<clips.Length; i++)
            {
              var group = f.Groups.Find(g=>g.Members.Contains(f.Choices[i]));
              if (group != null) group.Analysis.Write(group.Members.IndexOf(f.Choices[i]),clips[i],slot.Binding,group.Generated);
            }
          }
          Debug.Log("[ACC masks] "+f.Label+": "+f.Analysis.Reason+
            "; shared native color groups "+string.Join(" | ",f.Groups.Select(g=>g.Generated.name+" = "+string.Join(", ",g.Members.Select(m=>m.name))))+
            "; original swaps "+string.Join(", ",f.Choices.Distinct().Where(m=>!f.Groups.Any(g=>g.Members.Contains(m))).Select(m=>m.name)),profile);
          continue;
        }
        var mat=f.Analysis.Save(folder+"/Palette "+(++serial),f.Palette);
        foreach (var slot in f.Slots)
        {
          SetSlot(slot.Renderer,slot.Index,mat);
          profile.GeneratedSlots.Add(new ACCChoiceProfile.GeneratedSlot{Renderer=slot.Renderer,Slot=slot.Index,Original=f.Original,Generated=mat});
          for (int i=0;i<clips.Length;i++) f.Analysis.Write(i,clips[i],slot.Binding);
        }
        Debug.Log($"[ACC masks] {f.Original.name}: {f.Choices.Distinct().Count()} materials -> {mat.name}, {f.Slots.Count} slots.",profile);
      }
      EditorUtility.SetDirty(profile);
      PrefabUtility.RecordPrefabInstancePropertyModifications(profile);
    }
  }
}
