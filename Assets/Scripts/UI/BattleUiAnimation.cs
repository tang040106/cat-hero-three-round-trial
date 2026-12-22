using System.Collections;
using CatHeroTrial.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CatHeroTrial.UI
{
    public partial class BattleGameController
    {
        private IEnumerator PlayCardEffectRoutine(CardDefinition definition, Vector2 origin, Vector2 size,
            string effectText, bool targetsEnemy)
        {
            isAnimating = true;
            if (animationLayer == null)
            {
                isAnimating = false;
                yield break;
            }

            float w = Mathf.Max(96f, size.x);
            float h = Mathf.Max(128f, size.y);
            RectTransform ghost = CreatePanel(animationLayer, "PlayedCardGhost",
                origin.x - w * 0.5f, origin.y - h * 0.5f, w, h, new Color(0f, 0f, 0f, 0f), false);
            Image ghostImage = ghost.GetComponent<Image>();
            if (cardFrameSprite != null)
            {
                ghostImage.sprite = cardFrameSprite;
                ghostImage.type = Image.Type.Simple;
                ghostImage.preserveAspect = true;
                ghostImage.color = Color.white;
            }
            else
            {
                ghostImage.color = UiColors.PanelDark;
            }

            CanvasGroup group = ghost.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 1f;
            group.blocksRaycasts = false;
            group.interactable = false;

            float innerX = w * 0.205f;
            float innerW = w * 0.59f;
            float innerTop = h * 0.125f;
            Text ghostTitle = CreateText(ghost, "GhostTitle", innerX, innerTop, innerW, 34f,
                20, UiColors.AccentHi, TextAnchor.MiddleCenter, true);
            ghostTitle.text = definition.Name;

            Vector2 startTopLeft = new Vector2(origin.x - w * 0.5f, origin.y - h * 0.5f);
            Vector2 endTopLeft = new Vector2(battleCenterCss.x - w * 0.5f, battleCenterCss.y - h * 0.5f);

            float duration = 0.24f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Mathf.Max(Time.unscaledDeltaTime, 0.001f);
                float u = Mathf.Clamp01(elapsed / duration);
                float e = Mathf.SmoothStep(0f, 1f, u);
                float x = Mathf.Lerp(startTopLeft.x, endTopLeft.x, e);
                float y = Mathf.Lerp(startTopLeft.y, endTopLeft.y, e) - Mathf.Sin(e * Mathf.PI) * 36f;
                ghost.anchoredPosition = new Vector2(x, -y);
                ghost.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, -10f, e));
                ghost.localScale = Vector3.one * Mathf.Lerp(1f, 1.12f, e);
                yield return null;
            }

            float fadeDuration = 0.12f;
            elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Mathf.Max(Time.unscaledDeltaTime, 0.001f);
                float u = Mathf.Clamp01(elapsed / fadeDuration);
                ghost.localScale = Vector3.one * Mathf.Lerp(1.12f, 0.96f, u);
                group.alpha = 1f - u;
                yield return null;
            }

            Destroy(ghost.gameObject);
            SpawnEffectText(effectText, targetsEnemy);
            isAnimating = false;
        }

        private IEnumerator PlayEnemyAttackRoutine(string text, string nextPrompt)
        {
            isAnimating = true;
            yield return new WaitForSecondsRealtime(0.10f);
            SpawnEffectText(text, false, true);
            yield return new WaitForSecondsRealtime(0.95f);

            promptMessage = nextPrompt;
            RefreshAll();
            isAnimating = false;
        }

        private void SpawnEffectText(string text, bool atEnemySide, bool dangerTone = false)
        {
            if (animationLayer == null || string.IsNullOrEmpty(text)) return;

            bool useDangerStyle = atEnemySide || dangerTone;
            Vector2 target = atEnemySide ? enemyEffectCss : allyEffectCss;
            float boxW = portrait ? 164f : 184f;
            float boxH = 76f;
            RectTransform panel = CreatePanel(animationLayer, atEnemySide ? "EnemyEffectText" : "AllyEffectText",
                target.x - boxW * 0.5f, target.y - boxH * 0.5f, boxW, boxH,
                new Color(0.02f, 0.04f, 0.10f, 0.88f), false);

            Outline outline = panel.gameObject.AddComponent<Outline>();
            outline.effectColor = useDangerStyle ? UiColors.Danger : UiColors.Good;
            outline.effectDistance = new Vector2(2f, -2f);

            Color textColor = useDangerStyle
                ? new Color32(255, 210, 218, 255)
                : new Color32(210, 255, 232, 255);
            Text label = CreateText(panel, "EffectLabel", 4f, 2f, boxW - 8f, boxH - 4f,
                17, textColor, TextAnchor.MiddleCenter, true);
            label.lineSpacing = 0.95f;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 12;
            label.resizeTextMaxSize = 17;
            label.text = text;

            CanvasGroup group = panel.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            StartCoroutine(AnimateEffectPanel(panel, group));
        }

        private IEnumerator AnimateEffectPanel(RectTransform panel, CanvasGroup group)
        {
            float startY = panel.anchoredPosition.y;
            float duration = 0.9f;
            float elapsed = 0f;
            while (elapsed < duration && panel != null)
            {
                elapsed += Mathf.Max(Time.unscaledDeltaTime, 0.001f);
                float u = Mathf.Clamp01(elapsed / duration);
                float rise = Mathf.SmoothStep(0f, 1f, u) * 30f;
                panel.anchoredPosition = new Vector2(panel.anchoredPosition.x, startY + rise);
                float fade = Mathf.Clamp01((u - 0.45f) / 0.55f);
                group.alpha = 1f - Mathf.SmoothStep(0f, 1f, fade);
                yield return null;
            }

            if (panel != null)
            {
                Destroy(panel.gameObject);
            }
        }
    }
}