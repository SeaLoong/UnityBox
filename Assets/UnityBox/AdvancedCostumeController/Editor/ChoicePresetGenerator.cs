using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using nadena.dev.modular_avatar.core;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using VRC.SDKBase;

namespace UnityBox.AdvancedCostumeController
{
  internal static class ChoicePresetGenerator
  {
    public static void Bind(ACCConfig config, Dictionary<GameObject, int> indices, string folder)
    {
      var profile = config.CostumesRoot.GetComponent<ACCChoiceProfile>();
      if (!profile) return;
      var states = new Dictionary<string, int>(StringComparer.Ordinal);
      var targets = new HashSet<GameObject>();
      foreach (var choice in profile.Choices)
      {
        if (choice == null || !choice.Target || !choice.Target.transform.IsChildOf(profile.transform) ||
            !targets.Add(choice.Target))
          throw new InvalidOperationException($"ACC: check missing or duplicate choice objects in {profile.name}.");
        foreach (var state in choice.PresetStates)
        {
          if (!indices.TryGetValue(choice.Target, out int index))
            throw new InvalidOperationException($"ACC: preset '{state}' requires the excluded choice '{choice.Target.name}'.");
          if (string.IsNullOrWhiteSpace(state) || !states.TryAdd(state, index))
            throw new InvalidOperationException($"ACC: duplicate or empty preset state '{state}' in {profile.name}.");
        }
      }
      if (states.Count == 0) return;
      var candidates = profile.PresetAnimator
        ? profile.PresetAnimator.GetComponents<ModularAvatarMergeAnimator>().Where(m =>
            m.animator is AnimatorController c && c.layers.Any(l => l.name == profile.PresetLayer)).ToArray()
        : Array.Empty<ModularAvatarMergeAnimator>();
      var merge = candidates.Length == 1 ? candidates[0] : null;

      if (!merge || !(merge.animator is AnimatorController current) || merge.transform.root != profile.transform.root)
        throw new InvalidOperationException($"ACC: assign the preset Merge Animator on this avatar for {profile.name}.");

      bool Visit(AnimatorController controller, bool apply)
      {
        var layer = controller.layers.SingleOrDefault(l => l.name == profile.PresetLayer);
        if (layer == null) throw new InvalidOperationException($"ACC: missing preset layer '{profile.PresetLayer}' in {controller.name}.");
        bool differs = false;
        foreach (var pair in states)
        {
          var state = layer.stateMachine.states.Select(s => s.state).SingleOrDefault(s => s.name == pair.Key);
          var drivers = state ? state.behaviours.OfType<VRC_AvatarParameterDriver>()
            .Where(d => d.parameters.Any(p => p.name == config.MainParameterName)).ToArray() : Array.Empty<VRC_AvatarParameterDriver>();
          if (drivers.Length != 1) throw new InvalidOperationException($"ACC: expected one driver for '{pair.Key}' / '{config.MainParameterName}'.");
          var entries = drivers[0].parameters.Where(p => p.name == config.MainParameterName).ToArray();
          if (entries.Length != 1 || entries[0].type != VRC_AvatarParameterDriver.ChangeType.Set)
            throw new InvalidOperationException($"ACC: expected a Set driver at '{pair.Key}' / '{config.MainParameterName}'.");
          if (entries[0].value == pair.Value) continue;
          differs = true;
          if (apply)
          {
            if (AssetDatabase.GetAssetPath(drivers[0]) != AssetDatabase.GetAssetPath(controller))
              throw new InvalidOperationException($"ACC: preset '{pair.Key}' uses a driver external to the copied controller.");
            entries[0].value = pair.Value;
            EditorUtility.SetDirty(drivers[0]);
          }
        }
        return differs;
      }

      if (!Visit(current, false)) return;
      string sourcePath = AssetDatabase.GetAssetPath(current);
      string path = AssetDatabase.GenerateUniqueAssetPath(Path.Combine(folder, "Preset Bindings.controller").Replace('\\', '/'));
      if (!AssetDatabase.CopyAsset(sourcePath, path)) throw new IOException($"ACC: could not copy '{sourcePath}'.");
      var copy = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
      Visit(copy, true);
      Undo.RecordObject(merge, "Bind ACC preset choices");
      merge.animator = copy;
      ACCEditorUndo.RecordPrefabInstanceModifications(new UnityEngine.Object[] { merge });
    }
  }
}
