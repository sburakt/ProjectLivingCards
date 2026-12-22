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

        public void Play(NormalSummonEvent summonEvent, Action onComplete)
        {
            StartCoroutine(PlayNormalSummon(summonEvent, onComplete));
        }

        private IEnumerator PlayNormalSummon(NormalSummonEvent summonEvent, Action onComplete)
        {
            int pending = 1;
            if (summonEvent.Ejection is AbyssEjection ejection)
            {
                pending++;
                pushAbyssAnimation.Play(ejection, () => pending--);
                yield return new WaitForSeconds(0.1f);
            }
            if (summonEvent.Move is PushedCardMove move)
            {
                pending++;
                pushMoveAnimation.Play(move, () => pending--);
            }
            summonAnimation.Play(summonEvent.Placement, () => pending--);
            yield return new WaitUntil(() => pending == 0);

            if (summonEvent.Ejection is AbyssEjection fallingCard)
            {
                bool fallComplete = false;
                destroyAnimation.PlayFall(fallingCard.CardId, () => fallComplete = true);
                yield return new WaitUntil(() => fallComplete);
            }
            onComplete?.Invoke();
        }
    }
}
