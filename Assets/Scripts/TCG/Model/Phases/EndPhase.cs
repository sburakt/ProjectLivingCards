using TCG.Model.Core;


namespace TCG.Model.Phases
{
    public class EndPhase : TurnPhase
    {
        public static readonly EndPhase Instance = new EndPhase();

        public enum EndSteps
        {
            Restore,
            PostRestore,
            Finished,
        }

        public EndPhase() : base()
        {
        
        }
    
        public override void Enter(Match match)
        {
            match.CurrentPhaseStep = 0;
        }

        public override void Execute(Match match)
        {
            EndSteps currentBattleStep = (EndSteps)match.CurrentPhaseStep;
            switch (currentBattleStep)
            {
                case EndSteps.Restore:
                    // no restoring the def for now to test if game feels faster/better this way
                    //match.PushAction(new RestoreSideDefenseAction(match.ActiveSideIndex));
                    match.CurrentPhaseStep = (int)EndSteps.PostRestore;
                    break;

                case EndSteps.PostRestore:
                    // events maybe 
                    match.CurrentPhaseStep = (int)EndSteps.Finished;
                    break;
                case EndSteps.Finished:
                    match.PassTurn();
                    break;
            }
        }

        public override TurnPhase GetNextPhase()
        {
            return null;
        }
    
    
    }
}