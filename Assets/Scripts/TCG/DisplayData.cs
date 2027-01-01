using System.Collections.Generic;
using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Effects;
using TCG.Model.Enums;

namespace TCG
{
    public class CardSnapshot
    {
        public int InstanceId;
        public string CardId;
        public string CardName;
        public int Attack;
        public int Health;
        public int Cost;
        public CardState State;
        public int ControllerSideIndex;
        public bool IsHidden;
        public List<BuffSnapshot> Buffs;

        public CardSnapshot(RuntimeCard card, Match match)
        {
            InstanceId = card.InstanceId;
            CardId = card.StaticCard.CardId;
            CardName = CardId;
            Attack = card.CalculateStat(match,StatType.Attack);
            Health = card.CurrentHealth;
            Cost = card.CurrentCost;
            State = card.State;
            IsHidden = false;
            ControllerSideIndex = card.Controller.SideIndex;
            Buffs = new List<BuffSnapshot>();
        }
        
        public CardSnapshot(int cardId, Match match) : this(match.FindRuntimeCardById(cardId), match)
        {
            
        }
        
        private CardSnapshot(CardSnapshot cs)
        {
            InstanceId = cs.InstanceId;
            ControllerSideIndex = cs.ControllerSideIndex;
            State = cs.State;
            IsHidden = true;
        }
 
        public static CardSnapshot Hidden(CardSnapshot cs) => new CardSnapshot(cs);

        internal CardSnapshot Copy()
        {
            var copy = (CardSnapshot)MemberwiseClone();
            copy.Buffs = new List<BuffSnapshot>(Buffs);
            return copy;
        }
    }

    public class BuffSnapshot
    {
        public int SourceId;
        public int TargetId;
        public int BuffId;
        public int? StackCount;
    }

    public class SideSnapshot
    {
        public int LifePoints;
        public List<int> Hand;
        public int[] Field;

        public SideSnapshot(Side side)
        {
            LifePoints = side.LifePoints;
            Hand = new List<int>();
            for (int i = 0; i < side.Hand.Count; i++)
            {
                Hand.Add(side.Hand[i].InstanceId);
            }
            Field = new int[6];
            int j = 0;
            foreach (var cell in side.Field.GetCells())
            {
                if (cell.IsFull)
                    Field[j] = cell.Card.InstanceId;
                j++;
            }
        }
        
        public List<int> GetCardIds()
        {
            List<int> ids = new List<int>();
            ids.AddRange(Hand);
            foreach (int id in Field)
            {
                if (id != 0)
                    ids.Add(id);
            }
            return ids;
        }
    }
    
    
    
    public class BoardSnapshot
    {
        public SideSnapshot[] Sides;
        public int ActiveSideIndex;
        public List<BuffSnapshot> Buffs;

        public BoardSnapshot(Match match)
        {
            Sides = new SideSnapshot[]
            {
                new SideSnapshot(match.Sides[0]),
                new SideSnapshot(match.Sides[1])
            };
            ActiveSideIndex = match.ActiveSideIndex;
            Buffs = new List<BuffSnapshot>();
            foreach (Effect effect in match.EffectList)
            {
                if (effect is IBuff buff)
                {
                    Buffs.Add(new BuffSnapshot()
                    {
                        BuffId = buff.BuffId,
                        SourceId = buff.SourceInstanceId,
                        TargetId = buff.TargetInstanceId,
                        StackCount = buff.Stack
                    });
                }
            }
        }

    }
}
