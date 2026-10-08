using System;
using System.Collections.Generic;
using TCG.Model.Events;
using TCG.Presenter;

namespace TCG.View.Animations
{
    public interface ISequentialAnimator
    {        
        public bool TryPlay(EventSnapshot eventSnapshot, Action onComplete);
    }
}