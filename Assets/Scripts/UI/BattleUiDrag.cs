using CatHeroTrial.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CatHeroTrial.UI
{
    public partial class BattleGameController
    {
        private CardInstance dragCard;
        private RectTransform dragGhost;
        private Vector2 dragCardSize;
        private int dragHoverHeroIndex = -1;

        public bool BeginCardDrag(CardInstance card, PointerEventData eventData)
        {
            if (isAnimating || dragCard != null || engine.State.Status != BattleStatus.Playing) return false;

            string reason;
            if (!engine.CanPlayCard(card, out reason))
            {
                promptMessage = reason;
                if (promptText != null)
                {
                    promptText.text = reason;
                    promptText.color = UiColors.Danger;
                }
                return false;
            }

            Vector2 center;
            Vector2 size;
            if (!TryGetVisibleCardRect(card, out center, out size)) return false;

            dragCard = card;
            dragCardSize = size;
            SetVisibleCardAlpha(card, 0.25f);
            CreateDragGhost(card.Definition, size);
            UpdateCardDrag(eventData);
            return true;
        }

        public void UpdateCardDrag(PointerEventData eventData)
        {
            if (dragGhost == null || dragCard == null) return;

            Vector2 css = GetPointerCss(eventData);
            Vector2 animationPoint = ScreenCssToAnimationPoint(css);
            dragGhost.anchoredPosition = new Vector2(animationPoint.x - dragCardSize.x * 0.5f, -(animationPoint.y - dragCardSize.y * 0.5f));

            dragHoverHeroIndex = -1;
            if (dragCard.Definition.TargetMode == TargetMode.Hero && heroWidgets != null)
            {
                for (int i = 0; i < heroWidgets.Length && i < heroDropRects.Length; i++)
                {
                    bool hover = i < engine.State.Heroes.Count && engine.State.Heroes[i].IsAlive && heroDropRects[i].Contains(css);
                    if (heroWidgets[i].Outline != null) heroWidgets[i].Outline.enabled = hover;
                    if (hover) dragHoverHeroIndex = i;
                }
            }
            else if (heroWidgets != null)
            {
                for (int i = 0; i < heroWidgets.Length; i++)
                {
                    if (heroWidgets[i].Outline != null) heroWidgets[i].Outline.enabled = false;
                }
            }

            bool inBattle = battleDropRect.Contains(css);
            if (bossOutline != null)
            {
                bossOutline.enabled = dragCard.Definition.TargetMode == TargetMode.Boss && inBattle;
            }

            if (promptText != null)
            {
                promptText.color = UiColors.Accent;
                if (dragCard.Definition.TargetMode == TargetMode.Hero)
                {
                    promptText.text = dragHoverHeroIndex >= 0 ? "松手释放到该猫英雄" : "拖到一只存活的猫英雄上松手";
                }
                else
                {
                    promptText.text = inBattle ? "松手释放到战场中央" : "拖出卡牌区域并松手释放";
                }
            }
        }

        public void EndCardDrag(CardInstance card, PointerEventData eventData)
        {
            if (dragCard == null || dragGhost == null || card == null || card.InstanceId != dragCard.InstanceId)
            {
                CancelCardDrag();
                return;
            }

            Vector2 css = GetPointerCss(eventData);
            int targetIndex = -1;
            bool valid = false;

            if (dragCard.Definition.TargetMode == TargetMode.Hero)
            {
                for (int i = 0; i < heroDropRects.Length && i < engine.State.Heroes.Count; i++)
                {
                    if (heroDropRects[i].Contains(css) && engine.State.Heroes[i].IsAlive)
                    {
                        targetIndex = i;
                        valid = true;
                        break;
                    }
                }
            }
            else
            {
                valid = battleDropRect.Contains(css);
            }

            Vector2 releaseOrigin = ScreenCssToAnimationPoint(css);
            Vector2 releaseSize = dragCardSize;
            CardInstance playedCard = dragCard;
            CleanupDragVisuals(!valid);

            if (valid)
            {
                PlayCardWithTarget(playedCard, targetIndex, true, releaseOrigin, releaseSize);
            }
            else
            {
                promptMessage = "已取消出牌";
                RefreshAll();
            }
        }

        public void CancelCardDrag()
        {
            if (dragCard == null && dragGhost == null) return;
            CleanupDragVisuals(true);
            promptMessage = "拖拽卡牌到战场释放";
            if (promptText != null)
            {
                promptText.text = promptMessage;
                promptText.color = UiColors.Muted;
            }
        }

        private void CreateDragGhost(CardDefinition definition, Vector2 size)
        {
            if (animationLayer == null) return;

            float w = Mathf.Max(96f, size.x);
            float h = Mathf.Max(128f, size.y);
            dragGhost = CreatePanel(animationLayer, "DragCardGhost", 0f, 0f, w, h,
                new Color(0f, 0f, 0f, 0f), false);
            Image image = dragGhost.GetComponent<Image>();
            if (cardFrameSprite != null)
            {
                image.sprite = cardFrameSprite;
                image.type = Image.Type.Simple;
                image.preserveAspect = true;
                image.color = Color.white;
            }
            else
            {
                image.color = UiColors.PanelDark;
            }

            CanvasGroup group = dragGhost.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;

            float innerX = w * 0.205f;
            float innerW = w * 0.59f;
            float innerTop = h * 0.125f;
            Text title = CreateText(dragGhost, "DragTitle", innerX, innerTop, innerW, 34f,
                20, ElementTextColor(definition.Element), TextAnchor.MiddleCenter, true);
            title.text = definition.Name;
        }

        private void CleanupDragVisuals(bool restoreOriginalCard)
        {
            if (dragGhost != null)
            {
                Destroy(dragGhost.gameObject);
                dragGhost = null;
            }

            if (restoreOriginalCard && dragCard != null)
            {
                SetVisibleCardAlpha(dragCard, 1f);
            }

            if (heroWidgets != null)
            {
                for (int i = 0; i < heroWidgets.Length; i++)
                {
                    if (heroWidgets[i].Outline != null) heroWidgets[i].Outline.enabled = false;
                }
            }
            if (bossOutline != null) bossOutline.enabled = false;
            dragHoverHeroIndex = -1;
            dragCard = null;
        }

        private Vector2 GetPointerCss(PointerEventData eventData)
        {
            return new Vector2(eventData.position.x, Screen.height - eventData.position.y);
        }

        private void SetVisibleCardAlpha(CardInstance card, float alpha)
        {
            if (card == null) return;
            for (int i = 0; i < visibleCards.Count && i < visibleCardGroups.Count; i++)
            {
                if (visibleCards[i].InstanceId == card.InstanceId)
                {
                    visibleCardGroups[i].alpha = alpha;
                    return;
                }
            }
        }
    }
}