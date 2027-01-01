using System;
using System.Collections.Generic;
using TCG.Model.Core;
using TCG.Model.Events;
using TCG.Model.Enums;
using TCG.View.Events;

namespace TCG.Presenter
{
    public interface IPlayerInputController
    {
        void RequestInput(InputRequest request, Action<int> submitOption);
    }

    public interface IMatchOutput
    {
        void Sync(BoardSnapshot initialState);
        void EnqueueNewEvent(ViewEvent viewEvent);
        void ShowState(string status, string state);
    }

    public class MatchPresenter
    {
        private readonly Match _match;
        private readonly SnapshotProjector[] _projectors = { new(0), new(1) };
        private readonly IReadOnlyList<IMatchOutput> _views;
        private readonly IReadOnlyList<IPlayerInputController> _controllers;

        public MatchPresenter(Match match, IReadOnlyList<IMatchOutput> views, IReadOnlyList<IPlayerInputController> controllers)
        {
            _match = match;
            _views = views;
            _controllers = controllers;
        }

        public void StartMatch()
        {
            _match.InitializeMatch();
            foreach (var view in _views)
                view.Sync(new BoardSnapshot(_match));
            ContinueMatch();
        }

        private void ContinueMatch()
        {
            MatchResolution resolution;
            while ((resolution = _match.ResolveNext()) != null)
            {
                if (resolution.Events.Count == 0) continue;
                for (int viewer = 0; viewer < _views.Count; viewer++)
                {
                    var output = CreateViewEvent(resolution, viewer);
                    if (output != null) _views[viewer].EnqueueNewEvent(output);
                }
            }

            var request = _match.PendingInput;
            string status = request.SideIndex is int activeSide
                ? $"Player {activeSide + 1} — {request.DisplayMessage}"
                : request.DisplayMessage;
            for (int viewer = 0; viewer < _views.Count; viewer++)
                _views[viewer].ShowState(status, _match.GetStringState(viewer));

            if (request.SideIndex is int side)
                _controllers[side].RequestInput(request, option => SubmitInput(side, request.RequestId, option));
        }

        public bool SubmitInput(int side, int requestId, int optionIndex)
        {
            if (!_match.TrySubmit(side, requestId, optionIndex)) return false;
            ContinueMatch();
            return true;
        }

        private ViewEvent CreateViewEvent(MatchResolution resolution, int viewer)
        {
            var group = new List<EventSnapshot>(resolution.Events.Count);
            foreach (var fact in resolution.Events)
            {
                CardSnapshot card = fact switch
                {
                    DrawnEvent draw => new CardSnapshot(draw.DrawnCardId, _match),
                    SimpleSummonedEvent summon => new CardSnapshot(summon.SummonedCardId, _match),
                    _ => null
                };
                // Project a draw at its hand boundary even if a subsequent child
                // action moved the same card again before this chain finished.
                if (fact is DrawnEvent drawFact)
                {
                    card.State = CardState.InHand;
                    card.ControllerSideIndex = drawFact.DrawingSideIndex;
                }
                var projected = card == null ? null : _projectors[viewer].Project(card);
                // Effect groups also carry event payloads, including draws.
                var visible = fact is DrawnEvent drawn
                    ? new DrawnEvent(projected.InstanceId, drawn.DrawingSideIndex)
                    : fact;
                group.Add(new EventSnapshot
                {
                    MatchEvent = visible,
                    CardSnapshot = projected
                });
            }

            return resolution.Kind switch
            {
                ResolutionKind.Draw => CreateDrawEvent(group),
                ResolutionKind.NormalSummon => CreateSummonEvent(group, _projectors[viewer]),
                ResolutionKind.LaneBattle => new StandardLaneBattleEvent(group),
                ResolutionKind.MatchEnd => new MatchEndEvent(group),
                _ => new EffectActivateEvent(group)
            };
        }

        private static DrawEvent CreateDrawEvent(List<EventSnapshot> group)
        {
            var cards = new List<CardSnapshot>(group.Count);
            foreach (var entry in group) cards.Add(entry.CardSnapshot);
            return new DrawEvent(cards[0].ControllerSideIndex, cards.AsReadOnly());
        }

        private static NormalSummonEvent CreateSummonEvent(List<EventSnapshot> group, SnapshotProjector projector)
        {
            SummonPlacement? placement = null;
            PushedCardMove? move = null;
            AbyssEjection? ejection = null;
            foreach (var entry in group)
            {
                switch (entry.MatchEvent)
                {
                    case SimpleSummonedEvent summoned:
                        var card = entry.CardSnapshot;
                        placement = new SummonPlacement(card, summoned.SummonedPosition, projector.Reveal(card.InstanceId));
                        break;
                    case MovedEvent moved:
                        move = new PushedCardMove(moved.MovedCardId, moved.NewPosition);
                        break;
                    case DestroyedEvent destroyed when destroyed.DestroyCause == DestroyCause.Push:
                        ejection = new AbyssEjection(destroyed.DestroyedCardId, destroyed.FormerPosition);
                        break;
                }
            }
            return placement is SummonPlacement resolved
                ? new NormalSummonEvent(resolved, move, ejection)
                : null;
        }
    }
}
