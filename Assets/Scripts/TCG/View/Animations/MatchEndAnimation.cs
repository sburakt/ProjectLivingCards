using TCG.View.Events;
using TMPro;
using UnityEngine;

namespace TCG.View.Animations
{
    public class MatchEndAnimation: MonoBehaviour
    {

        public Canvas MatchEndScreen;
        public TextMeshProUGUI MatchEndText;
        
        public void Play(MatchEndEvent matchEndEvent)
        {
            MatchEndScreen.gameObject.SetActive(true);
            MatchEndText.text = $"Player {matchEndEvent.WinnerSideIndex} won the match!";
        }
    }
}