using TMPro;
using UnityEngine;
using UnityEngine.UI;
using GameNet.Gameplay;

namespace GameNet.UI
{
    /// <summary>怒气表现适配器：只监听系统事件，不持有怒气数据。</summary>
    public sealed class HomeownerAngerUI : MonoBehaviour
    {
        [SerializeField] private HomeownerAngerSystem source;
        [SerializeField] private Slider slider;
        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_Text valueText;
        [SerializeField] private Image stageImage;
        [SerializeField] private TMP_Text stageText;
        private RectTransform unreachedCover;
        [SerializeField] private Sprite calmSprite;
        [SerializeField] private Sprite annoyedSprite;
        [SerializeField] private Sprite angrySprite;
        [SerializeField] private Sprite furiousSprite;

        public void ConfigureVisuals(HomeownerAngerSystem angerSource, Slider angerSlider, Image angerFill,
            TMP_Text angerValueText, Image portrait, TMP_Text label, Sprite calm, Sprite annoyed,
            Sprite angry, Sprite furious)
        {
            source = angerSource;
            slider = angerSlider;
            fillImage = angerFill;
            valueText = angerValueText;
            stageImage = portrait;
            stageText = label;
            calmSprite = calm;
            annoyedSprite = annoyed;
            angrySprite = angry;
            furiousSprite = furious;
        }

        private void OnEnable()
        {
            if (source == null) source = FindObjectOfType<HomeownerAngerSystem>();
            if (source == null) return;
            source.OnAngerChanged += HandleAngerChanged;
            source.OnAngerStageChanged += HandleAngerStageChanged;
            HandleAngerChanged(source.CurrentAnger, source.MaxAnger, source.GetNormalizedAnger());
        }

        private void OnDisable()
        {
            if (source == null) return;
            source.OnAngerChanged -= HandleAngerChanged;
            source.OnAngerStageChanged -= HandleAngerStageChanged;
        }

        private void HandleAngerChanged(float current, float max, float normalized)
        {
            if (slider != null) slider.value = normalized;
            if (fillImage != null)
            {
                // 原进度图含透明留白；以图内渐变槽的归一化边界校准覆盖区域。
                var background = fillImage.transform.parent.GetComponent<Image>();
                if (background != null && background.sprite != null)
                {
                    Rect art = GameNet.Gameplay.DukeFurnitureForeground.GetArtworkRect(background);
                    fillImage.rectTransform.sizeDelta = new Vector2(art.width * .7625f, art.height * .07778f);
                    fillImage.rectTransform.anchoredPosition = new Vector2(art.xMin + art.width * .56875f, art.yMax - art.height * .50556f);
                }
                fillImage.fillAmount = normalized;
                if (unreachedCover == null)
                {
                    var cover = new GameObject("未达成怒气遮盖", typeof(Image));
                    unreachedCover = (RectTransform)cover.transform;
                    unreachedCover.SetParent(fillImage.transform, false);
                    cover.GetComponent<Image>().color = new Color(0f, 0f, 0f, .9f);
                    cover.GetComponent<Image>().raycastTarget = false;
                    var labelGo = new GameObject("三段怒气阈值", typeof(Image));
                    var labelRect = (RectTransform)labelGo.transform; labelRect.SetParent(fillImage.transform, false);
                    labelRect.anchorMin = new Vector2(0f, -.8f); labelRect.anchorMax = new Vector2(1f, -.05f);
                    labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
                    labelGo.GetComponent<Image>().color = new Color(.08f,.05f,.02f,1f);
                    labelGo.GetComponent<Image>().raycastTarget = false;
                    var textGo = new GameObject("阈值说明", typeof(TextMeshProUGUI)); textGo.transform.SetParent(labelRect,false);
                    var label = textGo.GetComponent<TextMeshProUGUI>();
                    label.text = "第一段 <40%      第二段 40–79%      第三段 ≥80%";
                    if (valueText != null) label.font = valueText.font;
                    label.enableAutoSizing = true; label.fontSizeMax = 32; label.fontSizeMin = 12;
                    label.alignment = TextAlignmentOptions.Center; label.raycastTarget = false;
                    label.rectTransform.anchorMin = Vector2.zero; label.rectTransform.anchorMax = Vector2.one;
                    label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
                }
                unreachedCover.anchorMin = new Vector2(normalized, 0f);
                unreachedCover.anchorMax = Vector2.one;
                unreachedCover.offsetMin = unreachedCover.offsetMax = Vector2.zero;
            }
            if (valueText != null) valueText.text = $"{Mathf.RoundToInt(current)} / {Mathf.RoundToInt(max)}";
            ApplyStage(source != null ? source.GetCurrentStage() : AngerStage.Calm);
        }

        private void HandleAngerStageChanged(AngerStage previous, AngerStage current)
        {
            ApplyStage(current);
        }

        private void ApplyStage(AngerStage stage)
        {
            if (stageImage != null)
            {
                stageImage.sprite = stage switch
                {
                    AngerStage.Annoyed => annoyedSprite,
                    AngerStage.Angry => angrySprite,
                    AngerStage.Furious => furiousSprite,
                    _ => calmSprite
                };
                stageImage.preserveAspect = true;
            }

            if (stageText != null)
            {
                stageText.text = stage switch
                {
                    AngerStage.Annoyed => "第一段 (0–39%)",
                    AngerStage.Angry => "第二段 (40–79%)",
                    AngerStage.Furious => "第三段 (80–100%)",
                    _ => "烦躁 (0-30%)"
                };
            }
        }
    }
}
