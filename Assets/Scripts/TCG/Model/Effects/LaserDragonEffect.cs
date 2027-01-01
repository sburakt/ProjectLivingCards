using TCG.Model.Actions;
using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Enums;
using TCG.Model.Events;

namespace TCG.Model.Effects
{
    public sealed class LaserDragonEffect : Effect, IReactiveEffect
    {
        private const int EffectId = 2;

        public LaserDragonEffect(int ownerInstanceId) : base(ownerInstanceId) { }

        public bool CanTrigger(Match match, MatchEvent e)
        {
            if (e is not SimpleSummonedEvent summon || summon.SummonedCardId != OwnerInstanceId)
                return false;

            Position position = summon.SummonedPosition;
            if (position.IsFront) return false;

            Lane friendly = match.Sides[position.SideIndex].Field.Lanes[position.LaneIndex];
            Lane enemy = match.Sides[position.SideIndex ^ 1].Field.Lanes[position.LaneIndex];
            return friendly.IsFull && enemy.IsFull;
        }

        public void React(Match match, MatchEvent e)
        {
            // The summon fixes the lane. Earlier triggers may have changed its occupants.
            Position position = ((SimpleSummonedEvent)e).SummonedPosition;
            Lane friendly = match.Sides[position.SideIndex].Field.Lanes[position.LaneIndex];
            Lane enemy = match.Sides[position.SideIndex ^ 1].Field.Lanes[position.LaneIndex];
            match.EnqueueEvent(new EffectTriggeredEvent(OwnerInstanceId, EffectId));

            // Push in reverse so destruction resolves from nearest to farthest.
            QueueDestruction(match, enemy.BackCard);
            QueueDestruction(match, enemy.FrontCard);
            QueueDestruction(match, friendly.FrontCard);
        }

        private void QueueDestruction(Match match, RuntimeCard target)
        {
            if (target == null || target.InstanceId == OwnerInstanceId) return;
            match.PushAction(new DestroyCardAction(OwnerInstanceId, target.InstanceId, DestroyCause.Effect));
        }

        public override bool ShouldTerminate(Match match) =>
            match.FindRuntimeCardById(OwnerInstanceId)?.State != CardState.OnBoard;
    }
}
