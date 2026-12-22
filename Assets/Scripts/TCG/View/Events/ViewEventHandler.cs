using System;
using System.Collections.Generic;
using TCG.View.Events;
using TCG.View.Animations;
using TCG.View.Animations.BattleAnimations;
using UnityEngine;

namespace TCG.View.Events
{
    public class ViewEventHandler : MonoBehaviour, IViewEventHandler
    {
        public DrawAnimation drawAnimation;
        public NormalSummonAnimation normalSummonAnimation;
        public StandardLaneBattleAnimation standardLaneBattleAnimation;
        public SequentialAnimator sequentialAnimator;
        public MatchEndAnimation matchEndAnimation;
        private SequentialAnimationPlayer sequentialAnimationPlayer;
        private bool _processing = false;
        private readonly Queue<ViewEvent> _viewEvents = new Queue<ViewEvent>();

        public bool IsPlaying => _processing;

        private void Awake()
        {
            sequentialAnimationPlayer = new SequentialAnimationPlayer(sequentialAnimator);
        }

        public void EnqueueEvent(ViewEvent viewEvent)
        {
            _viewEvents.Enqueue(viewEvent);
            if (!_processing)
                ProcessNext();
        }
        private void ProcessNext()
        {
            _processing = true;
            ViewEvent ve = _viewEvents.Dequeue();
            switch (ve)
            {
                case DrawEvent drawEvent:
                    drawAnimation.Play(drawEvent,OnAnimationComplete);
                    break;
                case NormalSummonEvent summonEvent:
                    normalSummonAnimation.Play(summonEvent, OnAnimationComplete);
                    break;
                case StandardLaneBattleEvent standardLaneBattleEvent:
                    standardLaneBattleAnimation.Play(standardLaneBattleEvent, OnAnimationComplete);
                    break;
                case EffectActivateEvent effectTriggerEvent:
                    StartCoroutine(sequentialAnimationPlayer.PlaySequence(effectTriggerEvent, OnAnimationComplete));
                    break;
                case MatchEndEvent matchEndEvent:
                    matchEndAnimation.Play(matchEndEvent);
                    OnAnimationComplete();
                    break;
            }
        }
        
        private void OnAnimationComplete()
        {            
            if (_viewEvents.Count > 0)
                ProcessNext();
            else
                _processing = false;
        }
    }
}