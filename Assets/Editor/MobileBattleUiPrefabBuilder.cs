using System.IO;
using CatHeroTrial.Core;
using CatHeroTrial.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class MobileBattleUiPrefabBuilder
{
    private const string PrefabPath = "Assets/Prefabs/BattleUI_Mobile.prefab";
    private const string ReferencePath = "Assets/Resources/BattleUiPrefabReference.asset";

    private static Font uiFont;

    public static void BuildForCommandLine()
    {
        Build();
    }

    [MenuItem("Tools/CatHero/Build Mobile BattleUI Prefab")]
    public static void BuildFromMenu()
    {
        Build();
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab != null)
        {
            Selection.activeObject = prefab;
            AssetDatabase.OpenAsset(prefab);
            EditorGUIUtility.PingObject(prefab);
        }
    }

    private static void Build()
    {
        uiFont = Resources.Load<Font>("Fonts/NotoSansSC-VF");
        if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Sprite backgroundSprite = Resources.Load<Sprite>("Art/bg_anime_arena");
        Sprite cardFrameSprite = Resources.Load<Sprite>("Art/card_frame_anime");
        Sprite bossSprite = Resources.Load<Sprite>("Art/boss_rat_king_anime");
        Sprite energySprite = Resources.Load<Sprite>("Art/energy_cost_base");
        Sprite[] heroSprites =
        {
            Resources.Load<Sprite>("Art/cat_guardian_anime"),
            Resources.Load<Sprite>("Art/cat_shadow_anime"),
            Resources.Load<Sprite>("Art/cat_priest_anime")
        };

        var root = new GameObject("BattleUI_Mobile", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = false;
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(390f, 844f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.matchWidthOrHeight = 0.5f;
        scaler.referencePixelsPerUnit = 100f;

        RectTransform background = CreateFullPanel(root.transform, "Background", UiColors.Background, false);
        if (backgroundSprite != null)
        {
            Image backgroundImage = background.GetComponent<Image>();
            backgroundImage.sprite = backgroundSprite;
            backgroundImage.type = Image.Type.Simple;
            backgroundImage.preserveAspect = false;
            backgroundImage.color = Color.white;
        }
        CreateFullPanel(root.transform, "BackgroundDim", UiColors.BackgroundDim, false);
        RectTransform contentRoot = new GameObject("ContentRoot", typeof(RectTransform)).GetComponent<RectTransform>();
        contentRoot.SetParent(root.transform, false);
        contentRoot.anchorMin = new Vector2(0.5f, 0.5f);
        contentRoot.anchorMax = new Vector2(0.5f, 0.5f);
        contentRoot.pivot = new Vector2(0.5f, 0.5f);
        contentRoot.anchoredPosition = Vector2.zero;
        contentRoot.sizeDelta = new Vector2(390f, 844f);

        RectTransform topBar = CreatePanel(contentRoot, "TopBar", 8f, 8f, 374f, 56f, UiColors.Panel, false);
        CreatePanel(topBar, "TopGoldLine", 0f, 0f, 374f, 2f, UiColors.Accent, false);
        CreateText(topBar, "Title", 16f, 4f, 232f, 48f, 22, UiColors.Accent, TextAnchor.MiddleLeft, "猫咪英雄 · 三回合试炼");
        CreateText(topBar, "RoundText", 144f, 5f, 214f, 25f, 18, UiColors.Text, TextAnchor.MiddleRight, "回合 1 / 10");
        CreateText(topBar, "SeedText", 144f, 29f, 214f, 18f, 13, UiColors.Muted, TextAnchor.MiddleRight, "固定种子 20261217");

        RectTransform allyColumn = CreateEmptyRect(contentRoot, "AllyColumn", 8f, 70f, 183f, 444f);
        var heroes = GameDatabase.CreateHeroes();
        float heroH = 144f;
        for (int i = 0; i < heroes.Count; i++)
        {
            HeroState hero = heroes[i];
            RectTransform heroPanel = CreatePanel(allyColumn, "Hero_" + (i + 1) + "_" + hero.Name,
                0f, i * (heroH + 6f), 183f, heroH, UiColors.Panel, false);
            if (heroSprites[i] != null)
            {
                CreateImage(heroPanel, "Portrait", 6f, (heroH - 56f) * 0.5f, 56f, 56f,
                    heroSprites[i], Color.white, true);
            }
            else
            {
                CreatePanel(heroPanel, "PortraitPlaceholder", 6f, (heroH - 56f) * 0.5f, 56f, 56f, UiColors.PanelLight, false);
            }

            const float textX = 68f;
            const float textW = 111f;
            CreateText(heroPanel, "Name", textX, 8f, textW, 24f, 14, UiColors.Text, TextAnchor.MiddleLeft,
                hero.Name + " · " + hero.Role);
            CreateText(heroPanel, "Hp", textX, 31f, textW, 20f, 12, UiColors.Text, TextAnchor.MiddleLeft,
                "生命 " + hero.Hp + " / " + hero.MaxHp + "   护盾 0");
            CreateText(heroPanel, "Status", textX, 51f, textW, 18f, 11, UiColors.Muted, TextAnchor.MiddleLeft, "状态正常");
            CreateText(heroPanel, "Passive", textX, 70f, textW, 70f, 10, UiColors.Muted, TextAnchor.UpperLeft,
                "被动：" + hero.PassiveText);
        }

        BossState boss = GameDatabase.CreateBoss();
        RectTransform bossPanel = CreatePanel(contentRoot, "BossPanel", 199f, 70f, 183f, 188f, UiColors.Panel, false);
        if (bossSprite != null)
        {
            CreateImage(bossPanel, "BossPortrait", (183f - 72f) * 0.5f, 6f, 72f, 72f, bossSprite, Color.white, true);
        }
        else
        {
            CreatePanel(bossPanel, "BossPortraitPlaceholder", (183f - 72f) * 0.5f, 6f, 72f, 72f, UiColors.PanelLight, false);
        }
        CreateText(bossPanel, "BossTitle", 6f, 80f, 171f, 22f, 15, UiColors.Text, TextAnchor.MiddleCenter,
            boss.Name + " · " + GameDatabase.ElementName(boss.Element) + "属性");
        CreateText(bossPanel, "BossHp", 6f, 102f, 171f, 20f, 12, UiColors.Text, TextAnchor.MiddleCenter,
            "生命 " + boss.Hp + " / " + boss.MaxHp + "   无燃烧");
        Text elementHint = CreateText(bossPanel, "ElementHint", 8f, 122f, 167f, 34f, 10, UiColors.Accent,
            TextAnchor.MiddleCenter, "火克风 1.5× · 水逆风 0.75×");
        elementHint.horizontalOverflow = HorizontalWrapMode.Wrap;

        RectTransform intentPanel = CreatePanel(contentRoot, "IntentPanel", 199f, 264f, 183f, 146f, UiColors.PanelDark, false);
        CreateText(intentPanel, "IntentHeader", 10f, 5f, 163f, 24f, 13, UiColors.Accent, TextAnchor.MiddleLeft, "Boss 意图");
        Text intentBody = CreateText(intentPanel, "BossIntent", 10f, 32f, 163f, 106f, 12, UiColors.Accent,
            TextAnchor.UpperLeft, "当前意图：普攻 20\n目标：当前生命最高的猫\n下回合：蓄力 0（重击 +50%）");
        intentBody.lineSpacing = 0.95f;

        RectTransform logPanel = CreatePanel(contentRoot, "LogPanel", 199f, 416f, 183f, 98f, UiColors.PanelDark, false);
        CreateText(logPanel, "Prompt", 10f, 3f, 163f, 20f, 12, UiColors.Accent, TextAnchor.MiddleLeft, "拖拽卡牌到战场释放");
        Text logText = CreateText(logPanel, "LogText", 10f, 24f, 163f, 72f, 10, UiColors.Muted, TextAnchor.UpperLeft,
            "战斗开始：固定种子 20261217，玩家先手。\n第 1 回合：能量 3，起手 5 张。");
        logText.lineSpacing = 0.95f;

        RectTransform handPanel = CreatePanel(contentRoot, "HandPanel", 8f, 520f, 374f, 316f, UiColors.Panel, false);
        CreatePanel(handPanel, "HandTopLine", 0f, 0f, 374f, 2f, UiColors.Accent, false);

        RectTransform handCards = CreateEmptyRect(handPanel, "HandCards", 8f, 4f, 358f, 242f);
        CardDefinition[] sampleCards = { GameDatabase.Slash, GameDatabase.HealingPurr };
        const float mobileCardW = 164f;
        const float mobileCardH = 218f;
        const float mobileCardGap = 10f;
        const float mobileCardStartX = 10f;
        const float mobileCardY = 12f;
        for (int i = 0; i < sampleCards.Length; i++)
        {
            CreateSampleCard(handCards, sampleCards[i], "Card_" + (i + 1) + "_" + sampleCards[i].Name,
                mobileCardStartX + i * (mobileCardW + mobileCardGap), mobileCardY, mobileCardW, mobileCardH,
                energySprite, cardFrameSprite);
        }

        RectTransform energyBox = CreatePanel(handPanel, "EnergyBox", 8f, 254f, 92f, 52f, UiColors.PanelLight, false);
        if (energySprite != null)
        {
            CreateImage(energyBox, "EnergyIcon", 5f, 15f, 20f, 20f, energySprite, Color.white, true);
        }
        CreateText(energyBox, "EnergyText", 30f, 8f, 58f, 36f, 12, UiColors.Accent, TextAnchor.MiddleCenter, "3/3");

        RectTransform prevRect = CreatePanel(handPanel, "PrevPage", 106f, 258f, 44f, 44f, UiColors.PanelLight, true);
        CreateText(prevRect, "Label", 0f, 0f, 44f, 44f, 12, UiColors.Text, TextAnchor.MiddleCenter, "上页");
        CreateText(handPanel, "PageText", 152f, 262f, 36f, 34f, 11, UiColors.Muted, TextAnchor.MiddleCenter, "1/3");
        RectTransform nextRect = CreatePanel(handPanel, "NextPage", 190f, 258f, 44f, 44f, UiColors.PanelLight, true);
        CreateText(nextRect, "Label", 0f, 0f, 44f, 44f, 12, UiColors.Text, TextAnchor.MiddleCenter, "下页");

        RectTransform endTurn = CreatePanel(handPanel, "EndTurnButton", 252f, 256f, 114f, 48f, UiColors.Danger, false);
        CreateText(endTurn, "Label", 0f, 0f, 114f, 48f, 15, Color.white, TextAnchor.MiddleCenter, "结束回合");

        RectTransform overlay = CreateFullPanel(contentRoot, "ResultOverlay", new Color(0.02f, 0.015f, 0.01f, 0.82f), true);
        RectTransform resultPanel = CreatePanel(overlay, "ResultPanel", 11f, 237f, 368f, 370f, UiColors.Panel, false);
        Outline resultOutline = resultPanel.gameObject.AddComponent<Outline>();
        resultOutline.effectColor = UiColors.Accent;
        resultOutline.effectDistance = new Vector2(2f, -2f);
        CreateText(resultPanel, "ResultTitle", 20f, 24f, 328f, 52f, 30, UiColors.Accent, TextAnchor.MiddleCenter, "试炼胜利");
        CreateText(resultPanel, "ResultStats", 24f, 88f, 320f, 190f, 18, UiColors.Text, TextAnchor.UpperCenter,
            "回合数：1 / 10\n剩余血量：200 / 200\n造成伤害：0\n承受伤害：0\n最终结果：胜利");
        RectTransform restart = CreatePanel(resultPanel, "RestartButton", 89f, 302f, 190f, 44f, UiColors.Accent, false);
        CreateText(restart, "Label", 0f, 0f, 190f, 44f, 19, UiColors.Background, TextAnchor.MiddleCenter, "重开一局");
        overlay.gameObject.SetActive(false);

        Directory.CreateDirectory("Assets/Prefabs");
        if (File.Exists(PrefabPath)) AssetDatabase.DeleteAsset(PrefabPath);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        BattleUiPrefabReference reference = AssetDatabase.LoadAssetAtPath<BattleUiPrefabReference>(ReferencePath);
        if (reference == null)
        {
            throw new System.Exception("Missing BattleUiPrefabReference asset: " + ReferencePath);
        }
        reference.mobilePrefab = prefab;
        EditorUtility.SetDirty(reference);
        AssetDatabase.SaveAssets();

        Debug.Log("MOBILE_BATTLE_UI_PREFAB_BUILT=" + PrefabPath);
    }

    private static void CreateSampleCard(Transform parent, CardDefinition def, string name, float x, float y, float w, float h,
        Sprite energySprite, Sprite cardFrameSprite)
    {
        RectTransform card = CreatePanel(parent, name, x, y, w, h, new Color(0f, 0f, 0f, 0f), true);
        if (cardFrameSprite != null)
        {
            CreateImage(card, "Frame", 0f, 0f, w, h, cardFrameSprite, Color.white, true);
        }
        else
        {
            card.GetComponent<Image>().color = UiColors.PanelDark;
        }

        float costSize = Mathf.Clamp(w * 0.25f, 38f, 48f);
        float costX = w * 0.135f;
        float costY = h * 0.022f;
        if (energySprite != null)
        {
            CreateImage(card, "CostBase", costX, costY, costSize, costSize, energySprite, Color.white, true);
        }
        else
        {
            CreatePanel(card, "CostBase", costX, costY, costSize, costSize, UiColors.PanelLight, false);
        }
        CreateText(card, "CostText", costX, costY, costSize, costSize,
            Mathf.RoundToInt(costSize * 0.52f), Color.white, TextAnchor.MiddleCenter, def.Cost.ToString());

        float innerX = w * 0.205f;
        float innerW = w * 0.59f;
        float innerTop = h * 0.125f;
        float innerBottom = h * 0.10f;
        float titleReserve = costSize * 0.72f;
        Text title = CreateText(card, "Title", innerX + titleReserve, innerTop, Mathf.Max(48f, innerW - titleReserve), 30f,
            18, ElementTextColor(def.Element), TextAnchor.MiddleCenter, def.Name);
        title.resizeTextForBestFit = true;
        title.resizeTextMinSize = 11;
        title.resizeTextMaxSize = 18;

        string targetText = def.TargetMode == TargetMode.Boss ? "Boss" : (def.TargetMode == TargetMode.Hero ? "猫英雄" : "最低血猫");
        Text meta = CreateText(card, "Meta", innerX, innerTop + 30f, innerW, 38f, 11, UiColors.Muted,
            TextAnchor.MiddleCenter, def.Cost + "费 · " + GameDatabase.ElementName(def.Element) + "\n目标：" + targetText);
        meta.lineSpacing = 0.90f;

        float descTop = innerTop + 70f;
        float descBottom = h - innerBottom;
        Text desc = CreateText(card, "Description", innerX + 2f, descTop, innerW - 4f, descBottom - descTop, 14,
            UiColors.Text, TextAnchor.UpperLeft, def.Description);
        desc.lineSpacing = 1.05f;
    }

    private static Color ElementTextColor(ElementType element)
    {
        switch (element)
        {
            case ElementType.Fire: return new Color32(255, 154, 72, 255);
            case ElementType.Wind: return new Color32(116, 232, 192, 255);
            case ElementType.Water: return new Color32(112, 186, 255, 255);
            case ElementType.Nature: return new Color32(132, 236, 160, 255);
            default: return Color.white;
        }
    }

    private static RectTransform CreateRect(Transform parent, string name, float x, float y, float w, float h)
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

    private static RectTransform CreateEmptyRect(Transform parent, string name, float x, float y, float w, float h)
    {
        return CreateRect(parent, name, x, y, w, h);
    }

    private static RectTransform CreatePanel(Transform parent, string name, float x, float y, float w, float h,
        Color color, bool raycastTarget)
    {
        RectTransform rt = CreateRect(parent, name, x, y, w, h);
        Image image = rt.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = raycastTarget;
        return rt;
    }

    private static RectTransform CreateFullPanel(Transform parent, string name, Color color, bool raycastTarget)
    {
        var go = new GameObject(name, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Image image = go.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = raycastTarget;
        return rt;
    }

    private static Image CreateImage(Transform parent, string name, float x, float y, float w, float h,
        Sprite sprite, Color color, bool preserveAspect)
    {
        RectTransform rt = CreateRect(parent, name, x, y, w, h);
        Image image = rt.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Simple;
        image.preserveAspect = preserveAspect;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static Text CreateText(Transform parent, string name, float x, float y, float w, float h,
        int fontSize, Color color, TextAnchor alignment, string content)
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
        text.supportRichText = true;
        text.text = content;
        if (color.grayscale > 0.35f)
        {
            Shadow shadow = rt.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.72f);
            shadow.effectDistance = new Vector2(1f, -1f);
            shadow.useGraphicAlpha = true;
        }
        return text;
    }
}