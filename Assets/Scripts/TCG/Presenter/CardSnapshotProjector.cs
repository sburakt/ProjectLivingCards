using TCG.Model.Cards;
using TCG.Model.Enums;

namespace TCG.Presenter
{
    /// <summary>
    /// The ONLY place that decides what a viewer may see.
    /// Every CardSnapshot that reaches the view (event snapshots, BoardSnapshot
    /// hand/deck entries, initial sync) must go through Project.
    /// </summary>
    public static class SnapshotProjector
    {
        public static CardSnapshot Project(CardSnapshot snapshot, int viewerSideIndex, bool revealAll = false)
        {
            if (snapshot == null) return null;
            if (revealAll) return snapshot; // debug / hot-seat testing

            bool inPrivateZone = snapshot.State == CardState.InHand || snapshot.State == CardState.InDeck;

            bool hide = inPrivateZone && snapshot.ControllerSideIndex != viewerSideIndex;
            return hide ? CardSnapshot.Hidden(snapshot) : snapshot;
        }
    }
}