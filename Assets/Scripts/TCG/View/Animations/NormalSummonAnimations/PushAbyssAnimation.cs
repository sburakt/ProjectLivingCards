using System;
using System.Collections;
using DG.Tweening;
using TCG.Model.Core;
using TCG.View.Events;
using UnityEngine;

namespace TCG.View.Animations
{
    public class PushAbyssAnimation : MonoBehaviour, IAnimation<AbyssEjection>
    {
        [Header("Animation")]
        [SerializeField] private float moveToAbyssDuration = 0.3f;
        
        [Header("Dependencies")]
        [SerializeField] CardViewRegistry CardViewRegistry;
        [SerializeField] AbyssAreaView AbyssAreaView;
        
        public void Play(AbyssEjection ejection, Action onComplete)
        {
            StartCoroutine(PlayPushAbyss(ejection, onComplete));
        }

        private IEnumerator PlayPushAbyss(AbyssEjection ejection, Action onComplete)
        {
            CardView pushedCard = CardViewRegistry.GetCard(ejection.CardId);
            Position source = ejection.Source;
            AbyssCellView abyssCell = source.IsFront
                ? AbyssAreaView.abyssCellsMid[source.LaneIndex]
                : AbyssAreaView.AbyssCellsSide[source.SideIndex][source.LaneIndex];
            pushedCard.MoveTo(abyssCell);
            
            yield return pushedCard.transform
                .DOLocalMove(Vector3.zero, moveToAbyssDuration)
                .WaitForCompletion();
            
            onComplete?.Invoke();
        }
    }
}