using System;
using System.Collections.Generic;
using TCG.Model.Cards;
using TCG.Model.Effects;
using TCG.Model.Events;
using TCG.Model.Phases;
using TCG.Model.Actions;

using System.Linq;
using TCG.Model.Enums;

namespace TCG.Model.Core
{
    public class Match
    {
        // match vars
        private int _nextInstanceID = 1;
        private int _nextRequestId = 1;
        private MatchEndedEvent _outcome;
        private readonly Dictionary<int, RuntimeCard> _cards = new();
        private readonly Player[] _players = new Player[2];

        // side variables
        private readonly Side[] _sides = new Side[2];
        public IReadOnlyList<Side> Sides => _sides;
        public int ActiveSideIndex { get; private set; } = 0;
        public Side ActiveSide => _sides[ActiveSideIndex];
        public Side OpponentSide => _sides[ActiveSideIndex ^ 1];

        // abyss
        public readonly Abyss Abyss = new Abyss();
        // phase variables
        private TurnPhase _currentPhase;
        private int _turnCount = 1;
        public int CurrentPhaseStep;

        // gameplay variables
        private readonly List<Effect> _effects = new List<Effect>();
        public IReadOnlyList<Effect> EffectList => _effects;
        private readonly ActionResolver _resolver = new();

        internal void PushAction(MatchAction action) => _resolver.Push(action);
        internal void EnqueueEvent(MatchEvent fact) => _resolver.Record(fact);
        internal void AddEffect(Effect effect) => _effects.Add(effect);

        internal void RemoveTerminatedEffects()
        {
            _effects.RemoveAll(effect => effect.ShouldTerminate(this));
        }

        public InputRequest PendingInput { get; private set; }
        private PlayerMove _pendingMove;

        internal void RequestInput(string prompt, List<PlayerMove> moves)
        {
            if (PendingInput != null || _resolver.HasWork || _resolver.IsResolving)
                throw new InvalidOperationException("Input requires an idle match.");
            PendingInput = new InputRequest(_nextRequestId++, ActiveSideIndex, prompt, moves.AsReadOnly());
        }

        // The host supplies the side bound to the connection. Only the request ID
        // and option index come from a remote client. Resolve the move locally.
        public bool TrySubmit(int side, int requestId, int optionIndex)
        {
            var request = PendingInput;
            if (request == null || request.Type != InputRequestType.SelectMove ||
                request.SideIndex != side || request.RequestId != requestId ||
                optionIndex < 0 || optionIndex >= request.LegalMoves.Count)
                return false;

            _pendingMove = request.LegalMoves[optionIndex];
            PendingInput = null;
            _resolver.ResetBudget();
            return true;
        }

        internal PlayerMove ConsumeMove()
        {
            PlayerMove temp = _pendingMove;
            _pendingMove = null;
            return temp;
        }

        public Match(Player p1, Player p2)
        {
            _players[0] = p1;
            _players[1] = p2;
            _sides[0] = new Side(0);
            _sides[1] = new Side(1);
        }


        public void InitializeMatch()
        {
            if (_currentPhase != null) throw new InvalidOperationException("Match already initialized.");
            for (int i = 0; i < 2; i++)
            {
                _sides[i].Deck = CreateRuntimeCards(_players[i].PersistentDeck, _sides[i]);
            }

            ChangePhase(SetupPhase.Instance);
        }

        // Returns one complete chain, or null at a decision boundary. Callers can
        // capture the board here before the next ability changes it.
        public MatchResolution ResolveNext()
        {
            if (_resolver.IsResolving) throw new InvalidOperationException("Recursive resolution.");
            while (PendingInput == null)
            {
                if (_resolver.HasWork) return _resolver.RunNext(this);
                if (_outcome != null)
                {
                    PendingInput = InputRequest.GameOver;
                    return _resolver.Finish(_outcome);
                }
                _resolver.CheckBudget(_currentPhase.GetType().Name);
                _currentPhase.Execute(this);
            }
            return null;
        }

        public void PassTurn()
        {
            ActiveSideIndex = ActiveSideIndex ^ 1;
            ChangePhase(DrawPhase.Instance);
            _turnCount++;
        }

        public void AdvancePhase()
        {
            // Get the next phase from the current state
            TurnPhase nextPhase = _currentPhase.GetNextPhase();

            // Use ChangePhase to ensure Exit() and Enter() run!
            ChangePhase(nextPhase);
        }

        private void ChangePhase(TurnPhase newPhase)
        {
            _currentPhase?.Exit(this);
            _currentPhase = newPhase;
            _currentPhase?.Enter(this);
        }

        public Cell GetCell(Position position)
        {
            Cell cell = position.IsFront ?
                _sides[position.SideIndex].Field.Lanes[position.LaneIndex].FrontCell:
                _sides[position.SideIndex].Field.Lanes[position.LaneIndex].BackCell;
            return cell;
        }
                
        // for test only
        public string GetStringState(int viewerSideIndex)
        {
            string state = "=== CURRENT GAME STATE ===\n";

            for (int i = 0; i < 2; i++)
            {
                Side side = _sides[i];

                string handCards = i == viewerSideIndex
                    ? string.Join(", ", side.Hand.Select(c => c.StaticCard.CardId))
                    : "Hidden";

                state += $"[Player {i + 1}] {(i == ActiveSideIndex ? "(ACTIVE)" : "")}\n";
                state += $"Life Points: {side.LifePoints} \n";
                state += $"Deck: {side.Deck.Count} cards\n";
                state += $"Hand ({side.Hand.Count}): {handCards}\n";
                state += $"Graveyard: {side.Graveyard.Count}\n\n";
            }

            state += "==========================";

            return state;
        }

        internal void EndMatch(MatchEndedEvent result) => _outcome ??= result;

        public RuntimeCard FindRuntimeCardById(int targetId) =>
            _cards.TryGetValue(targetId, out var card) ? card : null;

        private List<RuntimeCard> CreateRuntimeCards(List<PersistentCard> persistentCards, Side side)
        {
            List<RuntimeCard> runtimeCards = new();
            foreach (var persistentCard in persistentCards)
            {
                RuntimeCard runtimeCard = new RuntimeCard(_nextInstanceID++, persistentCard, side, side);
                _cards.Add(runtimeCard.InstanceId, runtimeCard);
                runtimeCards.Add(runtimeCard);
            }

            return runtimeCards;
        }

    }
}