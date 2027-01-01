using TCG.Model.Core;
using TCG.Model.Actions;

namespace TCG.Model.Phases
{
    public class SetupPhase : TurnPhase
    {
        public static readonly SetupPhase Instance = new SetupPhase();

        public override void Enter(Match match)
        {
            base.Enter(match);
        }

        // single setup phase handles both players
        // split into per player setup if needed
        public override void Execute(Match match)
        {
            match.PushAction(new DrawAction(1, 4));
            match.PushAction(new DrawAction(0, 4));
            match.AdvancePhase();
        }

        public override void Exit(Match match)
        {
            base.Exit(match);
        }

        public override TurnPhase GetNextPhase()
        {
            return DrawPhase.Instance;
        }
    }
}