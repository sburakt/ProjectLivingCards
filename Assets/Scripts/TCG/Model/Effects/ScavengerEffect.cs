using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Events;
using TCG.Model.Enums;

namespace TCG.Model.Effects
{
    public class ScavengerEffect  : Effect, IReactiveEffect, IBuff, IStatModifier
    {
        public int EffectId { get; set; }
        public int? Stack { get; private set; } 
        public int BuffId { get; }
        public int SourceInstanceId { get; }
        public int TargetInstanceId { get; }

        public ScavengerEffect(int ownerInstanceId) : base(ownerInstanceId)
        {
            EffectId = 1; //hard coded
            BuffId = 1; // hard coded
            Stack = 0;
            SourceInstanceId = ownerInstanceId;
            TargetInstanceId = ownerInstanceId;
        }
        
        public bool CanTrigger(Match match, MatchEvent e) =>
            e is DestroyedEvent && !ShouldTerminate(match);

        public void React(Match match, MatchEvent e)
        {
            if (ShouldTerminate(match)) return;
            Stack++;
            match.EnqueueEvent(new EffectTriggeredEvent(OwnerInstanceId, EffectId));
        }

        public int ModifyStat(Match match, StatType statType, int currentValue)
        {
            if (statType == StatType.Attack)
            {
                return currentValue + (1 * Stack ?? 0);
            }
            return currentValue;
        }

        public override bool ShouldTerminate(Match match)
        {
            RuntimeCard card = match.FindRuntimeCardById(OwnerInstanceId);
            if (card == null || card.State != CardState.OnBoard)
                return true;
            return false;
        }
        
    }
}