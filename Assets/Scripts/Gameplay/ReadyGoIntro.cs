using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GameNet.Gameplay
{
    /// <summary>
    /// 关卡开场 READY / GO 字幕：进入「第X关」场景时先把 Time.timeScale 冻结为 0，
    /// 显示抠好图的 READY（约 1.2 秒）→ GO（约 0.8 秒）→ 淡出，字幕播完才恢复 1 正式开始游戏。
    /// 图片放在 Assets/Resources/开场字幕/READY.png、GO.png（Sprite 导入，透明底）。
    /// 图片缺失时自动退回 TMP 文字字幕，不会卡死游戏。
    /// 自动运行，无需挂任何物体；重新挑战重载关卡时会再播一次。
    /// </summary>
    public sealed class ReadyGoIntro : MonoBehaviour
    {
        private static bool _running;

        private const float ReadySeconds = 1.2f;
        private const float GoSeconds = 0.8f;
        private const float FadeSeconds = 0.3f;
        private const float PopSeconds = 0.35f;
        private const float ImageHeight = 330f;   // 参考分辨率 1920x1080 下的显示高度

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single) return;
            if (!IsLevelScene(scene.name)) return;
            if (_running || FindObjectOfType<ReadyGoIntro>() != null) return;

            new GameObject("[开场字幕]").AddComponent<ReadyGoIntro>();
        }

        private static bool IsLevelScene(string name)
        {
            return !string.IsNullOrEmpty(name) && name.StartsWith("第") && name.EndsWith("关");
        }

        private void Start()
        {
            StartCoroutine(PlayRoutine());
        }

        private IEnumerator PlayRoutine()
        {
            _running = true;
            Time.timeScale = 0f;

            GameObject canvasGo = new GameObject("开场字幕Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 2500;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Sprite readySprite = Resources.Load<Sprite>("开场字幕/READY");
            Sprite goSprite = Resources.Load<Sprite>("开场字幕/GO");
            bool useSprites = readySprite != null && goSprite != null;
            if (!useSprites)
            {
                Debug.LogWarning("[开场字幕] 找不到 Assets/Resources/开场字幕/READY(GO).png 的 Sprite，退回文字字幕。");
            }

            Image image = null;
            TextMeshProUGUI label = null;
            if (useSprites)
            {
                GameObject imgGo = new GameObject("字幕图片", typeof(RectTransform), typeof(Image));
                imgGo.transform.SetParent(canvasGo.transform, false);
                image = imgGo.GetComponent<Image>();
                image.raycastTarget = false;
                image.preserveAspect = true;
                RectTransform rt = image.rectTransform;
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
            }
            else
            {
                TMP_FontAsset font = null;
                TextMeshProUGUI existing = FindObjectOfType<TextMeshProUGUI>(true);
                if (existing != null) font = existing.font;

                GameObject labelGo = new GameObject("字幕", typeof(TextMeshProUGUI));
                labelGo.transform.SetParent(canvasGo.transform, false);
                label = labelGo.GetComponent<TextMeshProUGUI>();
                if (font != null) label.font = font;
                label.fontSize = 160f;
                label.alignment = TextAlignmentOptions.Center;
                label.raycastTarget = false;
                RectTransform rt = label.rectTransform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }

            VertexGradient readyGradient = new VertexGradient(
                Color.white, new Color(1f, 0.93f, 0.55f),
                new Color(1f, 0.93f, 0.55f), new Color(1f, 0.78f, 0.28f));
            VertexGradient goGradient = new VertexGradient(
                new Color(1f, 0.88f, 0.25f), new Color(1f, 0.5f, 0.1f),
                new Color(1f, 0.98f, 0.55f), new Color(1f, 0.38f, 0.08f));

            yield return ShowFrame(image, label, readySprite, "READY", readyGradient, ReadySeconds);
            yield return ShowFrame(image, label, goSprite, "GO!", goGradient, GoSeconds);

            Destroy(canvasGo);
            Time.timeScale = 1f;
            _running = false;
            Debug.Log("[开场字幕] READY/GO 播放完毕，正式开始游戏。");
        }

        /// <summary>弹跳缩放入场（1.6 倍→1 倍）→ 停留 → 淡出（全部用真实时间，不受 timeScale=0 影响）。</summary>
        private static IEnumerator ShowFrame(Image image, TextMeshProUGUI label, Sprite sprite,
            string text, VertexGradient gradient, float holdSeconds)
        {
            RectTransform rt;
            if (image != null)
            {
                image.sprite = sprite;
                image.color = Color.white;
                rt = image.rectTransform;
                float aspect = sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
                rt.sizeDelta = new Vector2(ImageHeight * aspect, ImageHeight);
            }
            else
            {
                label.text = text;
                ApplyArtStyle(label, gradient);
                rt = label.rectTransform;
            }

            float t = 0f;
            while (t < PopSeconds)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / PopSeconds);
                float ease = 1f - (1f - k) * (1f - k);   // ease-out，先大后小“砸”下来
                rt.localScale = Vector3.one * Mathf.Lerp(1.6f, 1f, ease);
                yield return null;
            }
            rt.localScale = Vector3.one;

            yield return new WaitForSecondsRealtime(holdSeconds);

            t = FadeSeconds;
            while (t > 0f)
            {
                t -= Time.unscaledDeltaTime;
                float a = Mathf.Clamp01(t / FadeSeconds);
                if (image != null)
                {
                    Color c = image.color; c.a = a; image.color = c;
                }
                else
                {
                    Color c = label.color; c.a = a; label.color = c;
                }
                yield return null;
            }

            if (image != null) image.sprite = null;
            else label.text = string.Empty;
        }

        /// <summary>文字回退时的艺术字样式：粗体 + 四角渐变 + 深棕描边。</summary>
        private static void ApplyArtStyle(TextMeshProUGUI label, VertexGradient gradient)
        {
            label.fontStyle = FontStyles.Bold;
            label.characterSpacing = 12f;
            label.enableVertexGradient = true;
            label.colorGradient = gradient;
            label.color = Color.white;
            label.outlineWidth = 0.28f;
            label.outlineColor = new Color32(56, 30, 8, 255);
        }
    }
}
