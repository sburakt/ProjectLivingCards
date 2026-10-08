using System;
using System.Collections;
using DG.Tweening;
using TCG.Model.Events;
using UnityEngine;

namespace TCG.View.Animations
{
    public class PushMoveAnimation: MonoBehaviour, IAnimation<MovedEvent>
    {
        [Header("Push Animation")]
        [SerializeField] private float pushDuration = 0.3f;

        [Header("Dependencies")]
        [SerializeField] private CardViewRegistry cardViewRegistry;
        [SerializeField] private BoardView boardManager;

        public void Play(MovedEvent movedEvent, Action onComplete)
        {
            StartCoroutine(PlayPushMove(movedEvent, onComplete));
        }

        private IEnumerator PlayPushMove(MovedEvent movedEvent, Action onComplete)
        {
            CardView cardView =
                cardViewRegistry.GetCard(movedEvent.MovedCardId);

            FieldDisplay field =
                boardManager.sideViews[movedEvent.NewPosition.SideIndex].fieldDisplay;

            CellView targetCell =
                field.GetCell(movedEvent.NewPosition);

            targetCell.AddCard(cardView);

            yield return cardView.transform
                .DOLocalMove(Vector3.zero, pushDuration)
                .WaitForCompletion();

            onComplete?.Invoke();
        }
    }
}
