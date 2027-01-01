using System.Collections.Generic;
using TCG.Model.Events;


namespace TCG.Presenter
{
    public struct EventSnapshot
    {
        public MatchEvent MatchEvent;
        public CardSnapshot CardSnapshot;
    }
}