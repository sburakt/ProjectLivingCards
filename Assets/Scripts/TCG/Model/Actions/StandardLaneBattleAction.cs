using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Enums;
using TCG.Model.Events;

namespace TCG.Model.Actions
{
    public class StandardLaneBattleAction : MatchAction
    {
        public override ResolutionKind Kind => ResolutionKind.LaneBattle;

        private readonly int _laneIndex;
        private readonly int _attackerSideIndex;

        public StandardLaneBattleAction(int laneIndex, int attackerSideIndex)
        {
            _laneIndex = laneIndex;
            _attackerSideIndex = attackerSideIndex;
        }

        public override void Execute(Match match)
        {
            Side attackerSide = match.Sides[_attackerSideIndex];
            Side defenderSide = match.Sides[_attackerSideIndex ^ 1];
            
            Lane attackerLane = attackerSide.Field.Lanes[_laneIndex];
            Lane defenderLane = defenderSide.Field.Lanes[_laneIndex];
            
            Cell attackerFrontCell = attackerLane.FrontCell;
            
            // fizzle check
            if (attackerFrontCell.IsEmpty)
            {
                match.EnqueueEvent(new StandardLaneBattledEvent( _laneIndex, _attackerSideIndex, BattleType.NoBattle));
                return;
            }

            RuntimeCard attacker = attackerFrontCell.Card;
            
            if (defenderLane.IsEmpty)
            {
                match.PushAction(new AttackSideAction(attacker.InstanceId, _attackerSideIndex^1));
                match.EnqueueEvent(new StandardLaneBattledEvent( _laneIndex, _attackerSideIndex, BattleType.AttackSide));
            }
            else
            {
                
                RuntimeCard defenderCard = defenderLane.FrontCell.IsFull? defenderLane.FrontCell.Card : defenderLane.BackCell.Card;
                match.PushAction(new AttackCardAction(attacker.InstanceId, defenderCard.InstanceId));
                match.EnqueueEvent(new StandardLaneBattledEvent( _laneIndex, _attackerSideIndex, BattleType.AttackCard));
                
            }
            
        }
        
    }
}