using System;

namespace TCG.View.Animations
{
    public interface IAnimation<in TPayload>
    {
        void Play(TPayload payload, Action onComplete);
    }
}
