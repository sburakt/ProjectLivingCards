using System.Collections.Generic;
using UnityEngine;

namespace TCG.View
{
    public class CardViewRegistry: MonoBehaviour
    {
        [SerializeField] private CardView cardViewPrefab;
        private Dictionary<int, CardView> cards = new Dictionary<int, CardView>();

        public CardView CreatePreview(Transform parent) => Instantiate(cardViewPrefab, parent);

        public CardView PickVisibleCard(Ray ray)
        {
            CardView nearest = null;
            float distance = float.PositiveInfinity;
            foreach (var card in cards.Values)
            {
                if (!card.isActiveAndEnabled || card.CardSnapshot.IsHidden) continue;
                if (card.CurrentViewContainer is not HandView && card.CurrentViewContainer is not CellView)
                    continue;

                Transform face = card.transform;
                var plane = new Plane(face.up, face.position);
                if (!plane.Raycast(ray, out float hit) || hit >= distance) continue;
                Vector3 point = face.InverseTransformPoint(ray.GetPoint(hit));
                if (Mathf.Abs(point.x) > 0.5f || Mathf.Abs(point.z) > 0.7f) continue;
                nearest = card;
                distance = hit;
            }
            return nearest;
        }
        
        public CardView GetCard(int cardId)
        {
            cards.TryGetValue(cardId, out CardView cardView);
            return cardView;
        }

        public CardView GetOrCreateCard(int cardId, CardSnapshot snapshot)
        {
            cards.TryGetValue(cardId, out CardView cardView);
            if (cardView != null)
                return cardView;
            CardView newCardView = Instantiate(cardViewPrefab, transform);
            newCardView.SetData(snapshot);
            cards.Add(cardId, newCardView);
            return newCardView;
        }

        public CardView Reveal(int handId, int cardId)
        {
            var card = cards[handId];
            if (handId != cardId)
            {
                cards.Remove(handId);
                cards.Add(cardId, card);
            }
            return card;
        }

        public void Remove(CardView cardView)
        {
            cards.Remove(cardView.CardSnapshot.InstanceId);
            cardView.MoveTo(null);
            Destroy(cardView.gameObject);
        }
    }
}
