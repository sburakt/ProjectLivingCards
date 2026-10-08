using System;
using System.Collections;
using TCG.View.Animations.DestroyAnimations;
using TCG.View.Events;
using UnityEngine;

namespace TCG.View.Animations
{
    public class NormalSummonAnimation : MonoBehaviour
    {
        [SerializeField] private SimpleSummonAnimation summonAnimation;
        [SerializeField] private PushMoveAnimation pushMoveAnimation;
        [SerializeField] private PushAbyssAnimation pushAbyssAnimation;
        [SerializeField] private DestroyAnimation destroyAnimation;


        public void Play(NormalSummonEvent damagedCardEvent, Action onComplete)
        {
            StartCoroutine(PlayNormalSummon(damagedCardEvent, onComplete));
        }

        private IEnumerator PlayNormalSummon(NormalSummonEvent summonEvent, Action onComplete)
        {
            int pushCount = 0; 
            if (summonEvent.DestroyedEvent != null)
            {
                pushCount++;
                pushAbyssAnimation.Play(summonEvent.DestroyedEvent, () =>  pushCount -- );
                yield return new WaitForSeconds(0.1f);
            }
            if (summonEvent.MovedEvent != null)
            {
                pushCount++;
                pushMoveAnimation.Play(summonEvent.MovedEvent , ()=> pushCount --);
            }
            summonAnimation.Play(summonEvent.SimpleSummonedEvent, onComplete);
            yield return new WaitUntil(() => pushCount == 0);
            if(summonEvent.DestroyedEvent != null)
                destroyAnimation.Play(summonEvent.DestroyedEvent, () => {});
        }
    }
}