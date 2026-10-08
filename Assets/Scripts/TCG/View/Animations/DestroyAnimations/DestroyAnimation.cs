using System;
using TCG.Model.Enums;
using TCG.View.Events;
using TCG.Model.Events;
using UnityEngine;

namespace TCG.View.Animations.DestroyAnimations
{
    public class DestroyAnimation: MonoBehaviour ,IAnimation<DestroyedEvent>
    {
        [SerializeField] private FallIntoAbyssAnimation fallIntoAbyssAnimation;
        [SerializeField] private StandardDestroyAnimation standardDestroyAnimation;
        [SerializeField] private CardViewRegistry cardViewRegistry;
        [SerializeField] private BoardView boardView;

        public void Play(DestroyedEvent damagedCardEvent, Action onComplete)
        {
            switch (damagedCardEvent.DestroyCause)
            {
                case DestroyCause.Push:
                    PlayFallAnimation(damagedCardEvent, onComplete);
                    break;
                case DestroyCause.AttackDamage:
                    PlayStandardDestroyAnimation(damagedCardEvent, onComplete);
                    break;
            }
        }

        private void PlayFallAnimation(DestroyedEvent destroyedEvent, Action onComplete)
        {
            fallIntoAbyssAnimation.Play(destroyedEvent, onComplete);
        }

        private void PlayStandardDestroyAnimation(DestroyedEvent destroyedEvent, Action onComplete)
        {
            standardDestroyAnimation.Play(destroyedEvent, onComplete);
        }
    }
}