using System;
using System.Collections;
using DG.Tweening;
using TCG.Model.Events;
using UnityEngine;

namespace TCG.View.Animations
{
    public class FallIntoAbyssAnimation : MonoBehaviour, IAnimation<DestroyedEvent>
    {
        [Header("Animation")]
        [SerializeField] private float fallDuration = 0.5f;
        [SerializeField] private float fallDistance = 5f;

        [Header("Dependencies")]
        [SerializeField] private CardViewRegistry cardViewRegistry;

        public void Play(DestroyedEvent damagedCardEvent, Action onComplete)
        {
            StartCoroutine(PlayFall(damagedCardEvent, onComplete));
        }

        private IEnumerator PlayFall(
            DestroyedEvent destroyedEvent,
            Action onComplete)
        {
            CardView card =
                cardViewRegistry.GetCard(destroyedEvent.DestroyedCardId);

            if (card.CurrentViewContainer is not AbyssCellView)
            {
                throw new InvalidOperationException(
                    $"Card {destroyedEvent.DestroyedCardId} is not in an AbyssCellView when falling.");
            }

            yield return card.transform
                .DOLocalMove(
                    Vector3.down * fallDistance,
                    fallDuration)
                .WaitForCompletion();

            onComplete?.Invoke();
        }
    }
}