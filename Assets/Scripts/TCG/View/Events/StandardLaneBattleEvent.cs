using System.Collections.Generic;
using TCG.Model.Events;
using TCG.Presenter;
using TCG.Model.Enums;

namespace TCG.View.Events
{
    public class StandardLaneBattleEvent : ViewEvent
    {
        public int AttackerSideIndex { get; private set; }
        public int AttackedSideIndex { get; private set; }
        public int LaneIndex { get; private set; }
        
        public BattleType BattleType { get; private set; }
        
        public AttackedSideEvent AttackSideEvent  { get; private set; }
        
        public DamagedSideEvent DamageSideEvent { get; private set; }
        
        public AttackedCardEvent AttackCardEvent { get; private set; }
        
        public DamagedCardEvent DamageCardEvent { get; private set; }
        public DestroyedEvent DestroyEvent { get; private set; }
        

        public StandardLaneBattleEvent(List<EventSnapshot> group)
        {
            if (group[0].MatchEvent is StandardLaneBattledEvent standardLaneBattleEvent)
            {
                AttackerSideIndex = standardLaneBattleEvent.AttackerSideIndex;
                AttackedSideIndex = AttackerSideIndex ^ 1;
                LaneIndex = standardLaneBattleEvent.LaneIndex;
                BattleType = standardLaneBattleEvent.BattleType;
            }
            foreach (EventSnapshot eventSs in group)
            {
                if (eventSs.MatchEvent is AttackedSideEvent attackedSideEvent)
                {
                    int attackingCardId = attackedSideEvent.AttackerCardId;
                    AttackSideEvent = attackedSideEvent;
                }
                if (eventSs.MatchEvent is DamagedSideEvent damagedSideEvent)
                {
                    int damageAmount = damagedSideEvent.DamageAmount;
                    DamageSideEvent = damagedSideEvent;
                }
                if (eventSs.MatchEvent is AttackedCardEvent attackedCardEvent)
                {
                    int attackingCardId = attackedCardEvent.AttackerCardId;   
                    int attackedCardId  = attackedCardEvent.DefenderCardId;
                    AttackCardEvent = attackedCardEvent;
                }
                if (eventSs.MatchEvent is DamagedCardEvent damagedCardEvent)
                {
                    int damageAmount = damagedCardEvent.DamageAmount;
                    DamageCardEvent = damagedCardEvent;
                }

                if (eventSs.MatchEvent is DestroyedEvent destroyedEvent)
                {
                    DestroyEvent = destroyedEvent;
                }
            }
            
        }
    }
}