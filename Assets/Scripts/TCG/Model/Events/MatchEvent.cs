using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Enums;

namespace TCG.Model.Events
{
    public abstract class MatchEvent
    {
        public int GroupId { get; set; }
        public int IntroducedCardId = 0;
    }
    
    public class AttackedCardEvent :MatchEvent
    {
        public int AttackerCardId { get; private set; }
        public int DefenderCardId { get; private set; }

        public AttackedCardEvent(int attackerCardId, int defenderCardId, int groupId)
        {
            AttackerCardId = attackerCardId;
            DefenderCardId = defenderCardId;
            GroupId = groupId;
        }   
    }

    public class AttackedSideEvent :MatchEvent
    {
        public int AttackerCardId { get; private set; }
        public int DefenderSideIndex { get; private set; }

        public AttackedSideEvent(int attackerCardId, int defenderSideIndex, int groupId)
        {
            AttackerCardId = attackerCardId;
            DefenderSideIndex = defenderSideIndex;
            GroupId = groupId;
        }
    }

    public class DamagedSideEvent : MatchEvent
    {
        public int AttackerId { get; private set; }
        public int DamagedSideIndex { get; private set; }
        public int DamageAmount { get; private set; }
        public DamageType DamageType { get; private set; }
        
        public DamagedSideEvent(int attackerId, int damagedSideIndex, int damageAmount, DamageType damageType, int groupId)
        {
            AttackerId = attackerId;
            DamagedSideIndex = damagedSideIndex;
            DamageAmount = damageAmount;
            DamageType = damageType;
            GroupId = groupId;
        }
    }

    public class DamagedCardEvent :MatchEvent
    {
        public int AttackerId { get; private set; }
        public int DamagedCardId { get; private set; }
        public int DamageAmount { get; private set; }
        
        public DamageType DamageType { get; private set; }

        public DamagedCardEvent(int attackerId, int damagedCardId, int damageAmount, DamageType damageType, int groupId)
        {
            AttackerId = attackerId;
            DamagedCardId = damagedCardId;
            DamageAmount = damageAmount;
            DamageType = damageType;
            GroupId = groupId;
        }
    }

    public class DestroyedEvent : MatchEvent
    {
        public int DestroyerId { get; private set; }
        public int DestroyedCardId { get; private set; }
        
        public DestroyCause DestroyCause { get; private set; }

        public DestroyedEvent(int destroyerId, int destroyedCardId, DestroyCause destroyCause, int groupId)
        {
            DestroyerId = destroyerId;
            DestroyedCardId = destroyedCardId;
            DestroyCause = destroyCause;
            GroupId = groupId;
        }
    }

    public class EnteredFieldEvent :MatchEvent
    {
        public int CardId { get; private set; }
        public int SideIndex { get; private set; }

        public EnteredFieldEvent(int cardId, int sideIndex, int groupId)
        {
            CardId = cardId;
            SideIndex = sideIndex;
            GroupId = groupId;
            IntroducedCardId = cardId;
        }
    }

    public class ExitFieldEvent :MatchEvent
    {
        public int CardId { get; private set; }
        public int SideIndex { get; private set; }

        public ExitFieldEvent(int cardId, int sideIndex, int groupId)
        {
            CardId = cardId;
            SideIndex = sideIndex;
            GroupId = groupId;
            IntroducedCardId = cardId;
        }
    }

    public class DrawnEvent : MatchEvent
    {
        public int DrawnCardId { get; private set; }
        public int DrawingSideIndex { get; private set; }
        

        public DrawnEvent(int drawnCardId, int drawingSideIndex, int groupId)
        {
            DrawnCardId = drawnCardId;
            DrawingSideIndex = drawingSideIndex;
            GroupId = groupId;
            IntroducedCardId = drawnCardId;
        }
    }

    public class MovedEvent :MatchEvent
    {
        public int MovedCardId { get; private set; }
        public Position OldPosition { get; private set; }
        public Position NewPosition{ get; private set; }

        public MovedEvent( int movedCardId, Position oldPosition, Position newPosition, int groupId)
        {
            MovedCardId = movedCardId;
            OldPosition = oldPosition;
            NewPosition = newPosition;
            GroupId = groupId;
        }
        
    }
    public class NormalSummonedEvent : MatchEvent
    {
        public int SummonedCardId { get; private set; }
        public int SummoningSideIndex { get; private set; }
        public Position SummonTargetPosition { get; private set; }
        
        public VerticalPushDirection Direction { get; private set; }

        public NormalSummonedEvent(int summonedCardId, int summoningSideIndex ,Position summonTargetPosition, VerticalPushDirection direction, int groupId)
        {
            SummonedCardId = summonedCardId;
            SummoningSideIndex = summoningSideIndex;
            SummonTargetPosition = summonTargetPosition;
            GroupId = groupId;
            IntroducedCardId = summonedCardId;
            Direction = direction;
        }
    }
    
    public class PushedEvent: MatchEvent
    {
        public int PushedCardId { get; private set; }
        public int PusherCardId { get; private set; }
        public PushedEvent(int pushedCardId, int pusherCardId, int groupId)
        {
            PushedCardId = pushedCardId;
            PusherCardId = pusherCardId;
            GroupId = groupId;
        }
        
    }

    public class SimpleSummonedEvent : MatchEvent
    {
        public int SummonedCardId { get; private set; }
        public Position SummonedPosition { get; private set; }

        public SimpleSummonedEvent(int summonedCardId, Position summonedPosition, int groupId)
        {
            SummonedCardId = summonedCardId;
            SummonedPosition = summonedPosition;
            GroupId = groupId;
            IntroducedCardId = summonedCardId;
        }
    }

    public class StandardLaneBattledEvent : MatchEvent
    {
        public int LaneIndex { get; private set; }
        public int AttackerSideIndex { get; private set; }
        
        public BattleType BattleType { get; private set; }


        public StandardLaneBattledEvent(int laneIndex, int attackerSideIndex, BattleType battleType ,int groupId)
        {
            LaneIndex = laneIndex;
            AttackerSideIndex = attackerSideIndex;
            BattleType = battleType;
            GroupId = groupId;
        }
    }

    public class MatchEndedEvent : MatchEvent
    {
        public int  WinnerSideIndex;
        public bool IsTie;

        public MatchEndedEvent(int winnerSideIndex, int groupId, bool isTie = false)
        {
            WinnerSideIndex = winnerSideIndex;
            IsTie = isTie;
            GroupId = groupId;
        }
    }

    public class EffectTriggeredEvent : MatchEvent
    {
        public int CardId { get; private set; }
        public int EffectId { get; private set; }
        
        public EffectTriggeredEvent(int cardId, int effectId, int groupId)
        {
            CardId = cardId;
            EffectId = effectId;
            GroupId = groupId;
        }
    }

    public class StatChangedEvent : MatchEvent
    {
        public int CardId;
        public StatType StatType;
        public int OldValue;
        public int NewValue;

        public StatChangedEvent(int cardId, StatType statType, int oldValue, int newValue, int groupId)
        {
            CardId = cardId;
            StatType = statType;
            OldValue = oldValue;
            NewValue = newValue;
            GroupId = groupId;
        }
    }

}