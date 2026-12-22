using System;
using System.Collections;
using DG.Tweening;
using TCG.View.Events;
using UnityEngine;

namespace TCG.View.Animations
{
    public class PushMoveAnimation: MonoBehaviour, IAnimation<PushedCardMove>
    {
        [Header("Push Animation")]
        [SerializeField] private float pushDuration = 0.3f;

        [Header("Dependencies")]
        [SerializeField] private CardViewRegistry cardViewRegistry;
        [SerializeField] private BoardView boardManager;

        public void Play(PushedCardMove movedEvent, Action onComplete)
        {
            StartCoroutine(PlayPushMove(movedEvent, onComplete));
        }

        private IEnumerator PlayPushMove(PushedCardMove movedEvent, Action onComplete)
        {
            CardView cardView =
                cardViewRegistry.GetCard(movedEvent.CardId);

            FieldDisplay field =
                boardManager.sideViews[movedEvent.Destination.SideIndex].fieldDisplay;

            CellView targetCell =
                field.GetCell(movedEvent.Destination);

            cardView.MoveTo(targetCell);

            yield return cardView.transform
                .DOLocalMove(Vector3.zero, pushDuration)
                .WaitForCompletion();

            onComplete?.Invoke();
        }
    }
}
