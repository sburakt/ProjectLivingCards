using System.Collections.Generic;
using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Presenter;
using TCG.View;
using UnityEngine;

public class MatchInitializer : MonoBehaviour
{
    [SerializeField] private List<PersistentCard> playerDeck;
    [SerializeField] private MatchView firstPlayerView;
    [SerializeField] private MatchView secondPlayerView;

    private void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        if (firstPlayerView == null || secondPlayerView == null || firstPlayerView == secondPlayerView)
        {
            Debug.LogError("CardDebug requires two distinct player views. Check the MatchInitializer view references.", this);
            return;
        }

        JsonLoader.Load();

        var firstPlayer = new Player { PersistentDeck = playerDeck };
        var secondPlayer = new Player { PersistentDeck = playerDeck };
        var match = new Match(firstPlayer, secondPlayer);

        firstPlayerView.InputRequested += ShowPerspective;
        secondPlayerView.InputRequested += ShowPerspective;
        ShowPerspective(firstPlayerView);

        var views = new[] { firstPlayerView, secondPlayerView };
        IPlayerInputController[] controllers = { firstPlayerView, secondPlayerView };
        var presenter = new MatchPresenter(match, views, controllers);
        presenter.StartMatch();
    }

    private void ShowPerspective(MatchView selected)
    {
        firstPlayerView.SetVisible(selected == firstPlayerView);
        secondPlayerView.SetVisible(selected == secondPlayerView);
    }
}
