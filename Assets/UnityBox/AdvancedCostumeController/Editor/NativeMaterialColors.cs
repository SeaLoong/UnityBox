using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnityBox.AdvancedCostumeController
{
  internal static class NativeMaterialColors
  {
    internal static bool TryAnalyze(Material original, Material[] choices, out string[] colors)
    {
      colors = null;
      var shader = original.shader;
      if (!shader || !shader.isSupported || ShaderUtil.ShaderHasError(shader)) return false;
      var changed = new HashSet<string>();
      var baseline = new SerializedObject(original);
      foreach (var source in choices.Distinct())
      {
        if (!SameRenderState(original, baseline, source)) return false;
        for (int p = 0; p < shader.GetPropertyCount(); p++)
        {
          string name = shader.GetPropertyName(p);
          switch (shader.GetPropertyType(p))
          {
            case ShaderPropertyType.Color:
              if (source.GetColor(name).Equals(original.GetColor(name))) break;
              if ((shader.GetPropertyFlags(p) & ShaderPropertyFlags.PerRendererData) != 0) return false;
              changed.Add(name);
              break;
            case ShaderPropertyType.Texture:
              if (source.GetTexture(name) != original.GetTexture(name) ||
                  !source.GetTextureOffset(name).Equals(original.GetTextureOffset(name)) ||
                  !source.GetTextureScale(name).Equals(original.GetTextureScale(name))) return false;
              break;
            case ShaderPropertyType.Vector:
              if (!source.GetVector(name).Equals(original.GetVector(name))) return false;
              break;
            case ShaderPropertyType.Int:
              if (source.GetInteger(name) != original.GetInteger(name)) return false;
              break;
            default:
              if (!source.GetFloat(name).Equals(original.GetFloat(name))) return false;
              break;
          }
        }
      }
      if (shader.name.StartsWith("Hidden/Locked/", StringComparison.Ordinal) ||
          (original.HasProperty("_ShaderOptimizerEnabled") &&
           changed.Any(k => original.GetTag(k + "Animated", false) == "2"))) return false;
      colors = changed.OrderBy(k => k, StringComparer.Ordinal).ToArray();
      return true;
    }

    internal static bool SameRenderState(Material original, SerializedObject baseline, Material source)
    {
      if (!source || source.shader != original.shader || source.renderQueue != original.renderQueue ||
          source.doubleSidedGI != original.doubleSidedGI || source.enableInstancing != original.enableInstancing ||
          source.globalIlluminationFlags != original.globalIlluminationFlags ||
          source.GetTag("RenderType", false) != original.GetTag("RenderType", false) ||
          !new HashSet<string>(source.shaderKeywords).SetEquals(original.shaderKeywords)) return false;
      for (int i = 0; i < original.passCount; i++)
      {
        string pass = original.GetPassName(i);
        if (source.GetShaderPassEnabled(pass) != original.GetShaderPassEnabled(pass)) return false;
      }
      var serialized = new SerializedObject(source);
      foreach (string field in new[] { "stringTagMap", "disabledShaderPasses" })
      {
        var a = baseline.FindProperty(field);
        var b = serialized.FindProperty(field);
        if (a == null || b == null || !SerializedProperty.DataEquals(a, b)) return false;
      }
      return true;
    }

    internal static Material Prepare(Material source, string[] colors, string path)
    {
      // Thry can compile a constant tint into the locked shader. Mark only the
      // generated copy, preserving the authors' locking and animation settings.
      if (!source.HasProperty("_ShaderOptimizerEnabled") ||
          colors.All(k => source.GetTag(k + "Animated", false) == "1")) return source;
      var copy = new Material(source);
      foreach (var property in colors) copy.SetOverrideTag(property + "Animated", "1");
      AssetDatabase.CreateAsset(copy, path);
      return copy;
    }

    internal static void Write(Material source, string[] colors, AnimationClip clip, EditorCurveBinding slot)
    {
      foreach (string name in colors)
      {
        Color value = source.GetColor(name);
        for (int i = 0; i < 4; i++)
        {
          var binding = EditorCurveBinding.FloatCurve(slot.path, slot.type, "material." + name + "." + "rgba"[i]);
          AnimationUtility.SetEditorCurve(clip, binding, AnimationCurve.Constant(0, 1f / 60, value[i]));
        }
      }
      AnimationUtility.SetObjectReferenceCurve(clip, slot, null);
    }
  }
}
