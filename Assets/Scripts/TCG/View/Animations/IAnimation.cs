using System;
using TCG.Model.Events;
using TCG.View.Events;

namespace TCG.View.Animations
{
    public interface IAnimation<in TEvent> where TEvent : MatchEvent
    {
        void Play(TEvent matchEvent, Action onComplete);
    }
}