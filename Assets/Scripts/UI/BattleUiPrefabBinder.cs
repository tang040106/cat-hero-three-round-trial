using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CatHeroTrial.UI
{
    public partial class BattleGameController
    {
        private sealed class CardSlotView
        {
            public RectTransform Rect;
            public Image RootImage;
            public Image FrameImage;
            public Image CostBaseImage;
            public Text CostText;
            public Text TitleText;
            public Text MetaText;
            public Text DescriptionText;
            public CanvasGroup Group;
            public CardDragHandler DragHandler;
            public Vector2 OriginalAnchoredPosition;
            public Vector2 OriginalSizeDelta;
            public Vector3 OriginalLocalScale;
            public bool IsPrefabSlot;
        }

        private readonly List<CardSlotView> cardSlotViews = new List<CardSlotView>();
        private readonly List<CardSlotView> prefabCardSlotViews = new List<CardSlotView>();
        private RectTransform allyColumnRect;
        private RectTransform intentPanelRect;
        private RectTransform logPanelRect;
        private RectTransform handPanelRect;
        private Text emptyHandText;
        private GameObject prefabUiInstance;
        private BattleUiPrefabReference prefabReference;
        private bool usingMobilePrefab;

        private void InstantiatePrefabUi()
        {
            prefabReference = Resources.Load<BattleUiPrefabReference>("BattleUiPrefabReference");
            if (prefabReference == null || prefabReference.prefab == null)
            {
                Debug.LogError("BattleUiPrefabReference asset is missing or has no prefab. Runtime layout generation has been disabled.");
                return;
            }
            CreatePrefabUiInstance(ShouldUseMobilePrefab());
        }

        private void CreatePrefabUiInstance(bool useMobilePrefab)
        {
            if (prefabReference == null || prefabReference.prefab == null) return;
            usingMobilePrefab = useMobilePrefab && prefabReference.mobilePrefab != null;
            GameObject selectedPrefab = usingMobilePrefab ? prefabReference.mobilePrefab : prefabReference.prefab;
            prefabUiInstance = Instantiate(selectedPrefab, transform, false);
            prefabUiInstance.name = "BattleUI";

            canvas = prefabUiInstance.GetComponent<Canvas>();
            canvasRt = prefabUiInstance.GetComponent<RectTransform>();
            if (canvas == null || canvasRt == null)
            {
                Debug.LogError("BattleUI prefab is missing Canvas or RectTransform.");
                return;
            }

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            EnsureEventSystem();
            BindPrefabUi();
            CreateTransientAnimationLayer();
            Canvas.ForceUpdateCanvases();
        }

        private void RebuildPrefabUi(bool useMobilePrefab)
        {
            if (prefabUiInstance != null)
            {
                prefabUiInstance.SetActive(false);
                Destroy(prefabUiInstance);
                prefabUiInstance = null;
            }
            CreatePrefabUiInstance(useMobilePrefab);
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            if (FindObjectOfType<EventSystem>() != null) return;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        private void BindPrefabUi()
        {
            Transform root = prefabUiInstance.transform;
            previousPageButton = null;
            nextPageButton = null;
            handPageText = null;
            emptyHandText = null;

            roundText = RequireComponent<Text>(root, "RoundText");
            seedText = RequireComponent<Text>(root, "SeedText");
            bossTitleText = RequireComponent<Text>(root, "BossTitle");
            bossHpText = RequireComponent<Text>(root, "BossHp");
            bossIntentText = RequireComponent<Text>(root, "BossIntent");
            elementHintText = RequireComponent<Text>(root, "ElementHint");
            energyText = RequireComponent<Text>(root, "EnergyText");
            promptText = RequireComponent<Text>(root, "Prompt");
            logText = RequireComponent<Text>(root, "LogText");
            resultTitleText = RequireComponent<Text>(root, "ResultTitle");
            resultStatsText = RequireComponent<Text>(root, "ResultStats");

            bossPanelImage = RequireComponent<Image>(root, "BossPanel");
            bossPanelBaseColor = bossPanelImage.color;
            bossOutline = AddHighlightOutline(bossPanelImage.gameObject);
            EnsureButton(bossPanelImage.gameObject, bossPanelImage, OnBossClicked);

            Transform allyColumn = RequireTransform(root, "AllyColumn");
            allyColumnRect = allyColumn as RectTransform;
            intentPanelRect = RequireComponent<RectTransform>(root, "IntentPanel");
            logPanelRect = RequireComponent<RectTransform>(root, "LogPanel");
            handPanelRect = RequireComponent<RectTransform>(root, "HandPanel");
            handCardsRoot = RequireComponent<RectTransform>(root, "HandCards");

            heroWidgets = new HeroWidget[3];
            for (int i = 0; i < heroWidgets.Length; i++)
            {
                Transform heroTransform = RequireTransformByPrefix(allyColumn, "Hero_" + (i + 1) + "_");
                Image heroPanel = heroTransform.GetComponent<Image>();
                if (heroPanel == null)
                {
                    throw new InvalidOperationException("BattleUI prefab hero is missing Image: " + heroTransform.name);
                }

                int heroIndex = i;
                var widget = new HeroWidget
                {
                    Panel = heroPanel,
                    Portrait = RequireChildComponent<Image>(heroTransform, "Portrait"),
                    Outline = AddHighlightOutline(heroTransform.gameObject),
                    Button = EnsureButton(heroTransform.gameObject, heroPanel, delegate { OnHeroClicked(heroIndex); }),
                    NameText = RequireChildComponent<Text>(heroTransform, "Name"),
                    HpText = RequireChildComponent<Text>(heroTransform, "Hp"),
                    StatusText = RequireChildComponent<Text>(heroTransform, "Status"),
                    PassiveText = RequireChildComponent<Text>(heroTransform, "Passive"),
                    PanelBaseColor = heroPanel.color
                };
                heroWidgets[i] = widget;
            }

            Transform endTurnTransform = RequireTransform(root, "EndTurnButton");
            Image endTurnImage = endTurnTransform.GetComponent<Image>();
            endTurnButton = EnsureButton(endTurnTransform.gameObject, endTurnImage, OnEndTurnClicked);

            Transform restartTransform = RequireTransform(root, "RestartButton");
            Image restartImage = restartTransform.GetComponent<Image>();
            restartButton = EnsureButton(restartTransform.gameObject, restartImage, OnRestartClicked);

            Transform previousPageTransform = FindDescendant(root, "PrevPage");
            if (previousPageTransform != null)
            {
                Image previousPageImage = previousPageTransform.GetComponent<Image>();
                previousPageButton = EnsureButton(previousPageTransform.gameObject, previousPageImage, OnPreviousPageClicked);
            }

            Transform nextPageTransform = FindDescendant(root, "NextPage");
            if (nextPageTransform != null)
            {
                Image nextPageImage = nextPageTransform.GetComponent<Image>();
                nextPageButton = EnsureButton(nextPageTransform.gameObject, nextPageImage, OnNextPageClicked);
            }

            Transform pageTextTransform = FindDescendant(root, "PageText");
            if (pageTextTransform != null) handPageText = pageTextTransform.GetComponent<Text>();

            resultOverlay = RequireTransform(root, "ResultOverlay").gameObject;

            CollectPrefabCardSlots();
        }

        private void CollectPrefabCardSlots()
        {
            cardSlotViews.Clear();
            prefabCardSlotViews.Clear();
            for (int i = 0; i < handCardsRoot.childCount; i++)
            {
                Transform child = handCardsRoot.GetChild(i);
                if (!child.name.StartsWith("Card_", StringComparison.Ordinal)) continue;
                RectTransform cardRect = child as RectTransform;
                if (cardRect == null) continue;
                CardSlotView slot = BuildCardSlotView(cardRect, true);
                prefabCardSlotViews.Add(slot);
                cardSlotViews.Add(slot);
            }

            if (prefabCardSlotViews.Count == 0)
            {
                throw new InvalidOperationException("BattleUI prefab HandCards must contain at least one Card_ slot.");
            }
        }

        private CardSlotView BuildCardSlotView(RectTransform cardRect, bool isPrefabSlot)
        {
            var slot = new CardSlotView
            {
                Rect = cardRect,
                RootImage = cardRect.GetComponent<Image>(),
                FrameImage = FindChildComponent<Image>(cardRect, "Frame"),
                CostBaseImage = FindChildComponent<Image>(cardRect, "CostBase"),
                CostText = FindChildComponent<Text>(cardRect, "CostText"),
                TitleText = FindChildComponent<Text>(cardRect, "Title"),
                MetaText = FindChildComponent<Text>(cardRect, "Meta"),
                DescriptionText = FindChildComponent<Text>(cardRect, "Description"),
                Group = cardRect.GetComponent<CanvasGroup>(),
                DragHandler = cardRect.GetComponent<CardDragHandler>(),
                OriginalAnchoredPosition = cardRect.anchoredPosition,
                OriginalSizeDelta = cardRect.sizeDelta,
                OriginalLocalScale = cardRect.localScale,
                IsPrefabSlot = isPrefabSlot
            };

            if (slot.RootImage == null) slot.RootImage = cardRect.gameObject.AddComponent<Image>();
            slot.RootImage.raycastTarget = true;
            if (slot.Group == null) slot.Group = cardRect.gameObject.AddComponent<CanvasGroup>();
            if (slot.DragHandler == null) slot.DragHandler = cardRect.gameObject.AddComponent<CardDragHandler>();
            return slot;
        }

        private void CreateTransientAnimationLayer()
        {
            var animationObject = new GameObject("AnimationLayer", typeof(RectTransform));
            RectTransform rt = animationObject.GetComponent<RectTransform>();
            rt.SetParent(canvasRt, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.SetAsLastSibling();
            animationLayer = rt;

            if (resultOverlay != null)
            {
                resultOverlay.transform.SetAsLastSibling();
            }
        }

        private static bool ShouldUseMobilePrefab()
        {
            return Screen.width < 720 || Screen.height > Screen.width * 1.15f;
        }

        private void UpdateScreenMetrics()
        {
            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;
            portrait = ShouldUseMobilePrefab();
        }

        private void RecalculatePrefabScreenLayout()
        {
            if (animationLayer == null || handPanelRect == null || bossPanelImage == null) return;

            handDropRect = GetCssRect(handPanelRect);

            Rect battle = GetCssRect(bossPanelImage.rectTransform);
            if (allyColumnRect != null) battle = UnionRect(battle, GetCssRect(allyColumnRect));
            if (intentPanelRect != null) battle = UnionRect(battle, GetCssRect(intentPanelRect));
            if (logPanelRect != null) battle = UnionRect(battle, GetCssRect(logPanelRect));
            battleDropRect = battle;

            for (int i = 0; i < heroWidgets.Length && i < heroDropRects.Length; i++)
            {
                heroDropRects[i] = GetCssRect(heroWidgets[i].Panel.rectTransform);
            }

            battleCenterCss = GetAnimationPoint(bossPanelImage.rectTransform, new Vector2(0.5f, 0.5f));
            allyEffectCss = allyColumnRect != null
                ? GetAnimationPoint(allyColumnRect, new Vector2(0.72f, 0.5f))
                : battleCenterCss;
            enemyEffectCss = GetAnimationPoint(bossPanelImage.rectTransform, new Vector2(0.20f, 0.5f));
        }

        private Rect GetCssRect(RectTransform rectTransform)
        {
            var corners = new Vector3[4];
            rectTransform.GetWorldCorners(corners);
            float minX = float.MaxValue;
            float minY = float.MaxValue;
            float maxX = float.MinValue;
            float maxY = float.MinValue;

            for (int i = 0; i < corners.Length; i++)
            {
                Vector2 screen = RectTransformUtility.WorldToScreenPoint(null, corners[i]);
                float cssX = screen.x;
                float cssY = Screen.height - screen.y;
                minX = Mathf.Min(minX, cssX);
                maxX = Mathf.Max(maxX, cssX);
                minY = Mathf.Min(minY, cssY);
                maxY = Mathf.Max(maxY, cssY);
            }

            return Rect.MinMaxRect(minX, minY, maxX, maxY);
        }

        private static Rect UnionRect(Rect a, Rect b)
        {
            return Rect.MinMaxRect(
                Mathf.Min(a.xMin, b.xMin),
                Mathf.Min(a.yMin, b.yMin),
                Mathf.Max(a.xMax, b.xMax),
                Mathf.Max(a.yMax, b.yMax));
        }

        private Vector2 GetAnimationPoint(RectTransform rectTransform, Vector2 normalized)
        {
            Vector3 localPoint = new Vector3(
                Mathf.Lerp(rectTransform.rect.xMin, rectTransform.rect.xMax, normalized.x),
                Mathf.Lerp(rectTransform.rect.yMin, rectTransform.rect.yMax, normalized.y),
                0f);
            Vector3 worldPoint = rectTransform.TransformPoint(localPoint);
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, worldPoint);
            return ScreenPointToAnimationTopDown(screenPoint);
        }

        private Vector2 GetAnimationCenter(RectTransform rectTransform)
        {
            Vector3 worldPoint = rectTransform.TransformPoint(rectTransform.rect.center);
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, worldPoint);
            return ScreenPointToAnimationTopDown(screenPoint);
        }

        private Vector2 ScreenCssToAnimationPoint(Vector2 cssPoint)
        {
            return ScreenPointToAnimationTopDown(new Vector2(cssPoint.x, Screen.height - cssPoint.y));
        }

        private Vector2 ScreenPointToAnimationTopDown(Vector2 screenPoint)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(animationLayer, screenPoint, null, out localPoint);
            return new Vector2(
                localPoint.x - animationLayer.rect.xMin,
                animationLayer.rect.yMax - localPoint.y);
        }

        private static Vector2 GetAnimationSize(RectTransform rectTransform)
        {
            return new Vector2(
                rectTransform.rect.width * rectTransform.localScale.x,
                rectTransform.rect.height * rectTransform.localScale.y);
        }

        private static Outline AddHighlightOutline(GameObject target)
        {
            Outline outline = target.AddComponent<Outline>();
            outline.effectColor = UiColors.AccentHi;
            outline.effectDistance = new Vector2(2f, -2f);
            outline.useGraphicAlpha = true;
            outline.enabled = false;
            return outline;
        }

        private Button EnsureButton(GameObject target, Graphic targetGraphic, UnityAction action)
        {
            if (targetGraphic != null) targetGraphic.raycastTarget = true;

            Button button = target.GetComponent<Button>();
            if (button == null) button = target.AddComponent<Button>();
            button.targetGraphic = targetGraphic;
            button.transition = Selectable.Transition.ColorTint;

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.95f, 0.82f, 0.90f);
            colors.pressedColor = new Color(0.82f, 0.72f, 0.52f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.52f, 0.52f, 0.52f, 1f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            Navigation navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
            return button;
        }

        private static Transform RequireTransform(Transform root, string name)
        {
            Transform found = FindDescendant(root, name);
            if (found == null)
            {
                throw new InvalidOperationException("BattleUI prefab is missing node: " + name);
            }
            return found;
        }

        private static Transform RequireTransformByPrefix(Transform root, string prefix)
        {
            Transform found = FindDescendantByPrefix(root, prefix);
            if (found == null)
            {
                throw new InvalidOperationException("BattleUI prefab is missing node starting with: " + prefix);
            }
            return found;
        }

        private static T RequireComponent<T>(Transform root, string name) where T : Component
        {
            Transform found = RequireTransform(root, name);
            T component = found.GetComponent<T>();
            if (component == null)
            {
                throw new InvalidOperationException("BattleUI prefab node " + name + " is missing component " + typeof(T).Name);
            }
            return component;
        }

        private static T RequireChildComponent<T>(Transform parent, string name) where T : Component
        {
            T component = FindChildComponent<T>(parent, name);
            if (component == null)
            {
                throw new InvalidOperationException("BattleUI prefab node " + parent.name + " is missing child component " + name);
            }
            return component;
        }

        private static T FindChildComponent<T>(Transform parent, string name) where T : Component
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child.name == name) return child.GetComponent<T>();
            }
            return null;
        }

        private static Transform FindDescendant(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform result = FindDescendant(root.GetChild(i), name);
                if (result != null) return result;
            }
            return null;
        }

        private static Transform FindDescendantByPrefix(Transform root, string prefix)
        {
            if (root.name.StartsWith(prefix, StringComparison.Ordinal)) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform result = FindDescendantByPrefix(root.GetChild(i), prefix);
                if (result != null) return result;
            }
            return null;
        }
    }
}