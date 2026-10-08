using System;
using System.Collections;
using DG.Tweening;
using TCG.Model.Events;
using UnityEngine;

namespace TCG.View.Animations.BattleAnimations
{
    public class AttackSideAnimation : MonoBehaviour, IAnimation<AttackedSideEvent>
    {
        [Header("Animation")]
        [SerializeField] private float attackDuration = 0.2f;
        [SerializeField] private float returnDuration = 0.2f;

        [Header("Dependencies")]
        [SerializeField] private CardViewRegistry cardViewRegistry;
        [SerializeField] private Transform[] sideTargets;

        public void Play(AttackedSideEvent damagedCardEvent, Action onComplete)
        {
            Play(damagedCardEvent, null, onComplete);
        }

        public void Play(AttackedSideEvent damagedCardEvent, Action onImpact, Action onComplete)
        {
            StartCoroutine(PlayAttack(damagedCardEvent, onImpact, onComplete));
        }

        private IEnumerator PlayAttack(AttackedSideEvent attackedSideEvent, Action onImpact, Action onComplete)
        {
            CardView attacker =
                cardViewRegistry.GetCard(attackedSideEvent.AttackerCardId);

            Transform target =
                sideTargets[attackedSideEvent.DefenderSideIndex];

            Vector3 originalPosition = attacker.transform.position;

            yield return attacker.transform
                .DOMove(target.position, attackDuration)
                .SetEase(Ease.OutQuad)
                .WaitForCompletion();

            onImpact?.Invoke();

            yield return attacker.transform
                .DOMove(originalPosition, returnDuration)
                .SetEase(Ease.InQuad)
                .WaitForCompletion();

            onComplete?.Invoke();
        }
    }
}