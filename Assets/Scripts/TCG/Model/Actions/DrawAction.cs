using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Enums;
using TCG.Model.Events;

namespace TCG.Model.Actions
{
    public class DrawAction : MatchAction
    {
        public override ResolutionKind Kind => ResolutionKind.Draw;

        private readonly int _drawingSideIndex;

        private readonly int _count;

        public DrawAction(int drawingSideIndex, int count = 1)
        {
            _drawingSideIndex = drawingSideIndex;
            _count = count;
        }

        public override void Execute(Match match)
        {
            Side side = match.Sides[_drawingSideIndex];
            for (int i = 0; i < _count && side.Deck.Count > 0; i++)
            {
                RuntimeCard card = side.Deck[^1];
                side.Deck.RemoveAt(side.Deck.Count - 1);
                side.Hand.Add(card);
                card.SetState(CardState.InHand);
                match.EnqueueEvent(new DrawnEvent(card.InstanceId, _drawingSideIndex));
            }
        }
    }
}
