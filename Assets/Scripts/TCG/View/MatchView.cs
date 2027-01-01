using System;
using System.Collections;
using System.Collections.Generic;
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
        private RectTransform _hud;
        private readonly Dictionary<int, MoveHighlight> _cards = new();
        private readonly List<MoveHighlight> _destinations = new();
        private InputRequest _request;
        private Action<int> _submit;
        private int? _selected;
        private Button _endTurn;
        private CardViewRegistry _registry;
        private CardView _preview;
        private CardView _hovered;
        private float _previewAt;
        private static readonly Color Playable = new Color32(98, 255, 185, 255);
        private static readonly Color Selected = new Color32(255, 204, 76, 255);
        private static readonly Color Destination = new Color32(0, 139, 204, 255);

        private void Awake()
        {
            _camera = GetComponentInChildren<Camera>(true);
            _registry = GetComponentInChildren<CardViewRegistry>(true);
            _audioListener = GetComponentInChildren<AudioListener>(true);
            _canvases = GetComponentsInChildren<Canvas>(true);
            _raycasters = GetComponentsInChildren<GraphicRaycaster>(true);
            _hud = (RectTransform)text.transform.parent;
            moveButtonContainer.GetComponentInParent<ScrollRect>().gameObject.SetActive(false);
            stateText.gameObject.SetActive(false);
            text.raycastTarget = false;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleLeft;
            text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(0, 0.5f);
            text.rectTransform.pivot = new Vector2(0, 0.5f);
            text.rectTransform.anchoredPosition = new Vector2(14, 0);
            text.rectTransform.sizeDelta = new Vector2(150, 90);
            text.gameObject.AddComponent<Shadow>();
        }

        public void SetVisible(bool visible)
        {
            if (!visible) HidePreview();
            _camera.enabled = visible;
            _audioListener.enabled = visible;
            foreach (Canvas canvas in _canvases)
                canvas.enabled = visible;
            foreach (GraphicRaycaster raycaster in _raycasters)
                raycaster.enabled = visible;
        }

        public void RequestInput(InputRequest request, Action<int> submitOption)
        {
            ClearMoves();
            _request = request;
            InputRequested?.Invoke(this);
            StartCoroutine(ShowMovesAfterPlayback(request, submitOption));
        }

        private IEnumerator ShowMovesAfterPlayback(InputRequest request, Action<int> submitOption)
        {
            yield return new WaitUntil(() => !viewEventHandler.IsPlaying);

            if (request != _request) yield break;
            _submit = submitOption;
            var playable = new HashSet<int>();
            for (int i = 0; i < request.LegalMoves.Count; i++)
            {
                if (request.LegalMoves[i] is PlayCardMove play)
                    playable.Add(play.CardInstanceId);
                else if (request.LegalMoves[i] is EndTurnMove)
                    ShowEndTurn(i);
            }

            var hand = boardView.sideViews[request.SideIndex.Value].handView.Cards;
            // HandView stacks earlier cards above later cards. Match the UI raycast order.
            for (int i = hand.Count - 1; i >= 0; i--)
            {
                var card = hand[i];
                int id = card.CardSnapshot.InstanceId;
                if (!playable.Contains(id) || card.CardSnapshot.IsHidden) continue;
                _cards.Add(id, MoveHighlight.Create(_hud, _camera, card.transform,
                    new Vector2(1.06f, 1.46f), Playable, () => SelectCard(id)));
            }
            SelectCard(null);
        }

        private void ShowEndTurn(int index)
        {
            _endTurn = Instantiate(buttonPrefab, _hud);
            var rect = (RectTransform)_endTurn.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(1, 0.5f);
            rect.pivot = new Vector2(1, 0.5f);
            rect.sizeDelta = new Vector2(112, 40);
            rect.anchoredPosition = new Vector2(-14, 0);
            _endTurn.GetComponentInChildren<Text>().text = "End turn";
            _endTurn.onClick.AddListener(() => Submit(index));
        }

        private void Update()
        {
            if (_selected.HasValue && _camera.enabled &&
                (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)))
                SelectCard(null);

            if (!_camera.enabled || _submit == null || _selected.HasValue || viewEventHandler.IsPlaying)
            {
                HidePreview();
                return;
            }

            UpdatePreview(Input.mousePosition);
        }

        private void UpdatePreview(Vector2 pointer)
        {
            var card = _registry.PickVisibleCard(_camera.ScreenPointToRay(pointer));
            if (card != _hovered)
            {
                HidePreview();
                _hovered = card;
                _previewAt = Time.unscaledTime + 0.25f;
            }
            if (!card || Time.unscaledTime < _previewAt) return;

            if (!_preview) _preview = _registry.CreatePreview(_camera.transform);
            if (!_preview.gameObject.activeSelf || _preview.CardSnapshot != card.CardSnapshot)
            {
                _preview.SetData(card.CardSnapshot, detailed: true);
                _preview.gameObject.SetActive(true);
            }

            // Stay above the controls, across the board from the pointer.
            const float depth = 4f;
            float x = pointer.x < Screen.width * 0.5f ? 0.81f : 0.19f;
            var preview = _preview.transform;
            preview.position = _camera.ViewportToWorldPoint(new Vector3(x, 0.75f, depth));
            preview.localRotation = Quaternion.Euler(-90, 0, 0);
            float height = 2 * depth * Mathf.Tan(_camera.fieldOfView * Mathf.Deg2Rad * 0.5f);
            preview.localScale = Vector3.one * (height * Mathf.Min(0.28f, _camera.aspect * 0.34f));
        }

        private void HidePreview()
        {
            _hovered = null;
            if (_preview && _preview.gameObject.activeSelf) _preview.gameObject.SetActive(false);
        }

        private void SelectCard(int? id)
        {
            HidePreview();
            ClearDestinations();
            _selected = id == _selected ? null : id;
            foreach (var pair in _cards)
                pair.Value.color = !_selected.HasValue ? Playable :
                    pair.Key == _selected ? Selected : Color.clear;

            string prompt = _cards.Count == 0 ? "End your turn" : "Choose a card";
            if (_selected.HasValue)
            {
                prompt = "Choose a slot\nEsc to cancel";
                for (int i = 0; i < _request.LegalMoves.Count; i++)
                {
                    if (_request.LegalMoves[i] is not PlayCardMove move || move.CardInstanceId != _selected)
                        continue;
                    var field = boardView.sideViews[move.Position.SideIndex].fieldDisplay;
                    var cell = field.GetCell(move.Position);
                    int option = i;
                    _destinations.Add(MoveHighlight.Create(_hud, _camera, cell.transform,
                        new Vector2(1.36f, 1.7f), Destination, () => Submit(option)));
                }
            }
            text.text = $"Player {_request.SideIndex.Value + 1}\n{prompt}";
        }

        private void Submit(int option)
        {
            if (_submit == null || !_camera.enabled || viewEventHandler.IsPlaying) return;
            var callback = _submit;
            ClearMoves();
            callback(option);
        }

        private void ClearDestinations()
        {
            foreach (var target in _destinations) RemoveControl(target);
            _destinations.Clear();
        }

        private void ClearMoves()
        {
            HidePreview();
            _submit = null;
            _request = null;
            _selected = null;
            ClearDestinations();
            foreach (var card in _cards.Values) RemoveControl(card);
            _cards.Clear();
            if (_endTurn) RemoveControl(_endTurn);
            _endTurn = null;
        }

        private static void RemoveControl(Component control)
        {
            control.gameObject.SetActive(false);
            Destroy(control.gameObject);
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
