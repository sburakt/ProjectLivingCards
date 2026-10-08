using System.Collections.Generic;
using TCG.Model.Events;
using TCG.Presenter;

namespace TCG.View.Events
{
    public interface IHasSequentialEvents
    {
        public IReadOnlyList<EventSnapshot> SequentialEvents { get; }
    }
}