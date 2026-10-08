using System;
using TMPro;
using UnityEngine;
using DG.Tweening;
using TCG.Model.Events;

namespace TCG.View.Animations.BattleAnimations
{
    public class DamageSideAnimation : MonoBehaviour, IAnimation<DamagedSideEvent>
    {
        [SerializeField] private BoardView boardView;
        [SerializeField] private Transform[] sideTransforms;
        [SerializeField] private TMP_Text damageTextPrefab;

        [SerializeField] private float duration = 0.6f;
        [SerializeField] private float moveDistance = 0.5f;

        public void Play(DamagedSideEvent damagedSideEvent, Action onComplete)
        {
            Transform sideTransform = sideTransforms[damagedSideEvent.DamagedSideIndex];

            TMP_Text damageText = Instantiate(damageTextPrefab, sideTransform);

            damageText.text = $"-{damagedSideEvent.DamageAmount}";

            Transform textTransform = damageText.transform;

            Vector3 startPosition = textTransform.localPosition;
            Vector3 endPosition =
                startPosition + Vector3.up * moveDistance;

            textTransform.localScale = Vector3.zero;

            boardView.sideViews[damagedSideEvent.DamagedSideIndex].DecreaseLP(damagedSideEvent.DamageAmount);

            Sequence sequence = DOTween.Sequence();

            sequence.Append(
                textTransform
                    .DOScale(Vector3.one, 0.15f)
                    .SetEase(Ease.OutBack)
            );

            sequence.Join(
                textTransform
                    .DOLocalMove(endPosition, duration)
                    .SetEase(Ease.OutQuad)
            );

            sequence.Join(
                damageText
                    .DOFade(0f, duration)
                    .SetDelay(0.2f)
            );

            sequence.OnComplete(() =>
            {
                Destroy(damageText.gameObject);
                onComplete?.Invoke();
            });
        }
    }
}