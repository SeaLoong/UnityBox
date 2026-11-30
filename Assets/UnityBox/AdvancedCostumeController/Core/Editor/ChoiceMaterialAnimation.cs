using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace UnityBox.AdvancedCostumeController
{
  internal static class ChoiceMaterialAnimation
  {
    internal static void Apply(GameObject root, GameObject choice, AnimationClip output, IEnumerable<GameObject> parts = null)
    {
      if (!choice || !root.TryGetComponent<ACCChoiceProfile>(out var profile)) return;
      var source = profile.FindChoice(choice)?.MaterialAnimation;
      if (!source) return;

      var renderers = parts?.Where(p => p).SelectMany(p => p.GetComponentsInChildren<Renderer>(true))
        .ToHashSet();
      bool InScope(EditorCurveBinding b)
      {
        if (!typeof(Renderer).IsAssignableFrom(b.type)) return false;
        var target = AnimationUtility.GetAnimatedObject(root, b) as Renderer;
        if (!target) throw new InvalidOperationException($"ACC: {source.name} has a missing renderer at '{b.path}'.");
        return renderers == null || renderers.Contains(target);
      }
      var colors = AnimationUtility.GetCurveBindings(source)
        .Where(b => b.propertyName.StartsWith("material.", StringComparison.Ordinal) && InScope(b)).ToArray();
      var slots = AnimationUtility.GetObjectReferenceCurveBindings(source)
        .Where(b => b.propertyName.StartsWith("m_Materials.Array.data[", StringComparison.Ordinal) && InScope(b)).ToArray();
      var controlled = colors.Concat(slots).Select(b => (b.path, b.type)).ToHashSet();
      var prior = AnimationUtility.GetObjectReferenceCurveBindings(output)
        .Where(b => controlled.Contains((b.path, b.type)) && b.propertyName.StartsWith("m_Materials.Array.data[", StringComparison.Ordinal)).ToArray();
      foreach (var b in prior) AnimationUtility.SetObjectReferenceCurve(output, b, null);
      foreach (var b in slots) AnimationUtility.SetObjectReferenceCurve(output, b, AnimationUtility.GetObjectReferenceCurve(source, b));
      AnimationUtility.SetEditorCurves(output, colors, colors.Select(b => AnimationUtility.GetEditorCurve(source, b)).ToArray());
    }
  }
}
