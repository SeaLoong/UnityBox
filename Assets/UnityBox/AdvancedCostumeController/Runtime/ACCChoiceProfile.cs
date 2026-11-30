using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITYBOX_VRC_BASE
using VRC.SDKBase;
#endif

namespace UnityBox.AdvancedCostumeController
{
  [DisallowMultipleComponent]
  [AddComponentMenu("UnityBox/ACC Choice Profile")]
  public sealed class ACCChoiceProfile : MonoBehaviour
#if UNITYBOX_VRC_BASE
    , IEditorOnly
#endif
  {
    [Serializable]
    public sealed class Choice
    {
      public GameObject Target;
      public string MenuName;
      public string MenuGroup;
      public Texture2D MenuIcon;
      [Tooltip("Category-relative material animation. For each renderer present, this supplies the complete set of animated material slots and properties. ACC generates visibility separately.")]
      public AnimationClip MaterialAnimation;
      [Tooltip("State names directly inside the specified preset layer which select this target.")]
      public List<string> PresetStates = new List<string>();
    }

    [Serializable]
    public sealed class GeneratedSlot
    {
      public Renderer Renderer;
      public int Slot;
      public Material Original;
      public Material Generated;
    }

    [Tooltip("Infer shared color masks from compatible lilToon material variants during Generate.")]
    public bool GenerateColorMasks = true;
    public ACCColorComparison ColorComparison;
    [HideInInspector] public List<GeneratedSlot> GeneratedSlots = new List<GeneratedSlot>();
    public List<Choice> Choices = new List<Choice>();
    [Tooltip("Object with the MA Merge Animator that drives the outfit preset buttons.")]
    public GameObject PresetAnimator;
    public string PresetLayer;
    [Tooltip("Defaults shown when this category is selected in the ACC window.")]
    public bool EnableParts;
    public bool EnableParameterCompression = true;

    public Choice FindChoice(GameObject target) => Choices.Find(choice => choice != null && choice.Target == target);
  }
}
