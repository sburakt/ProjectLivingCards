using System;
using System.Collections;
using TCG.Presenter;
using TCG.View.Events;
using UnityEngine;

namespace TCG.View.Animations
{
    public class SequentialAnimationPlayer
    {
        private readonly ISequentialAnimator _animator;

        public SequentialAnimationPlayer(ISequentialAnimator animator)
        {
            _animator = animator;
        }

        public IEnumerator PlaySequence(IHasSequentialEvents source, Action onComplete)
        {
            foreach (EventSnapshot es in source.SequentialEvents)
            {
                bool done = false;
                if (!_animator.TryPlay(es, () => done = true))
                    continue; // nothing registered for this type, move on

                yield return new WaitUntil(() => done);
            }
            onComplete?.Invoke();
        }
    }
}