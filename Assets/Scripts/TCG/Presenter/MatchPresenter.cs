using System;
using System.Collections.Generic;
using TCG.Model.Core;
using TCG.Model.Enums;
using TCG.Model.Events;
using TCG.View;
using TCG.View.Events;

namespace TCG.Presenter
{
    public interface IPlayerInputController
    {
        void RequestInput(InputRequest request, Action<int> submitOption);
    }

    public class MatchPresenter
    {
        private readonly Match _match;
        private readonly IReadOnlyList<MatchView> _views;
        private readonly IReadOnlyList<IPlayerInputController> _controllers;
        private InputRequest _currentRequest;

        public MatchPresenter(Match match, IReadOnlyList<MatchView> views, IReadOnlyList<IPlayerInputController> controllers)
        {
            _match = match;
            _views = views;
            _controllers = controllers;
        }

        public void StartMatch()
        {
            _match.InitializeMatch();
            BoardSnapshot initialState = _match.GetSnapshot();
            foreach (MatchView view in _views)
                view.Sync(initialState);
            ContinueMatch();
        }

        private void ContinueMatch()
        {
            InputRequest inputRequest = null;
            List<EventSnapshot> eventSnapshots = new List<EventSnapshot>();
            do // do-while (inputRequest is null)
            {
                inputRequest = _match.Resolve();
                while (_match.VisibleEventQueue.Count > 0)
                {
                    MatchEvent e = _match.VisibleEventQueue.Dequeue();
                    CardSnapshot card = e switch
                    {
                        DrawnEvent draw => new CardSnapshot(draw.DrawnCardId, _match),
                        SimpleSummonedEvent summon => new CardSnapshot(summon.SummonedCardId, _match),
                        _ => null
                    };
                    eventSnapshots.Add(new EventSnapshot { MatchEvent = e, CardSnapshot = card });
                }
            } while (inputRequest is null);
            List<List<EventSnapshot>> groups = GroupEventSnapshots(eventSnapshots);
            string status = inputRequest.SideIndex is int activeSide
                ? $"Player {activeSide + 1} — {inputRequest.DisplayMessage}"
                : inputRequest.DisplayMessage;
            for (int viewer = 0; viewer < _views.Count; viewer++)
            {
                MatchView view = _views[viewer];
                foreach (var group in groups)
                {
                    ViewEvent viewEvent = CreateViewEvent(group, viewer);
                    if (viewEvent != null)
                        view.EnqueueNewEvent(viewEvent);
                }
                view.ShowState(status, _match.GetStringState(viewer));
            }

            if (inputRequest.SideIndex is int decidingSide)
            {
                _currentRequest = inputRequest;
                _controllers[decidingSide].RequestInput(inputRequest, option => SubmitInput(inputRequest, option));
            }
        }

        private static ViewEvent CreateViewEvent(List<EventSnapshot> group, int viewer)
        {
            MatchEvent primaryEvent = group[0].MatchEvent;
            return primaryEvent switch
            {
                DrawnEvent draw => CreateDrawEvent(draw, group, viewer),
                NormalSummonedEvent => CreateSummonEvent(group, viewer),
                StandardLaneBattledEvent => new StandardLaneBattleEvent(group),
                MatchEndedEvent => new MatchEndEvent(group),
                EffectTriggeredEvent => new EffectActivateEvent(group),
                _ => throw new NotImplementedException($"No ViewEvent mapping for {primaryEvent.GetType().Name}")
            };
        }
            
        private static DrawEvent CreateDrawEvent(DrawnEvent draw, List<EventSnapshot> group, int viewer)
        {
            var cards = new List<CardSnapshot>(group.Count);
            foreach (var entry in group)
                cards.Add(SnapshotProjector.Project(entry.CardSnapshot, viewer));
            return new DrawEvent(draw.DrawingSideIndex, cards.AsReadOnly());
        }

        private static NormalSummonEvent CreateSummonEvent(List<EventSnapshot> group, int viewer)
        {
            SummonPlacement? placement = null;
            PushedCardMove? move = null;
            AbyssEjection? ejection = null;
            foreach (var entry in group)
            {
                switch (entry.MatchEvent)
                {
                    case SimpleSummonedEvent summoned:
                        var card = SnapshotProjector.Project(entry.CardSnapshot, viewer);
                        placement = new SummonPlacement(card, summoned.SummonedPosition);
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

        private List<List<EventSnapshot>> GroupEventSnapshots(List<EventSnapshot> eventSnapshots)
        {
            List<List<EventSnapshot>> groups = new List<List<EventSnapshot>>();

            int currentGroupId = -1;

            foreach (EventSnapshot snapshot in eventSnapshots)
            {
                if (groups.Count == 0 || snapshot.MatchEvent.GroupId != currentGroupId)
                {
                    currentGroupId = snapshot.MatchEvent.GroupId;
                    groups.Add(new List<EventSnapshot>());
                }
                groups[^1].Add(snapshot);
            }
            return groups;
        }
        
        private void SubmitInput(InputRequest request, int optionIndex)
        {
            if (!ReferenceEquals(request, _currentRequest))
                return;

            _match.ReceiveInput(request, optionIndex);
            _currentRequest = null;
            ContinueMatch();
        }
    }
}
