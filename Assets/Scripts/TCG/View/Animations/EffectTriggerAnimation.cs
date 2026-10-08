using System;
using System.Collections;
using TCG.Model.Events;
using UnityEngine;
using UnityEngine.Serialization;

namespace TCG.View.Animations
{
    public class EffectTriggerAnimation: MonoBehaviour, IAnimation<EffectTriggeredEvent>
    {
        [SerializeField] private CardViewRegistry cardViewRegistry;
        [SerializeField] private FlashCardScreen flashCardCardScreen; 
        [SerializeField] private float flashDuration = 1.5f;

        
        public void Play(EffectTriggeredEvent effectTriggeredEvent, Action onComplete)
        {
            StartCoroutine(FlashRoutine(effectTriggeredEvent, onComplete));
        }

        private IEnumerator FlashRoutine(EffectTriggeredEvent effectTriggeredEvent, Action onComplete)
        {
            CardSnapshot cardSnapshot = cardViewRegistry.GetCard(effectTriggeredEvent.CardId).CardSnapshot;
            flashCardCardScreen.SetData(cardSnapshot);
            flashCardCardScreen.gameObject.SetActive(true);

            yield return new WaitForSeconds(flashDuration);

            flashCardCardScreen.gameObject.SetActive(false);
            onComplete?.Invoke();
        }
    }
}