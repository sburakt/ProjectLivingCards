using System.Collections.Generic;

namespace TCG.View.Events
{
    public class DrawEvent : ViewEvent
    {
        public int DrawingSideIndex { get; }
        public IReadOnlyList<CardSnapshot> Cards { get; }

        public DrawEvent(int drawingSideIndex, IReadOnlyList<CardSnapshot> cards)
        {
            DrawingSideIndex = drawingSideIndex;
            Cards = cards;
        }
    }
}
