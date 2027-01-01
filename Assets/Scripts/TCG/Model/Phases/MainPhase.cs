using System.Collections.Generic;
using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Actions;


namespace TCG.Model.Phases
{
    public class MainPhase : TurnPhase
    {
        public static readonly MainPhase Instance = new MainPhase();

        private MainPhase() : base()
        { }
    
        public override void Execute(Match match)
        {
            PlayerMove move = match.ConsumeMove();
            
            if (move == null)
            {
                match.RequestInput("Main Phase Input", GetLegalMoves(match));
                return;
            }
            if (move is PlayCardMove playCardMove)
            {
                PlayCardFromHand(match, playCardMove.CardInstanceId, playCardMove.Position);
                return;
            }
            if (move is EndTurnMove endTurnMove)
            {
                match.AdvancePhase();
                return;
            }
            //if (move is ActivateEffectMove activateEffectMove) {}
        }

        private List<PlayerMove> GetLegalMoves(Match match)
        {
            List<PlayerMove> moves = new List<PlayerMove>();
            // normal summon from hand
            foreach (RuntimeCard card in match.ActiveSide.Hand)
            {
                foreach (Cell cell in match.ActiveSide.Field.GetCells())
                {   
                    Position position = cell.Position;
                    int cardId = card.InstanceId;
                    if (!CanSummonToPosition(match, cardId, position)) continue;
                    moves.Add(new PlayCardMove(match.ActiveSideIndex, cardId, position));
                }
            }
            // end turn
            moves.Add(new EndTurnMove(match.ActiveSideIndex));
            return moves;
        }
        
        // will be make into a  another class for validating moves once the rules for the game finalized and will be more complex
        private bool CanSummonToPosition(Match match, int cardId, Position position)
        {
            // check if the card is still in hand
            RuntimeCard card = match.FindRuntimeCardById(cardId);
            if (card == null || card.State != Enums.CardState.InHand || card.Controller != match.ActiveSide)
                return false;
            // check if the card can be played in the side
            // later some card might be played for the enemy side
            if (position.SideIndex != match.ActiveSideIndex)
                return false;
            // Full lanes are legal. The summon pushes and may eject the far card.
            return position.LaneIndex >= 0 && position.LaneIndex < match.ActiveSide.Field.Lanes.Length;
        }

        public override TurnPhase GetNextPhase()
        {
            return BattlePhase.Instance;
        }
        
        private void PlayCardFromHand(Match match, int instanceId, Position position)
        {
            if (CanSummonToPosition(match, instanceId, position))
                match.PushAction(new NormalSummonAction(match.ActiveSideIndex, instanceId, position));
        }
    }
}
