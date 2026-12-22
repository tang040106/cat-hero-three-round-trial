using System;
using System.Runtime.InteropServices;
using CatHeroTrial.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CatHeroTrial.UI
{
    public partial class BattleGameController : MonoBehaviour
    {
        private BattleEngine engine;
        private Font uiFont;
        private Sprite backgroundSprite;
        private Sprite cardFrameSprite;
        private Sprite bossSprite;
        private Sprite energySprite;
        private Sprite iconFire;
        private Sprite iconWind;
        private Sprite iconWater;
        private Sprite iconPhysical;
        private Sprite iconHeal;
        private readonly Sprite[] heroSprites = new Sprite[3];
        private Canvas canvas;
        private RectTransform canvasRt;

        private int lastScreenWidth;
        private int lastScreenHeight;
        private bool portrait;

        private CardInstance selectedCard;
        private string promptMessage = "选择一张手牌开始行动";
        private bool isAnimating;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void CatHeroWebGLReady();
        [DllImport("__Internal")]
        private static extern void CatHeroWebGLState(string json);
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindObjectOfType<BattleGameController>() != null) return;
            var root = new GameObject("CatHeroBattle");
            root.AddComponent<BattleGameController>();
        }

        private void Start()
        {
            SetupCamera();
            LoadFont();
            LoadArt();
            InstantiatePrefabUi();

            engine = new BattleEngine();
            engine.StartNewGame();

            if (prefabUiInstance != null)
            {
                UpdateScreenMetrics();
                RecalculatePrefabScreenLayout();
                RefreshAll();
            }
#if UNITY_WEBGL && !UNITY_EDITOR
            CatHeroWebGLReady();
#endif
        }

        private void Update()
        {
            if (canvasRt != null && (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight))
            {
                if (!isAnimating)
                {
                    bool wantMobilePrefab = ShouldUseMobilePrefab();
                    if (wantMobilePrefab != usingMobilePrefab)
                    {
                        RebuildPrefabUi(wantMobilePrefab);
                    }
                    UpdateScreenMetrics();
                    RecalculatePrefabScreenLayout();
                    if (engine != null)
                    {
                        RefreshAll();
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.Escape) && selectedCard != null)
            {
                selectedCard = null;
                promptMessage = "已取消目标选择";
                RefreshAll();
            }
        }

        private void SetupCamera()
        {
            Camera main = Camera.main;
            if (main != null)
            {
                main.clearFlags = CameraClearFlags.SolidColor;
                main.backgroundColor = UiColors.Background;
                main.cullingMask = 0;
            }
        }

        private void LoadFont()
        {
            uiFont = Resources.Load<Font>("Fonts/NotoSansSC-VF");
            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
        }

        private void LoadArt()
        {
            backgroundSprite = Resources.Load<Sprite>("Art/bg_anime_arena");
            cardFrameSprite = Resources.Load<Sprite>("Art/card_frame_anime");
            bossSprite = Resources.Load<Sprite>("Art/boss_rat_king_anime");
            heroSprites[0] = Resources.Load<Sprite>("Art/cat_guardian_anime");
            heroSprites[1] = Resources.Load<Sprite>("Art/cat_shadow_anime");
            heroSprites[2] = Resources.Load<Sprite>("Art/cat_priest_anime");
            iconFire = Resources.Load<Sprite>("Art/icon_fire");
            iconWind = Resources.Load<Sprite>("Art/icon_wind");
            iconWater = Resources.Load<Sprite>("Art/icon_water");
            iconPhysical = Resources.Load<Sprite>("Art/icon_physical");
            iconHeal = Resources.Load<Sprite>("Art/icon_heal");
            energySprite = Resources.Load<Sprite>("Art/energy_cost_base");
        }

        private void OnBossClicked()
        {
            if (isAnimating) return;
            if (selectedCard == null)
            {
                promptMessage = "请先选择一张伤害牌，再点击 Boss";
                RefreshAll();
                return;
            }

            if (selectedCard.Definition.TargetMode != TargetMode.Boss)
            {
                promptMessage = "「" + selectedCard.Definition.Name + "」不能以 Boss 为目标";
                RefreshAll();
                return;
            }

            PlayCardWithTarget(selectedCard, -1);
        }

        private void OnHeroClicked(int heroIndex)
        {
            if (isAnimating) return;
            if (selectedCard == null)
            {
                promptMessage = "请先选择一张护盾牌，再点击猫英雄";
                RefreshAll();
                return;
            }

            if (selectedCard.Definition.TargetMode != TargetMode.Hero)
            {
                promptMessage = "「" + selectedCard.Definition.Name + "」不需要选择猫英雄";
                RefreshAll();
                return;
            }

            PlayCardWithTarget(selectedCard, heroIndex);
        }

        private void PlayCardWithTarget(CardInstance card, int targetIndex)
        {
            Vector2 origin;
            Vector2 size;
            bool hasOrigin = TryGetVisibleCardRect(card, out origin, out size);
            PlayCardWithTarget(card, targetIndex, hasOrigin, origin, size);
        }

        private void PlayCardWithTarget(CardInstance card, int targetIndex, bool hasOrigin, Vector2 origin, Vector2 size)
        {
            string message;
            bool played = engine.PlayCard(card, targetIndex, out message);
            if (!played)
            {
                promptMessage = message;
                RefreshAll();
                return;
            }

            string effectText = engine.LastEffectText;
            bool targetsEnemy = engine.LastEffectTargetsEnemy;
            selectedCard = null;
            promptMessage = message;
            RefreshAll();

            if (hasOrigin && !string.IsNullOrEmpty(effectText))
            {
                StartCoroutine(PlayCardEffectRoutine(card.Definition, origin, size, effectText, targetsEnemy));
            }
        }

        private void OnEndTurnClicked()
        {
            if (isAnimating || engine.State.Status != BattleStatus.Playing) return;
            selectedCard = null;
            engine.EndPlayerTurn();

            string enemyAttackText = engine.LastEnemyAttackText;
            string nextPrompt = engine.State.Status == BattleStatus.Playing
                ? "第 " + engine.State.Round + " 回合：选择手牌行动"
                : (engine.State.Status == BattleStatus.Victory ? "Boss 已被击败" : "三猫已全部倒下");

            if (!string.IsNullOrEmpty(enemyAttackText))
            {
                StartCoroutine(PlayEnemyAttackRoutine(enemyAttackText, nextPrompt));
            }
            else
            {
                promptMessage = nextPrompt;
                RefreshAll();
            }
        }

        private void OnPreviousPageClicked()
        {
            if (isAnimating) return;
            handPage = Math.Max(0, handPage - 1);
            RefreshAll();
        }

        private void OnNextPageClicked()
        {
            if (isAnimating) return;
            handPage++;
            RefreshAll();
        }

        private void OnRestartClicked()
        {
            if (isAnimating) return;
            engine.Restart();
            selectedCard = null;
            handPage = 0;
            promptMessage = "新的战斗开始：选择一张手牌行动";
            RefreshAll();
        }
    }
}