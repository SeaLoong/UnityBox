using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UnityBox.AdvancedCostumeController
{
  internal static class ColorMaskPixels
  {
    // Sample the imported textures in shader space without changing their import settings.
    internal static Color[] Read(Texture texture)
    {
      var previous = RenderTexture.active;
      var rt = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
      var pixels = new Texture2D(texture.width, texture.height, TextureFormat.RGBAFloat, false, true);
      try
      {
        Graphics.Blit(texture, rt);
        RenderTexture.active = rt;
        pixels.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0, false);
        return pixels.GetPixels();
      }
      finally
      {
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);
        Object.DestroyImmediate(pixels);
      }
    }

    // Fit variant = base * lerp(1, tint, mask). Validate the quantized mask, including
    // unchanged texels, before accepting the fit. The fit never divides by near-black texels.
    internal static bool Fit(Color[] reference, Color[] variant, out Color tint, out byte[] mask)
    {
      tint = Color.white;
      mask = null;
      if (reference.Length != variant.Length || reference.Length == 0) return false;
      float longest = 0;
      var axis = Vector3.zero;
      for (int i = 0; i < reference.Length; i++)
      {
        var b = reference[i]; var v = variant[i];
        if (Mathf.Abs(b.a - v.a) > 1f / 255) return false;
        if (b.a < .01f || Mathf.Min(b.r, Mathf.Min(b.g, b.b)) < .04f) continue;
        var ratio = new Vector3(v.r / b.r - 1, v.g / b.g - 1, v.b / b.b - 1);
        if (ratio.sqrMagnitude <= longest) continue;
        axis = ratio;
        longest = ratio.sqrMagnitude;
      }
      var weights = new byte[reference.Length];
      double error = 0;
      int visible = 0;
      for (int i = 0; i < weights.Length; i++)
      {
        var b = reference[i]; var v = variant[i];
        var delta = new Vector3(v.r-b.r, v.g-b.g, v.b-b.b);
        var full = new Vector3(b.r*axis.x, b.g*axis.y, b.b*axis.z);
        float w = full.sqrMagnitude > 1e-12f ? Vector3.Dot(full, delta)/full.sqrMagnitude : 0;
        weights[i] = (byte)Mathf.RoundToInt(Mathf.Clamp01(w)*255);
        var residual = delta - full * (weights[i]/255f);
        if (Mathf.Max(Mathf.Abs(residual.x), Mathf.Max(Mathf.Abs(residual.y), Mathf.Abs(residual.z))) > .015f) return false;
        if (b.a > 0) { error += residual.sqrMagnitude; visible++; }
      }
      if (visible == 0 || Math.Sqrt(error / (3.0 * visible)) > .003) return false;
      tint = new Color(1+axis.x,1+axis.y,1+axis.z,1);
      if (QualitySettings.activeColorSpace == ColorSpace.Linear) tint = tint.gamma;
      mask = weights;
      return true;
    }

    // Independently fitted colors often differ by a few mask levels at antialiased edges.
    // Reuse an existing channel only if it reconstructs this variant within the same limits.
    internal static bool Reconstructs(Color[] reference, Color[] variant, Color tint, byte[] weights)
    {
      if (reference.Length != weights.Length || reference.Length != variant.Length) return false;
      if (QualitySettings.activeColorSpace == ColorSpace.Linear) tint = tint.linear;
      double squared = 0;
      int visible = 0;
      for (int i = 0; i < weights.Length; i++)
      {
        if (Mathf.Abs(reference[i].a-variant[i].a) > 1f/255) return false;
        var predicted = reference[i] * Color.LerpUnclamped(Color.white, tint, weights[i] / 255f);
        var error = predicted - variant[i];
        if (Mathf.Max(Mathf.Abs(error.r), Mathf.Max(Mathf.Abs(error.g), Mathf.Abs(error.b))) > .015f) return false;
        if (reference[i].a > 0) { squared += error.r*error.r + error.g*error.g + error.b*error.b; visible++; }
      }
      return visible > 0 && Math.Sqrt(squared / (3.0 * visible)) <= .003;
    }

    internal static Texture2D Save(string path, Texture source, byte[][] planes)
    {
      var rgba = new Color32[source.width * source.height];
      for (int i = 0; i < rgba.Length; i++)
        rgba[i] = new Color32(planes[0]?[i] ?? 0, planes[1]?[i] ?? 0, planes[2]?[i] ?? 0, planes[3]?[i] ?? 0);
      var image = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, true);
      try { image.SetPixels32(rgba); image.Apply(); File.WriteAllBytes(path, image.EncodeToPNG()); }
      finally { Object.DestroyImmediate(image); }
      AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
      var importer = (TextureImporter)AssetImporter.GetAtPath(path);
      importer.sRGBTexture = false;
      importer.alphaIsTransparency = false;
      importer.maxTextureSize = Mathf.Max(source.width, source.height);
      importer.wrapModeU = source.wrapModeU; importer.wrapModeV = source.wrapModeV;
      importer.filterMode = source.filterMode; importer.anisoLevel = source.anisoLevel;
      importer.mipmapEnabled = source.mipmapCount > 1;
      importer.streamingMipmaps = importer.mipmapEnabled;
      importer.npotScale = TextureImporterNPOTScale.None;
      importer.SaveAndReimport();
      return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    internal static byte[] Red(Texture texture) =>
      Read(texture).Select(c => (byte)Mathf.RoundToInt(Mathf.Clamp01(c.r)*255)).ToArray();
  }
}
