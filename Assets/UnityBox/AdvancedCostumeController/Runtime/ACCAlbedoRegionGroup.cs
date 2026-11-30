using UnityEngine;
#if UNITYBOX_VRC_BASE
using VRC.SDKBase;
#endif

namespace UnityBox.AdvancedCostumeController
{
  [AddComponentMenu("UnityBox/ACC Shared Albedo Regions")]
  public sealed class ACCAlbedoRegionGroup : MonoBehaviour
#if UNITYBOX_VRC_BASE
    , IEditorOnly
#endif
  {
    [Tooltip("Renderers whose selected material slot belongs to the same UV layout. The Windows build checks all animated material choices.")]
    public Renderer[] Targets = new Renderer[0];
    [Min(0)] public int MaterialSlot;
  }
}
