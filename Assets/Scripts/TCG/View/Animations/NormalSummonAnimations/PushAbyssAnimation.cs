using System;
using System.Collections;
using DG.Tweening;
using TCG.Model.Enums;
using TCG.Model.Events;
using UnityEngine;

namespace TCG.View.Animations
{
    public class PushAbyssAnimation : MonoBehaviour, IAnimation<DestroyedEvent>
    {
        [Header("Animation")]
        [SerializeField] private float moveToAbyssDuration = 0.3f;
        
        [Header("Dependencies")]
        [SerializeField] CardViewRegistry CardViewRegistry;
        [SerializeField] AbyssAreaView AbyssAreaView;
        
        public void Play(DestroyedEvent destroyedEvent, Action onComplete)
        {
            StartCoroutine(PlayPushAbyss(destroyedEvent, onComplete));
        }

        private IEnumerator PlayPushAbyss(DestroyedEvent destroyedEvent, Action onComplete)
        {
            CardView pushedCard = CardViewRegistry.GetCard(destroyedEvent.DestroyedCardId);

            if (pushedCard.CurrentViewContainer is not CellView cellView)
                throw new InvalidOperationException($"Card {destroyedEvent.DestroyedCardId} is not in a CellView when pushed to Abyss.");

            int laneIndex = cellView.Position.LaneIndex;
            AbyssCellView abyssCell;
            if (cellView.Position.IsFront)
                abyssCell = AbyssAreaView.abyssCellsMid[laneIndex];
            else
                abyssCell = AbyssAreaView.AbyssCellsSide[cellView.Position.SideIndex][laneIndex];
            pushedCard.MoveTo(abyssCell);
            
            yield return pushedCard.transform
                .DOLocalMove(Vector3.zero, moveToAbyssDuration)
                .WaitForCompletion();
            
            onComplete?.Invoke();
        }
    }
}