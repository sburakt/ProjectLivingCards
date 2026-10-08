using System;
using System.Collections;
using DG.Tweening;
using TCG.Model.Events;
using UnityEngine;

namespace TCG.View.Animations
{
    public class SimpleSummonAnimation : MonoBehaviour, IAnimation<SimpleSummonedEvent>
    {
        [Header("Summon Animation")] 
        [SerializeField] public float summonDuration = 0.5f;
        [SerializeField] public float turnCardDuration = 0.3f;

        
        [Header("Dependencies")]
        [SerializeField] private CardViewRegistry cardViewRegistry;
        [SerializeField] private BoardView boardManager;

        public void Play(SimpleSummonedEvent simpleSummonedEvent, Action onComplete)
        {
            StartCoroutine(PlaySimpleSummon(simpleSummonedEvent, onComplete));
            
        }

        private IEnumerator PlaySimpleSummon(SimpleSummonedEvent summonEvent, Action onComplete)
        {
            FieldDisplay summonedField = boardManager.sideViews[summonEvent.SummonedPosition.SideIndex].fieldDisplay;
            HandView handView = boardManager.sideViews[summonEvent.SummonedPosition.SideIndex].handView;
            CellView summonedCell = summonedField.GetCell(summonEvent.SummonedPosition);
            CardView summonedCard = cardViewRegistry.GetCard(summonEvent.SummonedCardId);
            summonedCard.MoveTo(summonedCell);
            handView.FanOut();
            yield return DOTween.Sequence()
                .Join(summonedCard.transform.DOLocalMove(Vector3.zero, summonDuration))
                .Join(summonedCard.transform.DOLocalRotateQuaternion(Quaternion.identity, turnCardDuration))
                .WaitForCompletion();
            onComplete?.Invoke();
        }
    }
}