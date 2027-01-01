using System;
using System.Collections;
using DG.Tweening;
using TCG.View.Events;
using UnityEngine;

namespace TCG.View.Animations
{
    public class SimpleSummonAnimation : MonoBehaviour, IAnimation<SummonPlacement>
    {
        [Header("Summon Animation")] 
        [SerializeField] public float summonDuration = 0.5f;
        [SerializeField] public float turnCardDuration = 0.3f;

        
        [Header("Dependencies")]
        [SerializeField] private CardViewRegistry cardViewRegistry;
        [SerializeField] private BoardView boardManager;

        public void Play(SummonPlacement simpleSummonedEvent, Action onComplete)
        {
            StartCoroutine(PlaySimpleSummon(simpleSummonedEvent, onComplete));
            
        }

        private IEnumerator PlaySimpleSummon(SummonPlacement summonEvent, Action onComplete)
        {
            FieldDisplay summonedField = boardManager.sideViews[summonEvent.Destination.SideIndex].fieldDisplay;
            HandView handView = boardManager.sideViews[summonEvent.Destination.SideIndex].handView;
            CellView summonedCell = summonedField.GetCell(summonEvent.Destination);
            CardView summonedCard = cardViewRegistry.Reveal(summonEvent.HandId, summonEvent.Card.InstanceId);
            summonedCard.MoveTo(summonedCell);
            handView.FanOut();
            yield return DOTween.Sequence()
                .Join(summonedCard.transform.DOLocalMove(Vector3.zero, summonDuration))
                .Join(summonedCard.transform.DOLocalRotateQuaternion(Quaternion.identity, turnCardDuration))
                .WaitForCompletion();
            summonedCard.SetData(summonEvent.Card);
            onComplete?.Invoke();
        }
    }
}