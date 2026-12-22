using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace TCG.View.Animations
{
    public class FallIntoAbyssAnimation : MonoBehaviour, IAnimation<int>
    {
        [Header("Animation")]
        [SerializeField] private float fallDuration = 0.5f;
        [SerializeField] private float fallDistance = 5f;

        [Header("Dependencies")]
        [SerializeField] private CardViewRegistry cardViewRegistry;

        public void Play(int cardId, Action onComplete)
        {
            StartCoroutine(PlayFall(cardId, onComplete));
        }

        private IEnumerator PlayFall(
            int cardId,
            Action onComplete)
        {
            CardView card =
                cardViewRegistry.GetCard(cardId);

            if (card.CurrentViewContainer is not AbyssCellView)
            {
                throw new InvalidOperationException(
                    $"Card {cardId} is not in an AbyssCellView when falling.");
            }

            yield return card.transform
                .DOLocalMove(
                    Vector3.down * fallDistance,
                    fallDuration)
                .WaitForCompletion();

            card.MoveTo(null);
            card.gameObject.SetActive(false);
            onComplete?.Invoke();
        }
    }
}