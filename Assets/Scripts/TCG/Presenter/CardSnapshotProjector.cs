using TCG.Model.Enums;

namespace TCG.Presenter
{
    public static class SnapshotProjector
    {
        public static CardSnapshot Project(CardSnapshot snapshot, int viewerSideIndex)
        {
            bool hide = snapshot.State == CardState.InDeck
                || (snapshot.State == CardState.InHand && snapshot.ControllerSideIndex != viewerSideIndex);
            return hide ? CardSnapshot.Hidden(snapshot) : snapshot.Copy();
        }
    }
}