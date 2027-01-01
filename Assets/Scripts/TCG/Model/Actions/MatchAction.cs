using TCG.Model.Core;

namespace TCG.Model.Actions
{
    public abstract class MatchAction
    {
        public virtual ResolutionKind Kind => ResolutionKind.Other;
        public abstract void Execute(Match match);
    }
}
