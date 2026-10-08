using System;
using TCG.Model.Events;
using UnityEngine;
using System.Collections;
namespace TCG.View.Animations
{
    public class StatChangedAnimation : MonoBehaviour, IAnimation<StatChangedEvent>
    {
        [SerializeField] CardViewRegistry CardViewRegistry;

        public void Play(StatChangedEvent statChangedEvent, Action onComplete)
        {
            CardView cardView = CardViewRegistry.GetCard(statChangedEvent.CardId);
            cardView.ChangeStat(statChangedEvent.StatType, statChangedEvent.NewValue);

            StartCoroutine(CompleteAfterDelay(onComplete));
        }

        private IEnumerator CompleteAfterDelay(Action onComplete)
        {
            yield return new WaitForSeconds(0.5f);
            onComplete?.Invoke();
        }
    }
}