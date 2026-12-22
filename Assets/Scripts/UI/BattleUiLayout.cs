using UnityEngine;
using UnityEngine.UI;

namespace CatHeroTrial.UI
{
    public static class UiColors
    {
        public static readonly Color Background = new Color32(10, 14, 34, 255);
        public static readonly Color BackgroundDim = new Color(0.02f, 0.03f, 0.08f, 0.16f);
        public static readonly Color Panel = new Color32(17, 24, 48, 232);
        public static readonly Color PanelLight = new Color32(42, 58, 100, 245);
        public static readonly Color PanelDark = new Color32(8, 12, 26, 238);
        public static readonly Color Text = new Color32(255, 248, 234, 255);
        public static readonly Color Muted = new Color32(214, 221, 244, 255);
        public static readonly Color Accent = new Color32(255, 215, 94, 255);
        public static readonly Color AccentHi = new Color32(255, 240, 168, 255);
        public static readonly Color Danger = new Color32(255, 111, 138, 255);
        public static readonly Color Good = new Color32(124, 232, 193, 255);
        public static readonly Color Fire = new Color32(255, 122, 89, 255);
        public static readonly Color Wind = new Color32(108, 227, 193, 255);
        public static readonly Color Water = new Color32(109, 183, 255, 255);
        public static readonly Color Physical = new Color32(255, 215, 94, 255);
        public static readonly Color Nature = new Color32(124, 232, 162, 255);
        public static readonly Color Boss = new Color32(255, 92, 122, 255);
    }

    public partial class BattleGameController
    {
        private sealed class HeroWidget
        {
            public Image Panel;
            public Image Portrait;
            public Outline Outline;
            public Button Button;
            public Text NameText;
            public Text HpText;
            public Text StatusText;
            public Text PassiveText;
            public Color PanelBaseColor;
        }

        private Text roundText;
        private Text seedText;
        private Text bossTitleText;
        private Text bossHpText;
        private Text bossIntentText;
        private Text elementHintText;
        private Text energyText;
        private Text promptText;
        private Text logText;
        private Text resultTitleText;
        private Text resultStatsText;

        private Image bossPanelImage;
        private Color bossPanelBaseColor;
        private Outline bossOutline;
        private HeroWidget[] heroWidgets;
        private RectTransform handCardsRoot;
        private Button endTurnButton;
        private Button restartButton;
        private Button previousPageButton;
        private Button nextPageButton;
        private Text handPageText;
        private int handPage;
        private GameObject resultOverlay;
        private RectTransform animationLayer;
        private Vector2 battleCenterCss;
        private Vector2 allyEffectCss;
        private Vector2 enemyEffectCss;
        private Rect handDropRect;
        private Rect battleDropRect;
        private readonly Rect[] heroDropRects = new Rect[3];

        private RectTransform CreateRect(Transform parent, string name, float x, float y, float w, float h)
        {
            var go = new GameObject(name, typeof(RectTransform));
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        private RectTransform CreatePanel(Transform parent, string name, float x, float y, float w, float h,
            Color color, bool raycastTarget)
        {
            RectTransform rt = CreateRect(parent, name, x, y, w, h);
            Image image = rt.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = raycastTarget;
            return rt;
        }

        private Text CreateText(Transform parent, string name, float x, float y, float w, float h,
            int fontSize, Color color, TextAnchor alignment, bool bold)
        {
            RectTransform rt = CreateRect(parent, name, x, y, w, h);
            Text text = rt.gameObject.AddComponent<Text>();
            text.font = uiFont;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.fontStyle = FontStyle.Bold;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            if (color.grayscale > 0.35f)
            {
                Shadow shadow = rt.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.72f);
                shadow.effectDistance = new Vector2(1f, -1f);
                shadow.useGraphicAlpha = true;
            }
            text.supportRichText = true;
            return text;
        }
    }
}