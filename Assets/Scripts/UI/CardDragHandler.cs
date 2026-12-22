using CatHeroTrial.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CatHeroTrial.UI
{
    public sealed class CardDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public BattleGameController Controller;
        public CardInstance Card;

        private bool dragging;

        public void OnBeginDrag(PointerEventData eventData)
        {
            dragging = Controller != null && Controller.BeginCardDrag(Card, eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (dragging) Controller.UpdateCardDrag(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!dragging) return;
            dragging = false;
            Controller.EndCardDrag(Card, eventData);
        }

        private void OnDisable()
        {
            if (dragging && Controller != null)
            {
                Controller.CancelCardDrag();
            }
            dragging = false;
        }
    }
}