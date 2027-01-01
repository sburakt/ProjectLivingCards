using System;
using System.Collections;
using TCG.Model.Core;
using TCG.Presenter;
using TCG.View.Events;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace TCG.View
{
    public class MatchView : MonoBehaviour, IPlayerInputController, IMatchOutput
    {
        [FormerlySerializedAs("_text")] [SerializeField] private Text text;
        [FormerlySerializedAs("_StateText")] [SerializeField] private Text stateText;
        [FormerlySerializedAs("_moveButtonContainer")] [SerializeField] private Transform moveButtonContainer;
        [FormerlySerializedAs("_buttonPrefab")] [SerializeField] private Button buttonPrefab;

        [SerializeField] private ViewEventHandler viewEventHandler;
        [SerializeField] private BoardView boardView;

        public event Action<MatchView> InputRequested;

        private Camera _camera;
        private AudioListener _audioListener;
        private Canvas[] _canvases;
        private GraphicRaycaster[] _raycasters;

        private void Awake()
        {
            _camera = GetComponentInChildren<Camera>(true);
            _audioListener = GetComponentInChildren<AudioListener>(true);
            _canvases = GetComponentsInChildren<Canvas>(true);
            _raycasters = GetComponentsInChildren<GraphicRaycaster>(true);
        }

        public void SetVisible(bool visible)
        {
            _camera.enabled = visible;
            _audioListener.enabled = visible;
            foreach (Canvas canvas in _canvases)
                canvas.enabled = visible;
            foreach (GraphicRaycaster raycaster in _raycasters)
                raycaster.enabled = visible;
        }

        public void RequestInput(InputRequest request, Action<int> submitOption)
        {
            InputRequested?.Invoke(this);
            StartCoroutine(ShowMovesAfterPlayback(request, submitOption));
        }

        private IEnumerator ShowMovesAfterPlayback(InputRequest request, Action<int> submitOption)
        {
            yield return new WaitUntil(() => !viewEventHandler.IsPlaying);

            bool submitted = false;
            for (int i = 0; i < request.LegalMoves.Count; i++)
            {
                int optionIndex = i;
                Button button = Instantiate(buttonPrefab, moveButtonContainer);
                button.GetComponentInChildren<Text>().text = request.LegalMoves[i].ToDisplayString();
                button.onClick.AddListener(() =>
                {
                    if (submitted)
                        return;

                    submitted = true;
                    ClearMoves();
                    submitOption(optionIndex);
                });
            }
        }

        private void ClearMoves()
        {
            foreach (Transform child in moveButtonContainer)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }

        public void EnqueueNewEvent(ViewEvent viewEvent)
        {
            viewEventHandler.EnqueueEvent(viewEvent);
        }

        public void ShowState(string status, string state)
        {
            text.text = status;
            stateText.text = state;
        }

        public void Sync(BoardSnapshot boardSnapshot)
        {
            boardView.sideViews[0].SetLP(boardSnapshot.Sides[0].LifePoints);
            boardView.sideViews[1].SetLP(boardSnapshot.Sides[1].LifePoints);
        }
    }
}
