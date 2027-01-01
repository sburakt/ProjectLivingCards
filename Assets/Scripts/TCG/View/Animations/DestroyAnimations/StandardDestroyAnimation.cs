using System;
using TCG.Model.Events;
using UnityEngine;

namespace TCG.View.Animations.DestroyAnimations
{
    public class StandardDestroyAnimation: MonoBehaviour, IAnimation<DestroyedEvent>
    {
        [SerializeField] private CardViewRegistry cardViewRegistry;
        public void Play(DestroyedEvent destroyedEvent, Action onComplete)
        {
            CardView card = cardViewRegistry.GetCard(destroyedEvent.DestroyedCardId);

            card.MoveTo(null);
            card.gameObject.SetActive(false);

            onComplete?.Invoke();
        }
    }
}