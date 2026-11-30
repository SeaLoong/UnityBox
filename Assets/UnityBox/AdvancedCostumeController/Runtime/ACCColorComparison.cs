using UnityEngine;

namespace UnityBox.AdvancedCostumeController
{
  [CreateAssetMenu(menuName = "UnityBox/ACC/Color Optimization Comparison")]
  public sealed class ACCColorComparison : ScriptableObject
  {
    [Tooltip("Minimum reduction in the paired SDK bundle file sizes (MiB).")]
    [Min(0)] public float MinimumSavingMiB = 1f;
    [Tooltip("Maximum foreground mean absolute RGB channel difference in each view (0–255).")]
    [Range(0, 255)] public float MaximumMeanChannelError = 1f;
    [Tooltip("Maximum percentage of foreground pixels with a difference above 16/255 on any RGBA channel.")]
    [Range(0, 100)] public float MaximumOutlierPercent = 0.1f;

    [HideInInspector] public long AuthorBytes;
    [HideInInspector] public long OptimizedBytes;
    [HideInInspector] public int ComparedViews;
    [HideInInspector] public float WorstMeanChannelError;
    [HideInInspector] public float WorstOutlierPercent;
    [HideInInspector] public string AuthorBundleHash;
    [HideInInspector] public string OptimizedBundleHash;

    public bool AcceptsOptimization =>
      ComparedViews > 0 && AuthorBytes > 0 && OptimizedBytes > 0 &&
      AuthorBytes > OptimizedBytes &&
      AuthorBytes - OptimizedBytes >= (double)MinimumSavingMiB * 1048576 &&
      WorstMeanChannelError <= MaximumMeanChannelError &&
      WorstOutlierPercent <= MaximumOutlierPercent;
  }
}
