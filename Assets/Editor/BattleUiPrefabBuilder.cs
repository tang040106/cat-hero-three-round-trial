using System.Collections.Generic;
using System.IO;
using CatHeroTrial.Core;
using CatHeroTrial.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static class BattleUiPrefabBuilder
{
    private const string PrefabPath = "Assets/Prefabs/BattleUI.prefab";
    private static Font uiFont;

    static BattleUiPrefabBuilder()
    {
        EditorApplication.delayCall += AutoBuild;
    }

    private static void AutoBuild()
    {
        if (Application.isBatchMode) return;

        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            return;
        }

        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (existing == null)
        {
            BuildPrefab(true);
            return;
        }

        if (!SessionState.GetBool("BattleUiPrefabOpened", false))
        {
            SessionState.SetBool("BattleUiPrefabOpened", true);
            Selection.activeObject = existing;
            AssetDatabase.OpenAsset(existing);
            EditorGUIUtility.PingObject(existing);
        }
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredEditMode) return;
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        AutoBuild();
    }

    public static void BuildForCommandLine()
    {
        BuildPrefab(false);
    }

    [MenuItem("Tools/CatHero/Rebuild BattleUI Prefab")]
    public static void BuildFromMenu()
    {
        BuildPrefab(true);
    }

    public static void BuildPrefab(bool openAfterBuild)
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

        var root = new GameObject("BattleUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        scaler.referencePixelsPerUnit = 100f;

        // Background
        RectTransform background = CreateFullPanel(root.transform, "Background", UiColors.Background, false);
        if (backgroundSprite != null)
        {
            Image bgImage = background.GetComponent<Image>();
            bgImage.sprite = backgroundSprite;
            bgImage.type = Image.Type.Simple;
            bgImage.preserveAspect = false;
            bgImage.color = Color.white;
        }
        CreateFullPanel(root.transform, "BackgroundDim", UiColors.BackgroundDim, false);

        // Top bar
        RectTransform topBar = CreatePanel(root.transform, "TopBar", 8f, 8f, 1264f, 48f, UiColors.Panel, false);
        CreatePanel(topBar, "TopGoldLine", 0f, 0f, 1264f, 2f, UiColors.Accent, false);
        CreateText(topBar, "Title", 16f, 4f, 783.68f, 40f, 27, UiColors.Accent, TextAnchor.MiddleLeft, "猫咪英雄 · 三回合试炼");
        CreateText(topBar, "RoundText", 1034f, 5f, 214f, 25f, 20, UiColors.Text, TextAnchor.MiddleRight, "回合 1 / 10");
        CreateText(topBar, "SeedText", 1034f, 29f, 214f, 18f, 13, UiColors.Muted, TextAnchor.MiddleRight, "固定种子 20261217");

        // 3.8 layout constants for 1280x720
        float contentW = 1264f;
        float battleY = 64f;
        float battleH = 396f;
        float gap = contentW * 0.012f;
        float leftW = contentW * 0.30f;
        float centerW = contentW * 0.36f;
        float centerX = 8f + leftW + gap;
        float rightX = centerX + centerW + gap;
        float rightW = 8f + contentW - rightX;

        // Left ally column
        RectTransform allyColumn = CreateEmptyRect(root.transform, "AllyColumn", 8f, battleY, leftW, battleH);
        List<HeroState> heroes = GameDatabase.CreateHeroes();
        float heroGap = 6f;
        float heroH = (battleH - heroGap * 2f) / 3f;
        for (int i = 0; i < heroes.Count; i++)
        {
            HeroState hero = heroes[i];
            RectTransform heroPanel = CreatePanel(allyColumn, "Hero_" + (i + 1) + "_" + hero.Name,
                0f, i * (heroH + heroGap), leftW, heroH, UiColors.Panel, false);
            if (heroSprites[i] != null)
            {
                CreateImage(heroPanel, "Portrait", 10f, (heroH - 64f) * 0.5f, 64f, 64f,
                    heroSprites[i], Color.white, true);
            }
            else
            {
                CreatePanel(heroPanel, "PortraitPlaceholder", 10f, (heroH - 64f) * 0.5f, 64f, 64f, UiColors.PanelLight, false);
            }

            float textX = 82f;
            float textW = leftW - textX - 4f;
            CreateText(heroPanel, "Name", textX, 8f, textW, 24f, 15, UiColors.Text, TextAnchor.MiddleLeft,
                hero.Name + " · " + hero.Role);
            CreateText(heroPanel, "Hp", textX, 31f, textW, 22f, 13, UiColors.Text, TextAnchor.MiddleLeft,
                "生命 " + hero.Hp + " / " + hero.MaxHp + "   护盾 0");
            CreateText(heroPanel, "Status", textX, 53f, textW, 20f, 11, UiColors.Muted, TextAnchor.MiddleLeft, "状态正常");
            CreateText(heroPanel, "Passive", textX, 73f, textW, heroH - 77f, 11, UiColors.Muted, TextAnchor.UpperLeft,
                "被动：" + hero.PassiveText);
        }

        // Center Boss panel
        BossState boss = GameDatabase.CreateBoss();
        RectTransform bossPanel = CreatePanel(root.transform, "BossPanel", centerX, battleY, centerW, battleH, UiColors.Panel, false);
        if (bossSprite != null)
        {
            CreateImage(bossPanel, "BossPortrait", (centerW - 180f) * 0.5f, 22f, 180f, 180f,
                bossSprite, Color.white, true);
        }
        else
        {
            CreatePanel(bossPanel, "BossPortraitPlaceholder", (centerW - 180f) * 0.5f, 22f, 180f, 180f, UiColors.PanelLight, false);
        }
        CreateText(bossPanel, "BossTitle", 8f, 214f, centerW - 16f, 34f, 25, UiColors.Text, TextAnchor.MiddleCenter,
            boss.Name + " · " + GameDatabase.ElementName(boss.Element) + "属性");
        CreateText(bossPanel, "BossHp", 8f, 250f, centerW - 16f, 26f, 17, UiColors.Text, TextAnchor.MiddleCenter,
            "生命 " + boss.Hp + " / " + boss.MaxHp + "   无燃烧");
        CreateText(bossPanel, "ElementHint", 10f, 278f, centerW - 20f, 26f, 14, UiColors.Accent, TextAnchor.MiddleCenter,
            "火 → 风 1.5×   水 → 风 0.75×   Boss 为风属性");

        // Right intent + log
        float intentH = battleH - 104f - 8f;
        RectTransform intentPanel = CreatePanel(root.transform, "IntentPanel", rightX, battleY, rightW, intentH, UiColors.PanelDark, false);
        CreateText(intentPanel, "IntentHeader", 10f, 5f, rightW - 20f, 24f, 15, UiColors.Accent, TextAnchor.MiddleLeft, "Boss 意图");
        Text intentBody = CreateText(intentPanel, "BossIntent", 10f, 32f, rightW - 20f, intentH - 40f, 15, UiColors.Accent,
            TextAnchor.UpperLeft, "当前意图：普攻 20\n目标：当前生命最高的猫\n下回合：蓄力 0（重击 +50%）");
        intentBody.lineSpacing = 1.08f;

        RectTransform logPanel = CreatePanel(root.transform, "LogPanel", rightX, battleY + intentH + 8f, rightW, 104f, UiColors.PanelDark, false);
        CreateText(logPanel, "Prompt", 10f, 3f, rightW - 20f, 24f, 14, UiColors.Accent, TextAnchor.MiddleLeft, "拖拽卡牌到战场释放");
        Text logText = CreateText(logPanel, "LogText", 10f, 28f, rightW - 20f, 72f, 12, UiColors.Muted, TextAnchor.UpperLeft,
            "战斗开始：固定种子 20261217，玩家先手。\n第 1 回合：能量 3，起手 5 张。");
        logText.lineSpacing = 0.95f;

        // Bottom hand panel
        RectTransform handPanel = CreatePanel(root.transform, "HandPanel", 8f, 468f, 1264f, 244f, UiColors.Panel, false);
        CreatePanel(handPanel, "HandTopLine", 0f, 0f, 1264f, 2f, UiColors.Accent, false);

        RectTransform energyBox = CreatePanel(handPanel, "EnergyBox", 8f, 44f, 116f, 156f, UiColors.PanelLight, false);
        if (energySprite != null)
        {
            CreateImage(energyBox, "EnergyIcon", 34f, 18f, 48f, 48f, energySprite, Color.white, true);
        }
        CreateText(energyBox, "EnergyText", 6f, 72f, 104f, 34f, 17, UiColors.Accent, TextAnchor.MiddleCenter, "能量 3 / 3");

        RectTransform endTurn = CreatePanel(handPanel, "EndTurnButton", 1138f, 60f, 118f, 124f, UiColors.Danger, false);
        CreateText(endTurn, "Label", 0f, 0f, 118f, 124f, 18, Color.white, TextAnchor.MiddleCenter, "结束回合");

        RectTransform handCards = CreateEmptyRect(handPanel, "HandCards", 132f, 4f, 1000f, 236f);
        CardDefinition[] sampleCards =
        {
            GameDatabase.Slash, GameDatabase.Slash, GameDatabase.HealingPurr, GameDatabase.Slash, GameDatabase.FlameClaw
        };
        float cardW = 177f;
        float cardH = 236f;
        float cardGap = 8f;
        float cardsTotalW = cardW * sampleCards.Length + cardGap * (sampleCards.Length - 1);
        float cardStartX = (1000f - cardsTotalW) * 0.5f;
        for (int i = 0; i < sampleCards.Length; i++)
        {
            CreateSampleCard(handCards, sampleCards[i], "Card_" + (i + 1) + "_" + sampleCards[i].Name,
                cardStartX + i * (cardW + cardGap), 0f, cardW, cardH, energySprite, cardFrameSprite);
        }

        // Result overlay (inactive by default)
        RectTransform overlay = CreateFullPanel(root.transform, "ResultOverlay", new Color(0.02f, 0.015f, 0.01f, 0.82f), true);
        RectTransform resultPanel = CreatePanel(overlay, "ResultPanel", 330f, 195f, 620f, 330f, UiColors.Panel, false);
        Outline resultOutline = resultPanel.gameObject.AddComponent<Outline>();
        resultOutline.effectColor = UiColors.Accent;
        resultOutline.effectDistance = new Vector2(2f, -2f);
        CreateText(resultPanel, "ResultTitle", 20f, 24f, 580f, 52f, 36, UiColors.Accent, TextAnchor.MiddleCenter, "试炼胜利");
        CreateText(resultPanel, "ResultStats", 36f, 88f, 548f, 150f, 21, UiColors.Text, TextAnchor.UpperCenter,
            "回合数：1 / 10\n剩余血量：200 / 200\n造成伤害：0\n承受伤害：0\n最终结果：胜利");
        RectTransform restart = CreatePanel(resultPanel, "RestartButton", 200f, 262f, 220f, 44f, UiColors.Accent, false);
        CreateText(restart, "Label", 0f, 0f, 220f, 44f, 19, UiColors.Background, TextAnchor.MiddleCenter, "重开一局");
        overlay.gameObject.SetActive(false);

        Directory.CreateDirectory("Assets/Prefabs");
        if (File.Exists(PrefabPath)) AssetDatabase.DeleteAsset(PrefabPath);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (openAfterBuild && prefab != null)
        {
            Selection.activeObject = prefab;
            AssetDatabase.OpenAsset(prefab);
            EditorGUIUtility.PingObject(prefab);
        }

        Debug.Log("BATTLE_UI_PREFAB_BUILT=" + PrefabPath);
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
            20, ElementTextColor(def.Element), TextAnchor.MiddleCenter, def.Name);
        title.resizeTextForBestFit = true;
        title.resizeTextMinSize = 12;
        title.resizeTextMaxSize = 20;

        string targetText = def.TargetMode == TargetMode.Boss ? "Boss" : (def.TargetMode == TargetMode.Hero ? "猫英雄" : "最低血猫");
        Text meta = CreateText(card, "Meta", innerX, innerTop + 30f, innerW, 38f, 12, UiColors.Muted, TextAnchor.MiddleCenter,
            def.Cost + "费 · " + GameDatabase.ElementName(def.Element) + "\n目标：" + targetText);
        meta.lineSpacing = 0.90f;

        float descTop = innerTop + 70f;
        float descBottom = h - innerBottom;
        Text desc = CreateText(card, "Description", innerX + 2f, descTop, innerW - 4f, descBottom - descTop, 15, UiColors.Text,
            TextAnchor.UpperLeft, def.Description);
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

    private static RectTransform CreatePanel(Transform parent, string name, float x, float y, float w, float h, Color color, bool raycastTarget)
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

    private static Image CreateImage(Transform parent, string name, float x, float y, float w, float h, Sprite sprite, Color color, bool preserveAspect)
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

    private static Text CreateText(Transform parent, string name, float x, float y, float w, float h, int fontSize, Color color, TextAnchor alignment, string content)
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