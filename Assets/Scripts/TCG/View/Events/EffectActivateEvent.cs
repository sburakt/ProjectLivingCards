using System.Collections.Generic;
using TCG.Model.Events;
using TCG.Presenter;

namespace TCG.View.Events
{
    public class EffectActivateEvent : ViewEvent, IHasSequentialEvents
    {
        public int CardId { get; }
        public int EffectId { get; }
        public IReadOnlyList<EventSnapshot> SequentialEvents { get; }
        public EffectActivateEvent(List<EventSnapshot> group)
        {
            SequentialEvents = group;
            switch (group[0].MatchEvent)
            {
                case EffectTriggeredEvent triggered:
                    CardId = triggered.CardId;
                    EffectId = triggered.EffectId;
                    break;
                //case EffectActivatedEvent activated:
                //    CardId = activated.CardId;
                //    EffectId = activated.EffectId;
                //    break;
            }
        }

    }
}