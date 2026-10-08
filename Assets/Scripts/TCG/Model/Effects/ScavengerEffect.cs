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
        
        public void React(Match match, MatchEvent e)
        {
            //if (e.Type == MatchEventType.CardDestroyedCard) // old efficent version
            if (e is DestroyedEvent destroyCardEvent)
            {
                RuntimeCard card = match.FindRuntimeCardById(OwnerInstanceId);
                if (card == null || card.State != RuntimeCard.CardState.OnBoard)
                    return; // fizzle safely
                int oldAttack = card.CalculateStat(match, StatType.Attack);
                Stack++;
                int newAttack = card.CalculateStat(match, StatType.Attack);
                int groupId = match.ResolveGroupId(Match.UNASSIGNED_GROUP_ID);
                match.EnqueueEvent(new EffectTriggeredEvent(OwnerInstanceId, EffectId, groupId));
                match.EnqueueEvent(new StatChangedEvent(OwnerInstanceId, StatType.Attack, oldAttack, newAttack, groupId));
            }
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
            if (card == null || card.State != RuntimeCard.CardState.OnBoard)
                return true;
            return false;
        }
        
    }
}