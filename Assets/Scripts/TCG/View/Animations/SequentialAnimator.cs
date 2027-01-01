using System;
using TCG.Model.Events;
using TCG.Presenter;
using TCG.View.Animations.BattleAnimations;
using TCG.View.Animations.DamageAnimations;
using TCG.View.Animations.DestroyAnimations;
using UnityEngine;


namespace TCG.View.Animations
{
    public class SequentialAnimator : MonoBehaviour, ISequentialAnimator
    {
        [SerializeField] private StatChangedAnimation statChangedAnimation;
        [SerializeField] private DestroyAnimation destroyAnimation;
        [SerializeField] private DrawAnimation drawAnimation;
        [SerializeField] private AttackCardAnimation attackCardAnimation;
        [SerializeField] private DamageCardAnimation damageAnimation;
        [SerializeField] private EffectTriggerAnimation effectTriggerAnimation;

        
        public bool TryPlay(EventSnapshot eventSnapshot, Action onComplete)
        {
            switch (eventSnapshot.MatchEvent)
            {
                case StatChangedEvent e:
                  statChangedAnimation.Play(e, onComplete);
                  return true;
                case EffectTriggeredEvent e:
                    effectTriggerAnimation.Play(e, onComplete);
                    return true;
                case DestroyedEvent e:
                    destroyAnimation.Play(e, onComplete);
                    return true;
                case DrawnEvent e:
                    drawAnimation.Play(new TCG.View.Events.DrawEvent(e.DrawingSideIndex,
                        new[] { eventSnapshot.CardSnapshot }), onComplete);
                    return true;
                case AttackedCardEvent e:
                    attackCardAnimation.Play(e, onComplete);
                    return true;
                case DamagedCardEvent e:
                    damageAnimation.Play(e, onComplete);
                    return true;
                default: return false;
            }
        }
    }
}