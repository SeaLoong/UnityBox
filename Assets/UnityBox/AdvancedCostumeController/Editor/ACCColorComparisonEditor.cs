using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace UnityBox.AdvancedCostumeController
{
  [CustomEditor(typeof(ACCColorComparison))]
  public sealed class ACCColorComparisonEditor : UnityEditor.Editor
  {
    public override void OnInspectorGUI()
    {
      DrawDefaultInspector();
      var report = (ACCColorComparison)target;
      if (report.ComparedViews > 0)
        EditorGUILayout.HelpBox($"{report.ComparedViews} views | Δ {(report.AuthorBytes-report.OptimizedBytes)/1048576d:F3} MiB | RGB MAE {report.WorstMeanChannelError:F3}/255 | Δ > 16: {report.WorstOutlierPercent:F3}%\n" +
          (report.AcceptsOptimization ? "采用优化 / Optimize" : "保留作者材质 / Keep author materials"), MessageType.Info);
      if (!GUILayout.Button("读取配对构建与 PNG / Compare builds and PNGs")) return;
      var a = EditorUtility.OpenFilePanel("作者材质 Windows 包 / Author bundle", "", "vrca");
      if (a.Length == 0) return;
      var b = EditorUtility.OpenFilePanel("优化材质 Windows 包 / Optimized bundle", Path.GetDirectoryName(a), "vrca");
      if (b.Length == 0) return;
      var left = EditorUtility.OpenFolderPanel("作者材质同机位 PNG / Author views", Path.GetDirectoryName(a), "");
      if (left.Length == 0) return;
      var right = EditorUtility.OpenFolderPanel("优化材质同名 PNG / Optimized views", Path.GetDirectoryName(b), "");
      if (right.Length == 0) return;
      try { Measure(report,a,b,left,right); }
      catch(Exception e){ EditorUtility.DisplayDialog("ACC comparison", e.Message, "OK"); }
    }

    static string Digest(string path)
    {
      using(var file=File.OpenRead(path))
      using(var sha=SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(file)).Replace("-","");
    }

    static Color32[] Pixels(string path, out Vector2Int size)
    {
      var texture=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
      try
      {
        if(!ImageConversion.LoadImage(texture,File.ReadAllBytes(path))) throw new InvalidDataException(path);
        size=new Vector2Int(texture.width,texture.height);
        return texture.GetPixels32();
      }
      finally { DestroyImmediate(texture); }
    }

    static int MaxDelta(Color32 a, Color32 b) =>
      Math.Max(Math.Abs(a.r-b.r),Math.Max(Math.Abs(a.g-b.g),Math.Abs(a.b-b.b)));

    public static void Measure(ACCColorComparison report,string authorBundle,string optimizedBundle,string authorViews,string optimizedViews)
    {
      string[] Names(string folder) => Directory.GetFiles(folder,"*.png").Select(Path.GetFileName).OrderBy(n=>n,StringComparer.Ordinal).ToArray();
      var names=Names(authorViews);
      if(names.Length==0 || !names.SequenceEqual(Names(optimizedViews))) throw new InvalidDataException("Supply the same named views in each folder.");
      float worstMean=0,worstOutliers=0;
      foreach(var name in names)
      {
        var a=Pixels(Path.Combine(authorViews,name),out var size);
        var b=Pixels(Path.Combine(optimizedViews,name),out var otherSize);
        if(size!=otherSize || !a[0].Equals(b[0])) throw new InvalidDataException("View dimensions or background differ: "+name);
        int visible=0,outliers=0;
        long error=0;
        for(int i=0;i<a.Length;i++)
        {
          if(MaxDelta(a[i],a[0])<=15 && MaxDelta(b[i],b[0])<=15 && a[i].a==a[0].a && b[i].a==b[0].a) continue;
          visible++;
          error+=Math.Abs(a[i].r-b[i].r)+Math.Abs(a[i].g-b[i].g)+Math.Abs(a[i].b-b[i].b);
          if(MaxDelta(a[i],b[i])>16 || Math.Abs(a[i].a-b[i].a)>16) outliers++;
        }
        if(visible==0) throw new InvalidDataException("No visible foreground: "+name);
        worstMean=Math.Max(worstMean,(float)(error/(3d*visible)));
        worstOutliers=Math.Max(worstOutliers,100f*outliers/visible);
      }
      var authorBytes=new FileInfo(authorBundle).Length;
      var optimizedBytes=new FileInfo(optimizedBundle).Length;
      var authorHash=Digest(authorBundle);
      var optimizedHash=Digest(optimizedBundle);
      Undo.RecordObject(report,"Measure ACC optimization");
      report.AuthorBytes=authorBytes;report.OptimizedBytes=optimizedBytes;
      report.AuthorBundleHash=authorHash;report.OptimizedBundleHash=optimizedHash;
      report.ComparedViews=names.Length;report.WorstMeanChannelError=worstMean;report.WorstOutlierPercent=worstOutliers;
      EditorUtility.SetDirty(report);
    }
  }
}
