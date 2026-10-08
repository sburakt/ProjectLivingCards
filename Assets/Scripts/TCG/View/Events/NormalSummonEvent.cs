using System.Collections.Generic;
using TCG.Model.Enums;
using TCG.Model.Events;
using TCG.Presenter;
using UnityEngine;

namespace TCG.View.Events
{
    public class NormalSummonEvent : ViewEvent
    {
        //private readonly int _summoningSideIndex;
        
        //private VerticalPushDirection _verticalPushDirection;
        public SimpleSummonedEvent SimpleSummonedEvent { get; private set; }
        public MovedEvent MovedEvent { get; private set; }
        public DestroyedEvent DestroyedEvent { get; private set; }

        public NormalSummonEvent(List<EventSnapshot> group)
        {
            if (group[0].MatchEvent is NormalSummonedEvent normalSummonedEvent)
            {
                //_summoningSideIndex = normalSummonedEvent.SummoningSideIndex;
                //_verticalPushDirection = normalSummonedEvent.Direction;
            }
            foreach (EventSnapshot eventSs in group)
            {

                if (eventSs.MatchEvent is MovedEvent movedEvent)
                {
                    MovedEvent = movedEvent;
                }

                else if (eventSs.MatchEvent is DestroyedEvent destroyedEvent)
                {
                    if (destroyedEvent.DestroyCause != DestroyCause.Push)
                        continue;
                    DestroyedEvent = destroyedEvent;
                }

                else if (eventSs.MatchEvent is SimpleSummonedEvent summonedEvent)
                {
                    SimpleSummonedEvent = summonedEvent;
                }
                else if (eventSs.MatchEvent is PushedEvent pushedEvent)
                {
                    //Debug.Log($"Pushed Event");
                }

                else if (eventSs.MatchEvent is EnteredFieldEvent)
                {
                    //Debug.Log($"Entered Field");
                }

                else if (eventSs.MatchEvent is NormalSummonedEvent)
                {
                    //Debug.Log($"NormalSummon");
                }
                else
                {
                    //Debug.Log($"different event {eventSs.MatchEvent.GetType().Name}");
                }
            }
        }
    }
}