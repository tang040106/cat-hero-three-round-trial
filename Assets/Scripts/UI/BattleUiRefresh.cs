using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using CatHeroTrial.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CatHeroTrial.UI
{
    public partial class BattleGameController
    {
        private readonly List<CardInstance> visibleCards = new List<CardInstance>();
        private readonly List<Vector2> visibleCardCenters = new List<Vector2>();
        private readonly List<Vector2> visibleCardAnimationCenters = new List<Vector2>();
        private readonly List<Vector2> visibleCardSizes = new List<Vector2>();
        private readonly List<CanvasGroup> visibleCardGroups = new List<CanvasGroup>();

        private void RefreshAll()
        {
            BattleState state = engine.State;
            if (state == null) return;

            roundText.text = "回合 " + state.Round + " / " + state.MaxRounds;
            seedText.text = "固定种子 " + state.Seed;

            BossIntent intent = engine.GetCurrentIntent();
            bossTitleText.text = state.Boss.Name + " · " + GameDatabase.ElementName(state.Boss.Element) + "属性";
            bossHpText.text = "生命 " + state.Boss.Hp + " / " + state.Boss.MaxHp +
                              (state.Boss.IsBurning
                                  ? "   燃烧 " + state.Boss.BurnTurns + " 回合（每回合 " + state.Boss.BurnDamage + "）"
                                  : "   无燃烧");
            elementHintText.text = portrait
                ? "火克风 1.5× · 水逆风 0.75×"
                : "火 → 风 1.5×   水 → 风 0.75×   Boss 为风属性";

            string damageText = intent.Damage > 0 ? " " + intent.Damage : " 0";
            bossIntentText.text = "当前意图：" + intent.Name + damageText + "\n" +
                                  "目标：" + intent.TargetDescription + "\n" +
                                  intent.NextHint;

            bool bossTargeted = selectedCard != null && selectedCard.Definition.TargetMode == TargetMode.Boss;
            bossOutline.enabled = bossTargeted;
            bossPanelImage.color = bossTargeted ? new Color32(76, 59, 29, 255) : bossPanelBaseColor;

            for (int i = 0; i < heroWidgets.Length; i++)
            {
                HeroWidget widget = heroWidgets[i];
                HeroState hero = state.Heroes[i];
                widget.NameText.text = hero.Name + " · " + hero.Role;
                if (hero.IsAlive)
                {
                    widget.HpText.text = "生命 " + hero.Hp + " / " + hero.MaxHp + "   护盾 " + hero.Shield;
                    widget.StatusText.text = hero.BurnTurns > 0
                        ? "燃烧 " + hero.BurnTurns + " 回合（每回合 " + hero.BurnDamage + "）"
                        : "状态正常";
                    widget.PassiveText.text = "被动：" + hero.PassiveText;
                    widget.NameText.color = UiColors.Text;
                    widget.HpText.color = UiColors.Text;
                    widget.StatusText.color = hero.BurnTurns > 0 ? UiColors.Danger : UiColors.Muted;
                    widget.PassiveText.color = UiColors.Muted;
                    widget.Panel.color = widget.PanelBaseColor;
                }
                else
                {
                    widget.HpText.text = "生命 0 / " + hero.MaxHp;
                    widget.StatusText.text = "已倒下";
                    widget.PassiveText.text = "无法继续行动";
                    widget.NameText.color = UiColors.Muted;
                    widget.HpText.color = UiColors.Muted;
                    widget.StatusText.color = UiColors.Danger;
                    widget.PassiveText.color = UiColors.Muted;
                    widget.Panel.color = UiColors.PanelDark;
                }

                bool heroTargeted = selectedCard != null &&
                                    selectedCard.Definition.TargetMode == TargetMode.Hero &&
                                    hero.IsAlive;
                widget.Outline.enabled = heroTargeted;
                if (heroTargeted)
                {
                    widget.Panel.color = new Color32(76, 59, 29, 255);
                }
            }

            energyText.text = portrait
                ? state.Energy + "/" + state.MaxEnergy
                : "能量 " + state.Energy + " / " + state.MaxEnergy;
            promptText.text = promptMessage;
            promptText.color = selectedCard != null ? UiColors.Accent : UiColors.Muted;
            endTurnButton.interactable = state.Status == BattleStatus.Playing;

            string logContent = string.Empty;
            int logStart = Math.Max(0, state.Log.Count - 5);
            if (state.Log.Count > 0)
            {
                logContent = string.Join("\n", state.Log.GetRange(logStart, state.Log.Count - logStart).ToArray());
            }
            logText.text = logContent;

            RefreshHandCards(state);
            RefreshResult(state);
#if UNITY_WEBGL && !UNITY_EDITOR
            PublishBrowserState(state);
#endif
        }

        private void RefreshHandCards(BattleState state)
        {
            visibleCards.Clear();
            visibleCardCenters.Clear();
            visibleCardAnimationCenters.Clear();
            visibleCardSizes.Clear();
            visibleCardGroups.Clear();

            bool paged = previousPageButton != null && nextPageButton != null && prefabCardSlotViews.Count > 1;
            int handStart = 0;
            int visibleCount;

            if (paged)
            {
                int perPage = Mathf.Max(1, prefabCardSlotViews.Count);
                int pageCount = Mathf.Max(1, (state.Hand.Count + perPage - 1) / perPage);
                handPage = Mathf.Clamp(handPage, 0, pageCount - 1);
                handStart = handPage * perPage;
                visibleCount = Mathf.Min(perPage, Mathf.Max(0, state.Hand.Count - handStart));
                if (handPageText != null) handPageText.text = (handPage + 1) + "/" + pageCount;
                previousPageButton.interactable = handPage > 0;
                nextPageButton.interactable = handPage < pageCount - 1;
                RestorePrefabCardSlots();
            }
            else
            {
                visibleCount = Mathf.Min(state.Hand.Count, GameDatabase.MaxHandSize);
                EnsureCardSlotCapacity(visibleCount);
                RestorePrefabCardSlots();
                if (visibleCount > prefabCardSlotViews.Count)
                {
                    ApplyCompactHandLayout(visibleCount);
                }
            }

            for (int i = 0; i < cardSlotViews.Count; i++)
            {
                CardSlotView slot = cardSlotViews[i];
                if (i >= visibleCount)
                {
                    slot.Rect.gameObject.SetActive(false);
                    continue;
                }

                slot.Rect.gameObject.SetActive(true);
                CardInstance card = state.Hand[handStart + i];
                UpdateCardSlot(slot, card);
                visibleCards.Add(card);
                visibleCardCenters.Add(GetCssCenter(slot.Rect));
                visibleCardAnimationCenters.Add(GetAnimationCenter(slot.Rect));
                visibleCardSizes.Add(GetAnimationSize(slot.Rect));
                visibleCardGroups.Add(slot.Group);
            }

            UpdateEmptyHandText(visibleCount == 0, state);
        }

        private void EnsureCardSlotCapacity(int capacity)
        {
            if (capacity <= prefabCardSlotViews.Count) return;

            CardSlotView template = prefabCardSlotViews[prefabCardSlotViews.Count - 1];
            while (cardSlotViews.Count < capacity)
            {
                RectTransform clone = Instantiate(template.Rect, handCardsRoot, false);
                clone.name = "Card_DynamicSlot_" + (cardSlotViews.Count + 1);
                CardSlotView slot = BuildCardSlotView(clone, false);
                slot.OriginalAnchoredPosition = template.OriginalAnchoredPosition;
                slot.OriginalSizeDelta = template.OriginalSizeDelta;
                slot.OriginalLocalScale = template.OriginalLocalScale;
                cardSlotViews.Add(slot);
            }
        }

        private void RestorePrefabCardSlots()
        {
            for (int i = 0; i < prefabCardSlotViews.Count; i++)
            {
                CardSlotView slot = prefabCardSlotViews[i];
                slot.Rect.anchoredPosition = slot.OriginalAnchoredPosition;
                slot.Rect.sizeDelta = slot.OriginalSizeDelta;
                slot.Rect.localScale = slot.OriginalLocalScale;
            }
        }

        private void ApplyCompactHandLayout(int visibleCount)
        {
            if (cardSlotViews.Count < visibleCount || prefabCardSlotViews.Count == 0) return;

            float areaW = handCardsRoot.rect.width;
            float areaH = handCardsRoot.rect.height;
            if (areaW <= 0f || areaH <= 0f) return;

            CardSlotView template = prefabCardSlotViews[0];
            float baseW = template.Rect.rect.width;
            float baseH = template.Rect.rect.height;
            float gap = 8f;
            float scale = Mathf.Min(1f, (areaW - gap * (visibleCount - 1)) / Mathf.Max(1f, baseW * visibleCount));
            scale = Mathf.Max(0.5f, scale);

            float cardW = baseW * scale;
            float cardH = baseH * scale;
            float totalW = cardW * visibleCount + gap * (visibleCount - 1);
            float startX = Mathf.Max(0f, (areaW - totalW) * 0.5f);
            float y = Mathf.Max(0f, (areaH - cardH) * 0.5f);

            for (int i = 0; i < visibleCount; i++)
            {
                CardSlotView slot = cardSlotViews[i];
                slot.Rect.localScale = new Vector3(scale, scale, slot.OriginalLocalScale.z);
                slot.Rect.anchoredPosition = new Vector2(startX + i * (cardW + gap), -y);
            }
        }

        private void UpdateCardSlot(CardSlotView slot, CardInstance card)
        {
            CardDefinition definition = card.Definition;
            string reason;
            bool affordable = engine.CanPlayCard(card, out reason);

            slot.RootImage.raycastTarget = true;
            slot.RootImage.color = cardFrameSprite != null ? new Color(0f, 0f, 0f, 0f) : UiColors.PanelDark;
            slot.Group.alpha = 1f;
            slot.Group.blocksRaycasts = true;
            slot.Group.interactable = true;
            slot.DragHandler.Controller = this;
            slot.DragHandler.Card = card;

            if (slot.FrameImage != null)
            {
                slot.FrameImage.color = affordable ? Color.white : new Color(0.58f, 0.60f, 0.68f, 1f);
            }

            if (slot.CostText != null)
            {
                slot.CostText.text = definition.Cost.ToString(CultureInfo.InvariantCulture);
            }

            if (slot.TitleText != null)
            {
                slot.TitleText.text = definition.Name;
                slot.TitleText.color = ElementTextColor(definition.Element);
            }

            string targetText = definition.TargetMode == TargetMode.Boss
                ? "Boss"
                : (definition.TargetMode == TargetMode.Hero ? "猫英雄" : "最低血猫");
            if (slot.MetaText != null)
            {
                slot.MetaText.text = definition.Cost + "费 · " + GameDatabase.ElementName(definition.Element) + "\n目标：" + targetText;
                slot.MetaText.color = affordable ? UiColors.Muted : new Color32(150, 160, 190, 255);
            }

            if (slot.DescriptionText != null)
            {
                slot.DescriptionText.text = definition.Description;
                slot.DescriptionText.color = affordable ? UiColors.Text : UiColors.Muted;
            }
        }

        private void UpdateEmptyHandText(bool isEmpty, BattleState state)
        {
            if (!isEmpty)
            {
                if (emptyHandText != null) emptyHandText.gameObject.SetActive(false);
                return;
            }

            if (emptyHandText == null)
            {
                emptyHandText = CreateText(handCardsRoot, "EmptyHand", 0f, 0f,
                    handCardsRoot.rect.width, handCardsRoot.rect.height,
                    18, UiColors.Muted, TextAnchor.MiddleCenter, false);
            }

            RectTransform rect = emptyHandText.rectTransform;
            rect.sizeDelta = new Vector2(handCardsRoot.rect.width, handCardsRoot.rect.height);
            emptyHandText.gameObject.SetActive(true);
            emptyHandText.text = state.Status == BattleStatus.Playing ? "没有手牌" : "战斗已结束";
        }

        private void RefreshResult(BattleState state)
        {
            bool ended = state.Status != BattleStatus.Playing;
            resultOverlay.SetActive(ended);
            if (!ended) return;

            if (state.Status == BattleStatus.Victory)
            {
                resultTitleText.text = "试炼胜利";
                resultTitleText.color = UiColors.Good;
            }
            else if (state.DefeatReason == DefeatReason.RoundLimit)
            {
                resultTitleText.text = "回合耗尽";
                resultTitleText.color = UiColors.Danger;
            }
            else
            {
                resultTitleText.text = "英雄全灭";
                resultTitleText.color = UiColors.Danger;
            }

            string resultText = state.Status == BattleStatus.Victory ? "胜利" : "失败";
            resultStatsText.text =
                "回合数：" + state.Round + " / " + state.MaxRounds + "\n" +
                "剩余血量：" + engine.RemainingHeroHp() + " / 200\n" +
                "造成伤害：" + state.TotalDamageDealt + "\n" +
                "承受伤害：" + state.TotalDamageTaken + "\n" +
                "最终结果：" + resultText;
        }

        private void PublishBrowserState(BattleState state)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            CatHeroWebGLState(BuildBrowserStateJson(state));
#endif
        }

        private string BuildBrowserStateJson(BattleState state)
        {
            Vector2 bossCenter = GetCssCenter(bossPanelImage.rectTransform);
            Vector2 endTurnCenter = GetCssCenter(endTurnButton.transform as RectTransform);
            var sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"round\":").Append(state.Round);
            sb.Append(",\"maxRounds\":").Append(state.MaxRounds);
            sb.Append(",\"energy\":").Append(state.Energy);
            sb.Append(",\"handCount\":").Append(state.Hand.Count);
            sb.Append(",\"bossHp\":").Append(state.Boss.Hp);
            sb.Append(",\"bossMaxHp\":").Append(state.Boss.MaxHp);
            sb.Append(",\"status\":\"").Append(state.Status.ToString()).Append("\"");
            sb.Append(",\"prompt\":\"").Append(EscapeJson(promptMessage)).Append("\"");
            sb.Append(",\"lastEnemyAttack\":\"").Append(EscapeJson(engine.LastEnemyAttackText)).Append("\"");
            BossIntent intent = engine.GetCurrentIntent();
            sb.Append(",\"intentName\":\"").Append(EscapeJson(intent.Name)).Append("\"");
            sb.Append(",\"intentTarget\":\"").Append(EscapeJson(intent.TargetDescription)).Append("\"");
            sb.Append(",\"heroes\":[");
            for (int i = 0; i < state.Heroes.Count; i++)
            {
                if (i > 0) sb.Append(",");
                HeroState hero = state.Heroes[i];
                sb.Append("{\"name\":\"").Append(EscapeJson(hero.Name)).Append("\"");
                sb.Append(",\"hp\":").Append(hero.Hp);
                sb.Append(",\"maxHp\":").Append(hero.MaxHp);
                sb.Append(",\"shield\":").Append(hero.Shield).Append("}");
            }
            sb.Append("]");
            sb.Append(",\"bossX\":").Append(Math.Round(bossCenter.x).ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"bossY\":").Append(Math.Round(bossCenter.y).ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"endTurnX\":").Append(Math.Round(endTurnCenter.x).ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"endTurnY\":").Append(Math.Round(endTurnCenter.y).ToString(CultureInfo.InvariantCulture));
            sb.Append(",\"cards\":[");
            for (int i = 0; i < visibleCards.Count && i < visibleCardCenters.Count; i++)
            {
                if (i > 0) sb.Append(",");
                CardInstance card = visibleCards[i];
                Vector2 center = visibleCardCenters[i];
                sb.Append("{\"id\":\"").Append(card.Definition.Id).Append("\"");
                sb.Append(",\"name\":\"").Append(EscapeJson(card.Definition.Name)).Append("\"");
                sb.Append(",\"cost\":").Append(card.Definition.Cost);
                sb.Append(",\"target\":\"").Append(card.Definition.TargetMode.ToString()).Append("\"");
                sb.Append(",\"x\":").Append(Math.Round(center.x).ToString(CultureInfo.InvariantCulture));
                sb.Append(",\"y\":").Append(Math.Round(center.y).ToString(CultureInfo.InvariantCulture));
                sb.Append("}");
            }
            sb.Append("]}");
            return sb.ToString();
        }

        private bool TryGetVisibleCardRect(CardInstance card, out Vector2 center, out Vector2 size)
        {
            for (int i = 0; i < visibleCards.Count; i++)
            {
                if (visibleCards[i].InstanceId == card.InstanceId &&
                    i < visibleCardAnimationCenters.Count &&
                    i < visibleCardSizes.Count)
                {
                    center = visibleCardAnimationCenters[i];
                    size = visibleCardSizes[i];
                    return true;
                }
            }
            center = Vector2.zero;
            size = new Vector2(140f, 186f);
            return false;
        }

        private Vector2 GetCssCenter(RectTransform rectTransform)
        {
            Vector3 worldPoint = rectTransform.TransformPoint(rectTransform.rect.center);
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, worldPoint);
            return new Vector2(screenPoint.x, Screen.height - screenPoint.y);
        }

        private Color ElementTextColor(ElementType element)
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

        private string EscapeJson(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
        }
    }
}