using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Enums;

namespace TCG.Model.Events
{
    public abstract class MatchEvent
    {
    }
    
    public class AttackedCardEvent :MatchEvent
    {
        public int AttackerCardId { get; private set; }
        public int DefenderCardId { get; private set; }

        public AttackedCardEvent(int attackerCardId, int defenderCardId)
        {
            AttackerCardId = attackerCardId;
            DefenderCardId = defenderCardId;
        }   
    }

    public class AttackedSideEvent :MatchEvent
    {
        public int AttackerCardId { get; private set; }
        public int DefenderSideIndex { get; private set; }

        public AttackedSideEvent(int attackerCardId, int defenderSideIndex)
        {
            AttackerCardId = attackerCardId;
            DefenderSideIndex = defenderSideIndex;
        }
    }

    public class DamagedSideEvent : MatchEvent
    {
        public int AttackerId { get; private set; }
        public int DamagedSideIndex { get; private set; }
        public int DamageAmount { get; private set; }
        public DamageType DamageType { get; private set; }
        
        public int RemainingLife { get; }

        public DamagedSideEvent(int attackerId, int damagedSideIndex, int damageAmount, DamageType damageType, int remaining)
        {
            RemainingLife = remaining;
            AttackerId = attackerId;
            DamagedSideIndex = damagedSideIndex;
            DamageAmount = damageAmount;
            DamageType = damageType;
        }
    }

    public class DamagedCardEvent :MatchEvent
    {
        public int AttackerId { get; private set; }
        public int DamagedCardId { get; private set; }
        public int DamageAmount { get; private set; }
        
        public DamageType DamageType { get; private set; }

        public int RemainingHealth { get; }

        public DamagedCardEvent(int attackerId, int damagedCardId, int damageAmount, DamageType damageType, int remaining)
        {
            RemainingHealth = remaining;
            AttackerId = attackerId;
            DamagedCardId = damagedCardId;
            DamageAmount = damageAmount;
            DamageType = damageType;
        }
    }

    public class DestroyedEvent : MatchEvent
    {
        public int DestroyerId { get; private set; }
        public int DestroyedCardId { get; private set; }
        public Position FormerPosition { get; }
        
        public DestroyCause DestroyCause { get; private set; }

        public DestroyedEvent(int destroyerId, int destroyedCardId, Position formerPosition, DestroyCause destroyCause)
        {
            DestroyerId = destroyerId;
            DestroyedCardId = destroyedCardId;
            FormerPosition = formerPosition;
            DestroyCause = destroyCause;
        }
    }

    public class EnteredFieldEvent :MatchEvent
    {
        public int CardId { get; private set; }
        public int SideIndex { get; private set; }

        public EnteredFieldEvent(int cardId, int sideIndex)
        {
            CardId = cardId;
            SideIndex = sideIndex;
        }
    }

    public class ExitFieldEvent :MatchEvent
    {
        public int CardId { get; private set; }
        public int SideIndex { get; private set; }

        public ExitFieldEvent(int cardId, int sideIndex)
        {
            CardId = cardId;
            SideIndex = sideIndex;
        }
    }

    public class DrawnEvent : MatchEvent
    {
        public int DrawnCardId { get; private set; }
        public int DrawingSideIndex { get; private set; }
        

        public DrawnEvent(int drawnCardId, int drawingSideIndex)
        {
            DrawnCardId = drawnCardId;
            DrawingSideIndex = drawingSideIndex;
        }
    }

    public class MovedEvent :MatchEvent
    {
        public int MovedCardId { get; private set; }
        public Position OldPosition { get; private set; }
        public Position NewPosition{ get; private set; }

        public MovedEvent( int movedCardId, Position oldPosition, Position newPosition)
        {
            MovedCardId = movedCardId;
            OldPosition = oldPosition;
            NewPosition = newPosition;
        }
        
    }
    public class NormalSummonedEvent : MatchEvent
    {
        public int SummonedCardId { get; private set; }
        public int SummoningSideIndex { get; private set; }
        public Position SummonTargetPosition { get; private set; }
        
        public VerticalPushDirection Direction { get; private set; }

        public NormalSummonedEvent(int summonedCardId, int summoningSideIndex ,Position summonTargetPosition, VerticalPushDirection direction)
        {
            SummonedCardId = summonedCardId;
            SummoningSideIndex = summoningSideIndex;
            SummonTargetPosition = summonTargetPosition;
            Direction = direction;
        }
    }
    
    public class PushedEvent: MatchEvent
    {
        public int PushedCardId { get; private set; }
        public int PusherCardId { get; private set; }
        public PushedEvent(int pushedCardId, int pusherCardId)
        {
            PushedCardId = pushedCardId;
            PusherCardId = pusherCardId;
        }
        
    }

    public class SimpleSummonedEvent : MatchEvent
    {
        public int SummonedCardId { get; private set; }
        public Position SummonedPosition { get; private set; }

        public SimpleSummonedEvent(int summonedCardId, Position summonedPosition)
        {
            SummonedCardId = summonedCardId;
            SummonedPosition = summonedPosition;
        }
    }

    public class StandardLaneBattledEvent : MatchEvent
    {
        public int LaneIndex { get; private set; }
        public int AttackerSideIndex { get; private set; }
        
        public BattleType BattleType { get; private set; }


        public StandardLaneBattledEvent(int laneIndex, int attackerSideIndex, BattleType battleType)
        {
            LaneIndex = laneIndex;
            AttackerSideIndex = attackerSideIndex;
            BattleType = battleType;
        }
    }

    public class MatchEndedEvent : MatchEvent
    {
        public int WinnerSideIndex { get; }
        public bool IsTie { get; }

        public MatchEndedEvent(int winnerSideIndex, bool isTie = false)
        {
            WinnerSideIndex = winnerSideIndex;
            IsTie = isTie;
        }
    }

    public class EffectTriggeredEvent : MatchEvent
    {
        public int CardId { get; private set; }
        public int EffectId { get; private set; }
        
        public EffectTriggeredEvent(int cardId, int effectId)
        {
            CardId = cardId;
            EffectId = effectId;
        }
    }

    public class StatChangedEvent : MatchEvent
    {
        public int CardId { get; }
        public StatType StatType { get; }
        public int OldValue { get; }
        public int NewValue { get; }

        public StatChangedEvent(int cardId, StatType statType, int oldValue, int newValue)
        {
            CardId = cardId;
            StatType = statType;
            OldValue = oldValue;
            NewValue = newValue;
        }
    }

}