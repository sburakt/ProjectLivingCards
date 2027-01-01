using TCG.Model.Core;

namespace TCG.View.Events
{
    public class NormalSummonEvent : ViewEvent
    {
        public SummonPlacement Placement { get; }
        public PushedCardMove? Move { get; }
        public AbyssEjection? Ejection { get; }

        public NormalSummonEvent(SummonPlacement placement, PushedCardMove? move, AbyssEjection? ejection)
        {
            Placement = placement;
            Move = move;
            Ejection = ejection;
        }
    }

    public readonly struct SummonPlacement
    {
        public CardSnapshot Card { get; }
        public Position Destination { get; }

        public int HandId { get; }

        public SummonPlacement(CardSnapshot card, Position destination, int handId)
        {
            HandId = handId;
            Card = card;
            Destination = destination;
        }
    }

    public readonly struct PushedCardMove
    {
        public int CardId { get; }
        public Position Destination { get; }

        public PushedCardMove(int cardId, Position destination)
        {
            CardId = cardId;
            Destination = destination;
        }
    }

    public readonly struct AbyssEjection
    {
        public int CardId { get; }
        public Position Source { get; }

        public AbyssEjection(int cardId, Position source)
        {
            CardId = cardId;
            Source = source;
        }
    }
}
