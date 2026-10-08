using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Enums;
using TCG.Model.Events;

namespace TCG.Model.Actions
{
    public class AttackSideAction : MatchAction
    {
        private readonly int _attackerCardID;
        private readonly int _defenderSideIndex;

        public AttackSideAction( int attackerCardID ,int defenderSideIndex, int groupId)
        {
            _attackerCardID = attackerCardID;
            _defenderSideIndex = defenderSideIndex;
            GroupId = groupId;
        }

        public override void Execute(Match match)
        {
            base.UpdateGroupID(match);
            RuntimeCard attackerCard = match.FindRuntimeCardById(_attackerCardID);
            Side defenderSide = match.Sides[_defenderSideIndex];
            
            int damage = attackerCard.CalculateStat(match, StatType.Attack);

            //Fizzle checks

            // check if attacker card is on field
            if(attackerCard.State != RuntimeCard.CardState.OnBoard)
                return;
            // check if attacker card is on the attacker field
            if(attackerCard.Position.SideIndex == _defenderSideIndex)
                return;

            // check for any flag that cancels action ig cannot attack or no direct attack
            
            defenderSide.LifePoints -= damage;

            if (damage > 0)
                match.EnqueueEvent(new DamagedSideEvent(_attackerCardID, _defenderSideIndex, damage, DamageType.AttackDamage,GroupId));
                

            // check for game over condition
            if (defenderSide.LifePoints <= 0)
            {
                defenderSide.LifePoints = 0;
                MatchEndedEvent matchEndedEvent = new MatchEndedEvent(_defenderSideIndex ^ 1, Match.MATCH_END_GROUP_ID);
                //match.EnqueueEvent(matchEndedEvent);
                match.EndMatch(matchEndedEvent);
            }
            // event
            match.EnqueueEvent(new AttackedSideEvent(_attackerCardID,_defenderSideIndex,GroupId));
        }
    }
}