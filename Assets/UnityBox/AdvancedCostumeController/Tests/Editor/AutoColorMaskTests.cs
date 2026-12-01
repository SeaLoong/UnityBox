using System;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UnityBox.AdvancedCostumeController.Tests
{
  public class AutoColorMaskTests
  {
    [Test]
    public void MeasuredComparisonRequiresSavingsAndAllAppearanceLimits()
    {
      var report = ScriptableObject.CreateInstance<ACCColorComparison>();
      try
      {
        report.AuthorBytes = 2 * 1048576;
        report.OptimizedBytes = 1048576;
        report.WorstMeanChannelError = report.MaximumMeanChannelError;
        report.WorstOutlierPercent = report.MaximumOutlierPercent;
        Assert.That(report.AcceptsOptimization, Is.False);
        report.ComparedViews = 8;
        Assert.That(report.AcceptsOptimization, Is.True);
        report.OptimizedBytes++;
        Assert.That(report.AcceptsOptimization, Is.False);
        report.OptimizedBytes--;
        report.WorstMeanChannelError += 0.01f;
        Assert.That(report.AcceptsOptimization, Is.False);
        report.WorstMeanChannelError = 0;
        report.WorstOutlierPercent += 0.01f;
        Assert.That(report.AcceptsOptimization, Is.False);
      }
      finally { Object.DestroyImmediate(report); }
    }

    [Test]
    public void PanelThresholdEditsPersistSupportUndoAndUpdateDecision()
    {
      var path = "Assets/__ACCComparison_" + Guid.NewGuid().ToString("N") + ".asset";
      var comparison = ScriptableObject.CreateInstance<ACCColorComparison>();
      comparison.AuthorBytes = 2 * 1048576;
      comparison.OptimizedBytes = 1048576;
      comparison.ComparedViews = 1;
      comparison.WorstMeanChannelError = 2;
      comparison.WorstOutlierPercent = .2f;
      var edit = typeof(Window).GetMethod("SetComparisonThresholds", BindingFlags.Static | BindingFlags.NonPublic);
      try
      {
        AssetDatabase.CreateAsset(comparison, path);
        Assert.That(comparison.AcceptsOptimization, Is.False);
        Undo.IncrementCurrentGroup();
        edit.Invoke(null, new object[] { comparison, .5f, 2f, .25f });
        Assert.That(comparison.AcceptsOptimization, Is.True);
        Undo.FlushUndoRecordObjects();
        Undo.PerformUndo();
        Assert.That(comparison.AcceptsOptimization, Is.False);
        Undo.PerformRedo();
        Assert.That(comparison.AcceptsOptimization, Is.True);
        AssetDatabase.SaveAssetIfDirty(comparison);
        Resources.UnloadAsset(comparison);
        comparison = AssetDatabase.LoadAssetAtPath<ACCColorComparison>(path);
        Assert.That(new[] { comparison.MinimumSavingMiB, comparison.MaximumMeanChannelError, comparison.MaximumOutlierPercent },
          Is.EqualTo(new[] { .5f, 2f, .25f }));
        edit.Invoke(null, new object[] { comparison, -5f, 300f, 120f });
        Assert.That(new[] { comparison.MinimumSavingMiB, comparison.MaximumMeanChannelError, comparison.MaximumOutlierPercent },
          Is.EqualTo(new[] { 0f, 255f, 100f }));
      }
      finally { AssetDatabase.DeleteAsset(path); }
    }

    [Test]
    public void SourceShaderAcceptsColorOnlyAndRejectsOtherState()
    {
      var shader = Shader.Find("Standard");
      var baseline = new Material(shader);
      var variant = new Material(shader);
      var texture = new Texture2D(2, 2);
      var analyze = typeof(Generator).Assembly.GetType("UnityBox.AdvancedCostumeController.NativeMaterialColors", true)
        .GetMethod("TryAnalyze", BindingFlags.Static | BindingFlags.NonPublic);
      object[] args = {baseline, new[] {baseline, variant}, null};
      bool Accepted() => (bool)analyze.Invoke(null, args);
      try
      {
        variant.SetColor("_Color", new Color(.2f, .3f, .4f, .5f));
        Assert.That(Accepted(), Is.True);
        Assert.That((string[])args[2], Is.EqualTo(new[] { "_Color" }));
        variant.SetTexture("_MainTex", texture);
        Assert.That(Accepted(), Is.False);
        variant.SetTexture("_MainTex", null);
        variant.SetTextureScale("_MainTex", Vector2.one * 2);
        Assert.That(Accepted(), Is.False);
        variant.SetTextureScale("_MainTex", Vector2.one);
        variant.SetFloat("_Glossiness", .17f);
        Assert.That(Accepted(), Is.False);
        variant.SetFloat("_Glossiness", baseline.GetFloat("_Glossiness"));
        variant.SetOverrideTag("IgnoreProjector", "True");
        Assert.That(Accepted(), Is.False);
        variant.CopyPropertiesFromMaterial(baseline);
        variant.SetShaderPassEnabled("FORWARD", false);
        Assert.That(Accepted(), Is.False);
      }
      finally
      {
        Object.DestroyImmediate(baseline);
        Object.DestroyImmediate(variant);
        Object.DestroyImmediate(texture);
      }
    }

    [TestCase("Hidden/lilToonCutoutOutline")]
    [TestCase("Hidden/lilToonTransparent")]
    public void AlphaDifferenceAcrossCutoffKeepsSourceMaterial(string shaderName)
    {
      var shader = Shader.Find(shaderName);
      if (!shader) Assert.Ignore("Requires lilToon.");
      var source = new Material(shader);
      var variant = new Material(shader);
      var tex = new Texture2D(2, 2, TextureFormat.RGBAFloat, false, true);
      var other = new Texture2D(2, 2, TextureFormat.RGBAFloat, false, true);
      try
      {
        tex.SetPixels(Enumerable.Repeat(new Color(.8f,.8f,.8f,.499f), 4).ToArray());
        other.SetPixels(Enumerable.Repeat(new Color(.4f,.8f,.8f,.501f), 4).ToArray());
        tex.Apply(); other.Apply();
        source.SetTexture("_MainTex", tex);
        variant.SetTexture("_MainTex", other);
        var type = typeof(Generator).Assembly.GetType("UnityBox.AdvancedCostumeController.ColorMaskFamily", true);
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var family = Activator.CreateInstance(type, flags, null, new object[]{source, new[]{source,variant}}, null);
        Assert.That(type.GetMethod("Analyze",flags).Invoke(family, new object[]{false}), Is.False);
        Assert.That(type.GetProperty("Reason",flags).GetValue(family), Is.EqualTo("different coverage in source alpha"));
      }
      finally
      {
        Object.DestroyImmediate(source); Object.DestroyImmediate(variant);
        Object.DestroyImmediate(tex); Object.DestroyImmediate(other);
      }
    }

    [Test]
    public void OpaqueOutlineChecksRgbEvenWhenAlbedoAlphaIsZero()
    {
      var pixels = typeof(Generator).Assembly.GetType("UnityBox.AdvancedCostumeController.ColorMaskPixels",true);
      var reference = new[]{ Color.white, new Color(0,0,0,0) };
      var variant = new[]{ Color.white, new Color(1,0,0,0) };
      object[] args = { reference, variant, null, null };
      Assert.That(pixels.GetMethod("Fit",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args),Is.False);
    }

    [Test]
    public void SharedSourceKeepsNativeOverlayToneAndAuthorLighting()
    {
      var shader = Shader.Find("Hidden/lilToonOutline");
      var palette = Shader.Find("UnityBox/ACC/Color Palette Outline");
      if (!shader || !palette) Assert.Ignore("Requires the lilToon palette shader.");
      string folder = "Assets/ACC_NativePaletteTest_" + Guid.NewGuid().ToString("N");
      AssetDatabase.CreateFolder("Assets", Path.GetFileName(folder));
      var tex = new Texture2D(4, 4);
      var other = new Texture2D(4, 4);
      var a = new Material(shader);
      var b = new Material(shader);
      var clip = new AnimationClip();
      try
      {
        AssetDatabase.CreateAsset(tex, folder+"/Color.asset");
        AssetDatabase.CreateAsset(other, folder+"/Print.asset");
        foreach (var mat in new[]{a,b})
        {
          mat.SetTexture("_MainTex",tex);
          mat.SetFloat("_UseMain2ndTex",1);
          mat.SetTexture("_Main2ndTex",other);
        }
        var tone = new Vector4(-.12f,.8f,1,.9f);
        b.SetVector("_MainTexHSVG",tone);
        b.SetColor("_Color2nd",Color.cyan);
        b.SetColor("_Shadow3rdColor",Color.red);
        var type = typeof(Generator).Assembly.GetType("UnityBox.AdvancedCostumeController.ColorMaskFamily",true);
        const BindingFlags flags = BindingFlags.Instance|BindingFlags.NonPublic;
        object Family() => Activator.CreateInstance(type,flags,null,new object[]{a,new[]{a,b}},null);
        var family = Family();
        bool Compatible(object f) => (bool)type.GetMethod("Analyze",flags).Invoke(f,new object[]{true});
        Assert.That(Compatible(family),Is.True);
        var generated=(Material)type.GetMethod("Save",flags).Invoke(family,new object[]{folder+"/Shared",palette});
        Assert.That(generated.GetTexture("_MainTex"),Is.EqualTo(tex));
        Assert.That(generated.GetTexture("_Main2ndTex"),Is.EqualTo(other));
        Assert.That(generated.GetFloat("_UseMain2ndTex"),Is.EqualTo(1));
        var slot=EditorCurveBinding.PPtrCurve("Cloth",typeof(Renderer),"m_Materials.Array.data[0]");
        type.GetMethod("Write",flags).Invoke(family,new object[]{1,clip,slot,generated});
        float Value(string key) => AnimationUtility.GetEditorCurve(clip,EditorCurveBinding.FloatCurve(slot.path,slot.type,"material."+key)).Evaluate(0);
        Assert.That(AnimationUtility.GetObjectReferenceCurve(clip,slot).Single().value,Is.EqualTo(generated));
        Assert.That(Value("_ACCSourceTone.x"),Is.EqualTo(tone.x));
        Assert.That(Value("_ACCSourceShadow3.r"),Is.EqualTo(1));
        Assert.That(Value("_ACCNativeSecond.g"),Is.EqualTo(1));
        b.SetTexture("_MainTex",other);
        Assert.That(Compatible(Family()),Is.False);
        b.SetTexture("_MainTex",tex);
        b.SetFloat("_UseMain2ndTex",0);
        Assert.That(Compatible(Family()),Is.False);
        Assert.That(a.GetTexture("_MainTex"),Is.EqualTo(tex));
      }
      finally
      {
        Object.DestroyImmediate(a); Object.DestroyImmediate(b); Object.DestroyImmediate(clip);
        AssetDatabase.DeleteAsset(folder);
      }
    }

    [Test]
    public void MixedMaterialChoicesShareCompatibleColorsAndRespectAuthoredCurves()
    {
      var shader = Shader.Find("Hidden/lilToonOutline");
      if (!shader || !Shader.Find("UnityBox/ACC/Color Palette Outline")) Assert.Ignore("Requires lilToon opaque outline.");
      string folder = "Assets/ACC_MixedPaletteTest_" + Guid.NewGuid().ToString("N");
      AssetDatabase.CreateFolder("Assets", Path.GetFileName(folder));
      var root = new GameObject("Wardrobe");
      try
      {
        var profile = root.AddComponent<ACCChoiceProfile>();
        var tex = new Texture2D(4,4);
        AssetDatabase.CreateAsset(tex,folder+"/Albedo.asset");
        var materials = Enumerable.Range(0,3).Select(i=>new Material(shader)).ToArray();
        for (int i=0;i<materials.Length;i++)
        {
          materials[i].SetTexture("_MainTex",tex);
          materials[i].SetColor("_Color",new[]{Color.white,Color.green,Color.red}[i]);
          materials[i].SetFloat("_UseMain2ndTex",i==2?0:1);
          AssetDatabase.CreateAsset(materials[i],folder+"/Source "+i+".mat");
        }
        MeshRenderer Renderer(string name)
        {
          var child = new GameObject(name);
          child.transform.SetParent(root.transform,false);
          var renderer = child.AddComponent<MeshRenderer>();
          renderer.sharedMaterial = materials[0];
          return renderer;
        }
        var automatic = Renderer("Auto");
        var authored = Renderer("Authored");
        var autoSlot = EditorCurveBinding.PPtrCurve("Auto",typeof(MeshRenderer),"m_Materials.Array.data[0]");
        var authoredSlot = EditorCurveBinding.PPtrCurve("Authored",typeof(MeshRenderer),"m_Materials.Array.data[0]");
        var manual = EditorCurveBinding.FloatCurve("Authored",typeof(MeshRenderer),"material._Color.r");
        var controller = AnimatorController.CreateAnimatorControllerAtPath(folder+"/Wardrobe.controller");
        controller.CreateBlendTreeInController("Outfit Switching",out var tree);
        var clips = materials.Select((material,i)=>{
          var clip = new AnimationClip();
          AssetDatabase.CreateAsset(clip,folder+"/Choice "+i+".anim");
          var keys = new[]{new ObjectReferenceKeyframe{time=0,value=material}};
          AnimationUtility.SetObjectReferenceCurve(clip,autoSlot,keys);
          AnimationUtility.SetObjectReferenceCurve(clip,authoredSlot,keys);
          tree.AddChild(clip,i);
          return clip;
        }).ToArray();
        AnimationUtility.SetEditorCurve(clips[1],manual,AnimationCurve.Constant(0,1,.25f));
        AssetDatabase.SaveAssets();
        var pass = typeof(Generator).Assembly.GetType("UnityBox.AdvancedCostumeController.AutoColorMasks",true);
        const BindingFlags flags = BindingFlags.Static|BindingFlags.NonPublic;
        pass.GetMethod("Generate",flags).Invoke(null,new object[]{profile,controller,folder,false});
        Material At(AnimationClip clip,EditorCurveBinding slot) =>
          (Material)AnimationUtility.GetObjectReferenceCurve(clip,slot).Single().value;
        Assert.That(automatic.sharedMaterial.shader.name,Is.EqualTo("UnityBox/ACC/Color Palette Outline"));
        Assert.That(At(clips[0],autoSlot),Is.SameAs(automatic.sharedMaterial));
        Assert.That(At(clips[1],autoSlot),Is.SameAs(automatic.sharedMaterial));
        string SourcePath(int i) => folder+"/Source "+i+".mat";
        Assert.That(AssetDatabase.GetAssetPath(At(clips[2],autoSlot)),Is.EqualTo(SourcePath(2)));
        Assert.That(AssetDatabase.GetAssetPath(authored.sharedMaterial),Is.EqualTo(SourcePath(0)));
        for (int i=0;i<clips.Length;i++)
          Assert.That(AssetDatabase.GetAssetPath(At(clips[i],authoredSlot)),Is.EqualTo(SourcePath(i)));
        Assert.That(AnimationUtility.GetEditorCurve(clips[1],manual).Evaluate(0),Is.EqualTo(.25f));
        pass.GetMethod("Restore",flags).Invoke(null,new object[]{profile});
        Assert.That(AssetDatabase.GetAssetPath(automatic.sharedMaterial),Is.EqualTo(SourcePath(0)));
        Assert.That(profile.GeneratedSlots,Is.Empty);
      }
      finally
      {
        Object.DestroyImmediate(root);
        AssetDatabase.DeleteAsset(folder);
      }
    }

    [Test]
    public void BakedAlbedosProduceARegionMaskAndRejectUnrelatedPaint()
    {
      var shader = Shader.Find("Hidden/lilToonOutline");
      var outputShader = Shader.Find("UnityBox/ACC/Color Palette Outline");
      if (!shader || !outputShader) Assert.Ignore("Requires lilToon opaque outline.");
      string path = "Assets/ACC_ColorMaskTest_"+Guid.NewGuid().ToString("N");
      AssetDatabase.CreateFolder("Assets",Path.GetFileName(path));
      var tex = Enumerable.Range(0,3).Select(i=>new Texture2D(32,32,TextureFormat.RGBAFloat,false,true)).ToArray();
      var mats = tex.Select(t=>new Material(shader)).ToArray();
      var clip = new AnimationClip();
      try
      {
        for (int m=0;m<mats.Length;m++)
        {
          var pixels=new Color[32*32];
          for(int i=0;i<pixels.Length;i++)
          {
            float value=.3f+.6f*(i/32)/31f;
            var reference=new Color(value,value*.8f,value*.65f,1);
            var dye = m==2 && i/32>15 ? new Color(.2f,1,.9f,1) : new Color(1,.45f,.25f,1);
            float weight=m==0?0:(i%32)/31f;
            pixels[i]=reference*Color.Lerp(Color.white,dye,weight);
          }
          tex[m].SetPixels(pixels);tex[m].Apply();
          AssetDatabase.CreateAsset(tex[m],path+"/Albedo "+m+".asset");
          mats[m].SetTexture("_MainTex",tex[m]);
          mats[m].SetFloat("_UseMain2ndTex",0);mats[m].SetFloat("_UseMain3rdTex",0);
        }
        var type=typeof(Generator).Assembly.GetType("UnityBox.AdvancedCostumeController.ColorMaskFamily",true);
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        object Family(int variant)=>Activator.CreateInstance(type,flags,null,new object[]{mats[0],new[]{mats[0],mats[variant]}},null);
        var family=Family(1);
        Assert.That(type.GetMethod("Analyze",flags).Invoke(family,new object[]{false}),Is.EqualTo(true),type.GetProperty("Reason",flags).GetValue(family)?.ToString());
        var generated=(Material)type.GetMethod("Save",flags).Invoke(family,new object[]{path+"/Shared",outputShader});
        Assert.That(generated.GetTexture("_MainTex"),Is.EqualTo(tex[0]));
        var mask=(Texture2D)generated.GetTexture("_ACCMasks");
        var reader=typeof(Generator).Assembly.GetType("UnityBox.AdvancedCostumeController.ColorMaskPixels").GetMethod("Read",BindingFlags.Static|BindingFlags.NonPublic);
        var weights=(Color[])reader.Invoke(null,new object[]{mask});
        var binding=EditorCurveBinding.PPtrCurve("Mesh",typeof(Renderer),"m_Materials.Array.data[0]");
        type.GetMethod("Write",flags).Invoke(family,new object[]{1,clip,binding,null});
        float Prop(string name)=>AnimationUtility.GetEditorCurve(clip,EditorCurveBinding.FloatCurve("Mesh",typeof(Renderer),"material."+name)).Evaluate(0);
        var tint=new Color(Prop("_ACCSecond.r"),Prop("_ACCSecond.g"),Prop("_ACCSecond.b"),1);
        if (QualitySettings.activeColorSpace==ColorSpace.Linear)tint=tint.linear;
        Assert.That(Prop("_ACCChannels.x"),Is.EqualTo(1));
        var referencePixels=tex[0].GetPixels();var expected=tex[1].GetPixels();
        for(int i=0;i<weights.Length;i++){
          var actual=referencePixels[i]*Color.Lerp(Color.white,tint,weights[i].r);
          Assert.That(Mathf.Max(Mathf.Abs(actual.r-expected[i].r),Mathf.Abs(actual.g-expected[i].g),Mathf.Abs(actual.b-expected[i].b)),Is.LessThan(.03f));
        }
        Assert.That(type.GetMethod("Analyze",flags).Invoke(Family(2),new object[]{false}),Is.EqualTo(false));
      }
      finally
      {
        Object.DestroyImmediate(clip);
        foreach(var m in mats)Object.DestroyImmediate(m);
        foreach(var t in tex)if(t && !EditorUtility.IsPersistent(t))Object.DestroyImmediate(t);
        AssetDatabase.DeleteAsset(path);
      }
    }
  }
}
