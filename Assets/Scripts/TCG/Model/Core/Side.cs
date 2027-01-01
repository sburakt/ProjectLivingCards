using System.Collections.Generic;
using TCG.Model.Cards;

namespace TCG.Model.Core
{
    public class Side
    {
        public readonly int SideIndex;
        public int LifePoints { get; set; }
        public Field Field { get; private set; }
        public List<RuntimeCard> Deck; // { get; private set; }
        public List<RuntimeCard> Hand { get; private set; }
        public List<RuntimeCard> Graveyard { get; private set; }

        public Side(int sideIndex)
        {
            SideIndex = sideIndex;
            LifePoints = 40;
            Field = new Field(sideIndex);
            Deck = new List<RuntimeCard>();
            Hand = new List<RuntimeCard>();
            Graveyard = new List<RuntimeCard>();
        }

        public IEnumerable<RuntimeCard> GetCardSlotsInField()
        {
            for (int i = 0; i < 2; i++)
            {
                foreach (Lane lane in Field.Lanes)
                {
                    yield return i==0? lane.FrontCard: lane.BackCard;
                }
            }
        }

        public IEnumerable<RuntimeCard> GetCardsInField()
        {
            foreach (Lane lane in Field.Lanes)
            {
                if (lane.FrontCard != null)
                    yield return lane.FrontCard;
                
                if (lane.BackCard != null)
                    yield return lane.BackCard;
            }
        }
    }
}
