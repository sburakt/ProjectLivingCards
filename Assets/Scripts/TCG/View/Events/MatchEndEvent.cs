using System.Collections.Generic;
using TCG.Model.Events;
using TCG.Presenter;

namespace TCG.View.Events
{
    public class MatchEndEvent : ViewEvent
    {
        public bool IsTie;
        public int WinnerSideIndex;
        public MatchEndEvent(List<EventSnapshot> group)
        {
            if (group[0].MatchEvent is MatchEndedEvent matchEndedEvent)
            {
                WinnerSideIndex = matchEndedEvent.WinnerSideIndex;
                IsTie = matchEndedEvent.IsTie;
            }
        }
    }
}