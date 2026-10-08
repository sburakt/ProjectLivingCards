using System;
using System.Collections;
using DG.Tweening;
using TCG.Model.Events;
using UnityEngine;

namespace TCG.View.Animations.BattleAnimations
{
    public class AttackCardAnimation : MonoBehaviour, IAnimation<AttackedCardEvent>
    {
        [Header("Animation")]
        [SerializeField] private float attackDuration = 0.2f;
        [SerializeField] private float returnDuration = 0.2f;
        [Header("Dependencies")]
        [SerializeField] private CardViewRegistry cardViewRegistry;

        public void Play(AttackedCardEvent damagedCardEvent, Action onComplete)
        {
            Play(damagedCardEvent, null, onComplete);
        }
        public void Play(AttackedCardEvent damagedCardEvent, Action onImpact, Action onComplete)
        {
            StartCoroutine(PlayAttack(damagedCardEvent, onImpact, onComplete));
        }
        private IEnumerator PlayAttack( AttackedCardEvent attackedCardEvent,Action onImpact ,Action onComplete)
        {
            CardView attacker = cardViewRegistry.GetCard(attackedCardEvent.AttackerCardId);

            CardView target = cardViewRegistry.GetCard(attackedCardEvent.DefenderCardId);

            Vector3 originalPosition = attacker.transform.position;

            yield return attacker.transform
                .DOMove(target.transform.position, attackDuration)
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