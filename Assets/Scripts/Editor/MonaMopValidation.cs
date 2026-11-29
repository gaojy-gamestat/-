using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class MonaMopValidation
{
    const string Root = "Assets/MonaMop";
    const string StateName = "MopLeft";

    [Serializable] class Frame { public string file; public string sha256; }
    [Serializable] class Timing
    {
        public int pivotX, pivotY, total_ms;
        public int[] durationMs;
        public Frame[] frames;
    }

    [MenuItem("Tools/Mona/Validate Mop Animation")]
    public static void ValidateMenu()
    {
        Validate();
        Debug.Log("Mona MopLeft: 12 sprites and 37 timing samples passed.");
    }

    public static void Run()
    {
        try { Validate(); EditorApplication.Exit(0); }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    static void Validate()
    {
        var timing = JsonUtility.FromJson<Timing>(File.ReadAllText(Root + "/Timing.json"));
        Require(timing.frames.Length == 12 && timing.durationMs.Length == 12, "Expected 12 frames");
        Require(timing.durationMs.All(ms => ms == 125) && timing.durationMs.Sum() == 1500
            && timing.total_ms == 1500, "Incorrect frame timing");
        Require(Directory.GetFiles(Root + "/Frames", "*.png").Length == 12, "Unexpected sprite count");
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Root + "/MopLeft.anim");
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Root + "/MonaMop.controller");
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/MonaMop.prefab");
        Require(clip && controller && prefab, "Missing animation, controller or prefab");
        Require(AnimationUtility.GetAnimationClipSettings(clip).loopTime
            && Mathf.Abs(clip.length - 1.5f) < .001f, "Incorrect loop or clip duration");
        Require(AnimationUtility.GetCurveBindings(clip).Length == 0, "Unexpected transform animation");
        var bindings = AnimationUtility.GetObjectReferenceCurveBindings(clip);
        Require(bindings.Length == 1 && bindings[0].path == ""
            && bindings[0].type == typeof(SpriteRenderer) && bindings[0].propertyName == "m_Sprite",
            "Incorrect sprite binding");
        var machine = controller.layers[0].stateMachine;
        Require(machine.defaultState && machine.defaultState.name == StateName
            && machine.defaultState.motion == clip, "Incorrect default animation state");
        Require(prefab.GetComponent<Animator>()
            && prefab.GetComponent<Animator>().runtimeAnimatorController == controller
            && !prefab.GetComponent<Animator>().applyRootMotion, "Incorrect prefab animator");
        var sample = UnityEngine.Object.Instantiate(prefab);
        int elapsed = 0, sampleCount = 0;
        try
        {
            var renderer = sample.GetComponent<SpriteRenderer>();
            Require(renderer, "Missing SpriteRenderer");
            for (int i = 0; i < 12; i++)
            {
                string path = Root + "/Frames/" + timing.frames[i].file;
                using (var sha = SHA256.Create())
                {
                    string hash = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path)))
                        .Replace("-", "").ToLowerInvariant();
                    Require(hash == timing.frames[i].sha256, "PNG differs from approved delivery: " + path);
                }
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Require(sprite && sprite.rect.size == new Vector2(1024, 1024)
                    && sprite.pixelsPerUnit == 1024
                    && Vector2.Distance(sprite.pivot, new Vector2(timing.pivotX, 1024 - timing.pivotY)) < .1f,
                    "Incorrect sprite size, PPU or foot pivot: " + path);
                Require(importer.textureCompression == TextureImporterCompression.Uncompressed
                    && !importer.mipmapEnabled && importer.alphaIsTransparency
                    && importer.filterMode == FilterMode.Bilinear, "Incorrect texture import: " + path);
                foreach (int offset in new[] { 1, 62, 124 })
                {
                    clip.SampleAnimation(sample, (elapsed + offset) / 1000f);
                    Require(renderer.sprite == sprite, "Incorrect frame interval: " + (i + 1));
                    sampleCount++;
                }
                elapsed += 125;
            }
            var animator = sample.GetComponent<Animator>();
            animator.Rebind();
            animator.Play(StateName, 0, 1501f / 1500f);
            animator.Update(0f);
            Require(renderer.sprite == AssetDatabase.LoadAssetAtPath<Sprite>(
                Root + "/Frames/" + timing.frames[0].file), "Loop does not return to frame 1");
            sampleCount++;
            Require(sample.transform.position == Vector3.zero, "Unexpected root movement");
        }
        finally { UnityEngine.Object.DestroyImmediate(sample); }

        File.WriteAllText("MONA_MOP_VALIDATION.md",
            "# Mona 拖地动画接入验证\n\n"
            + "基线：先从 GitHub main 拉取到 `5cbb689`（含 4 个新提交），再增加本次动画资产。\n\n"
            + "- 引擎：" + Application.unityVersion + "；在当前项目实际编译和加载通过。\n"
            + "- 12 张 1024×1024 RGBA；每帧 125ms，循环 1.5 秒。\n"
            + "- 12 张 PNG 的 SHA256 与指定桌面修订成品一致。\n"
            + "- " + sampleCount + " 次时序采样通过，覆盖每帧开始/中间/结束及循环边界。\n"
            + "- Sprite 支点、PPU、透明导入、循环片段、Controller 和 Prefab 引用通过。\n"
            + "- 未添加位移曲线或 Root Motion。\n\n"
            + "资源入口：`Assets/MonaMop/MonaMop.prefab`，状态 `MopLeft`。\n"
            + "可编辑分层稿：`ArtSources/MonaMop/MonaMop.ora`。\n\n"
            + "本次为动画资产交付，尚未将拖地行为安排到第一关巡逻或联网行为中。\n"
            + "正式场景、Duke 行为和现有 Mona 行走资产不因本次交付改变。\n\n"
            + "复查入口：`MonaMopValidation.Run` 或菜单 Tools > Mona > Validate Mop Animation。\n");
    }
}
