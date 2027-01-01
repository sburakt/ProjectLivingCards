using TCG.Model.Core;
using TCG.Model.Actions;

namespace TCG.Model.Phases
{
    public class DrawPhase : TurnPhase
    {
        public static readonly DrawPhase Instance = new DrawPhase();
        private enum DrawStep
        {
            PreDraw,
            Draw,
            PostDraw,
            Finished
        };
    
        public DrawPhase() : base() { }

        public override void Enter(Match match)
        {
            match.CurrentPhaseStep = 0;
        }

        public override void Execute(Match match)
        {
            DrawStep currentStep = (DrawStep)match.CurrentPhaseStep;
            switch (currentStep)
            {
                case DrawStep.PreDraw:
                    // todo use event predraw 
                    match.CurrentPhaseStep = (int)DrawStep.Draw;
                    break;
                
                case DrawStep.Draw:
                    match.PushAction(new DrawAction(match.ActiveSideIndex));
                    match.CurrentPhaseStep = (int)DrawStep.PostDraw;
                    break;

                case DrawStep.PostDraw:
                    // todo use event postdraw
                    match.CurrentPhaseStep = (int)DrawStep.Finished;
                    break;

                
                case DrawStep.Finished:
                    match.AdvancePhase();
                    break;
            }
        }

        public override TurnPhase GetNextPhase()
        {
            return MainPhase.Instance;
        }
    }
}