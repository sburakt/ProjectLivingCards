using System;
using System.Collections.Generic;
using TCG.Model.Actions;
using TCG.Model.Cards;
using TCG.Model.Effects;
using TCG.Model.Enums;
using TCG.Model.Events;

namespace TCG.Model.Core
{
    internal sealed class ActionResolver
    {
        private readonly Stack<MatchAction> _actions = new();
        private readonly Queue<(IReactiveEffect effect, MatchEvent cause)> _triggers = new();
        private List<MatchEvent> _events;
        private int _nextId = 1;
        private int _steps;

        public bool HasWork => _actions.Count > 0 || _triggers.Count > 0;
        public bool IsResolving => _events != null;

        public void Push(MatchAction action) => _actions.Push(action);

        public void Record(MatchEvent fact)
        {
            if (!IsResolving) throw new InvalidOperationException("Events require an active resolution.");
            _events.Add(fact);
        }

        public void ResetBudget() => _steps = 0;

        public void CheckBudget(string operation)
        {
            if (++_steps > 10000)
                throw new InvalidOperationException($"Resolution {_nextId} exceeded the decision budget during {operation}.");
        }

        public MatchResolution Finish(MatchEndedEvent result) =>
            new MatchResolution(_nextId++, ResolutionKind.MatchEnd, new List<MatchEvent> { result });

        public MatchResolution RunNext(Match match)
        {
            // Existing siblings (opening hands) are separate roots. Only work added
            // by this root belongs to its chain. Reactions always run FIFO.
            int depth = _actions.Count;
            var before = new List<(RuntimeCard card, int attack)>();
            foreach (var side in match.Sides)
                foreach (var card in side.GetCardsInField())
                    before.Add((card, card.CalculateStat(match, StatType.Attack)));

            _events = new List<MatchEvent>();
            ResolutionKind kind;
            if (_triggers.Count > 0)
            {
                var (effect, cause) = _triggers.Dequeue();
                kind = ResolutionKind.Trigger;
                CheckBudget(effect.GetType().Name);
                effect.React(match, cause);
            }
            else
            {
                depth--;
                kind = _actions.Peek().Kind;
            }

            while (_actions.Count > depth)
            {
                var action = _actions.Pop();
                CheckBudget(action.GetType().Name);
                action.Execute(match);
            }

            match.RemoveTerminatedEffects();
            foreach (var (card, attack) in before)
            {
                if (card.State != CardState.OnBoard) continue;
                int current = card.CalculateStat(match, StatType.Attack);
                if (attack != current)
                    Record(new StatChangedEvent(card.InstanceId, StatType.Attack, attack, current));
            }

            // Eligibility is a read-only query on the completed board. No callbacks
            // execute gameplay while the listener collection is being enumerated.
            foreach (var fact in _events)
                foreach (var listener in match.EffectList)
                    if (listener is IReactiveEffect effect && effect.CanTrigger(match, fact))
                        _triggers.Enqueue((effect, fact));

            var result = new MatchResolution(_nextId++, kind, _events);
            _events = null;
            return result;
        }
    }
}
