using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Effects;
using TCG.Model.Enums;
using TCG.Model.Events;

namespace TCG.Model.Actions
{
    public class NormalSummonAction : MatchAction
    {
        public override ResolutionKind Kind => ResolutionKind.NormalSummon;

        private readonly int _cardId;
        private readonly Position _position;
        private readonly int _summonerSideIndex;

        public NormalSummonAction(int summonerSideIndex, int cardId, Position position)
        {
            _summonerSideIndex = summonerSideIndex;
            _cardId = cardId;
            _position = position;
        }

        public override void Execute(Match match)
        {
            RuntimeCard card = match.FindRuntimeCardById(_cardId);
            
            // fizzle checks
            if (card == null || card.State != CardState.InHand || card.Controller.SideIndex != _summonerSideIndex ||
                _position.SideIndex != _summonerSideIndex)
                return;

            Cell cell = match.GetCell(_position);
            SimpleSummonFromHandAction simpleSummonFromHandAction = new SimpleSummonFromHandAction(_cardId, _position);
            match.PushAction(simpleSummonFromHandAction);

            VerticalPushDirection pushDirection;
            if (_position.IsFront)
                pushDirection = VerticalPushDirection.Back;
            else
                pushDirection = VerticalPushDirection.Front;
            if (cell.IsFull)
            {
                int toBePushedCardId = cell.Card.InstanceId;
                VerticalPushAction verticalPushAction = new VerticalPushAction(_cardId, toBePushedCardId, pushDirection);
                match.PushAction(verticalPushAction);
            }
            // event
            match.EnqueueEvent(new NormalSummonedEvent(_cardId, _summonerSideIndex, _position, pushDirection));
        }
    }
}