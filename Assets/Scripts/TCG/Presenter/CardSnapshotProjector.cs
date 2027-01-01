using System.Collections.Generic;
using TCG.Model.Enums;

namespace TCG.Presenter
{
    // A projector belongs to one viewer in one match. Hidden hand cards get
    // temporary handles so drawing a card never exposes its deck instance ID.
    public sealed class SnapshotProjector
    {
        private readonly int _viewer;
        private readonly Dictionary<int, int> _hidden = new();
        private int _nextHandle = -1;

        public SnapshotProjector(int viewer) => _viewer = viewer;

        public CardSnapshot Project(CardSnapshot snapshot)
        {
            bool hide = snapshot.State == CardState.InDeck ||
                (snapshot.State == CardState.InHand && snapshot.ControllerSideIndex != _viewer);
            if (!hide) return snapshot.Copy();

            if (!_hidden.TryGetValue(snapshot.InstanceId, out int handle))
                _hidden.Add(snapshot.InstanceId, handle = _nextHandle--);
            var hidden = CardSnapshot.Hidden(snapshot);
            hidden.InstanceId = handle;
            return hidden;
        }

        public int Reveal(int cardId)
        {
            if (!_hidden.TryGetValue(cardId, out int handle)) return cardId;
            _hidden.Remove(cardId);
            return handle;
        }
    }
}
