using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TCG;
using TCG.Model.Actions;
using TCG.Model.Cards;
using TCG.Model.Core;
using TCG.Model.Effects;
using TCG.Model.Enums;
using TCG.Model.Events;
using TCG.Presenter;
using TCG.View.Events;

foreach (var file in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Cards"), "*.json"))
    StaticCardLibrary.AddCard(JsonSerializer.Deserialize<StaticCard>(File.ReadAllText(file),
        new JsonSerializerOptions { IncludeFields = true }));

static void Check(bool ok, string message)
{
    if (!ok) throw new Exception(message);
}

static Player PlayerDeck() => new Player
{
    PersistentDeck = new[] { "SimpleWarrior", "MercenaryCaptain", "GlassAssassin", "HeavyDefender",
        "StalwartKnight", "RecklessBerserker", "StoneGolem", "NimbleScout", "SimpleWarrior" }
        .Select(id => new PersistentCard { staticCardId = id }).ToList()
};

static int Front(InputRequest request, int card) => request.LegalMoves.ToList()
    .FindIndex(m => m is PlayCardMove p && p.CardInstanceId == card && p.Position.IsFront && p.Position.LaneIndex == 0);

var match = new Match(PlayerDeck(), PlayerDeck());
var players = new[] { new Endpoint(), new Endpoint() };
var presenter = new MatchPresenter(match, players, players);
presenter.StartMatch();
var first = players[0].Request;
Check(first != null && players[1].Request == null, "Only the deciding player receives choices");
var opponent = players[1].Events.OfType<DrawEvent>().Where(d => d.DrawingSideIndex == 0)
    .SelectMany(d => d.Cards).ToList();
Check(opponent.Count == 5 && opponent.Select(c => c.InstanceId).Distinct().Count() == 5 &&
    opponent.All(c => c.InstanceId < 0 && c.IsHidden && c.CardId == null && c.CardName == null && c.Cost == 0), "Hidden draws");
Check(!presenter.SubmitInput(1, first.RequestId, 0) && !presenter.SubmitInput(0, first.RequestId, -1)
    && !presenter.SubmitInput(0, first.RequestId, first.LegalMoves.Count), "Reject invalid commands");
Check(presenter.SubmitInput(0, first.RequestId, Front(first, 8)), "Valid play");
Check(!presenter.SubmitInput(0, first.RequestId, 0), "Reject stale replay");
var reveal = players[1].Events.OfType<NormalSummonEvent>().Single().Placement;
Check(reveal.HandId == opponent[1].InstanceId && reveal.Card.InstanceId == 8 &&
    reveal.Card.CardName == "NimbleScout", "Reveal the right hand card");

var game = new Match(PlayerDeck(), PlayerDeck());
game.InitializeMatch();
while (game.ResolveNext() != null) { }
foreach (var id in new[] { 8, 7, 9 })
{
    var input = game.PendingInput;
    Check(game.TrySubmit(0, input.RequestId, Front(input, id)), "Full lane remains playable");
    var summon = game.ResolveNext();
    Check(summon.Kind == ResolutionKind.NormalSummon && summon.Events.Last() is EnteredFieldEvent, "Uninterrupted placement");
    if (id == 9)
    {
        Check(summon.Events.OfType<DestroyedEvent>().Single().DestroyedCardId == 8, "Correct ejection");
        var trigger = game.ResolveNext();
        Check(trigger.Id == summon.Id + 1 && trigger.Kind == ResolutionKind.Trigger &&
            trigger.Events.Single(e => e is StatChangedEvent) is StatChangedEvent { CardId: 9, OldValue: 1, NewValue: 2 },
            "Post-chain Scavenger attack");
    }
    Check(game.ResolveNext() == null && game.PendingInput != null, "Next decision");
}

// A and B respond to the same entry. A draws, causing C. The draw belongs
// to A's chain and C must wait behind B.
game.AddEffect(new TestListener(1));
game.AddEffect(new TestListener(2));
game.AddEffect(new TestListener(3));
Check(game.TrySubmit(0, game.PendingInput.RequestId, Front(game.PendingInput, 6)), "Trigger fixture");
var order = new List<int>();
MatchResolution next;
while ((next = game.ResolveNext()) != null)
{
    foreach (var trigger in next.Events.OfType<EffectTriggeredEvent>().Where(t => t.CardId == 6))
    {
        order.Add(trigger.EffectId);
        if (trigger.EffectId == 1)
            Check(next.Events.Last() is DrawnEvent, "Child draw stays in trigger resolution");
    }
}
Check(order.SequenceEqual(new[] { 1, 2, 3 }), "Nested trigger order");

void CheckLaser(bool front = false, bool full = true, bool replaceTarget = false)
{
    var deck = new Player
    {
        PersistentDeck = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "CardDebug.unity"))
            .Select(line => line.Trim())
            .Where(line => line.StartsWith("- staticCardId: "))
            .Select(line => new PersistentCard { staticCardId = line.Split(':')[1].Trim() }).ToList()
    };
    var board = new Match(deck, deck);
    var views = new[] { new Endpoint(), new Endpoint() };
    var host = new MatchPresenter(board, views, views);
    host.StartMatch();
    foreach (var view in views.Select((endpoint, side) => (endpoint, side)))
    {
        var opening = view.endpoint.Events.OfType<DrawEvent>().First(d => d.DrawingSideIndex == view.side);
        Check(opening.Cards.Count(c => c.CardName == "LaserDragon") == 1, "Laser Dragon in opening hand");
    }

    int Play(string name, bool isFront, int lane = 1)
    {
        int id = board.ActiveSide.Hand.First(c => c.StaticCard.CardId == name).InstanceId;
        var request = board.PendingInput;
        int index = request.LegalMoves.ToList().FindIndex(move => move is PlayCardMove play &&
            play.CardInstanceId == id && play.Position.IsFront == isFront && play.Position.LaneIndex == lane);
        Check(host.SubmitInput(board.ActiveSideIndex, request.RequestId, index), $"Play {name}");
        return id;
    }

    int enemyFront = Play("StoneGolem", true);
    int enemyBack = full ? Play("NimbleScout", false) : 0;
    int reserve = Play("RecklessBerserker", false, 0);
    var end = board.PendingInput;
    Check(host.SubmitInput(0, end.RequestId, end.LegalMoves.ToList().FindIndex(m => m is EndTurnMove)), "Pass");
    int friendly = Play("NimbleScout", false);
    if (replaceTarget) board.AddEffect(new ReplaceLaserTarget(enemyBack, reserve));
    foreach (var view in views) view.Events.Clear();
    int dragon = Play("LaserDragon", front);
    var deaths = board.Sides.SelectMany(side => side.Graveyard).Select(c => c.InstanceId).ToHashSet();
    if (front || !full)
    {
        Check(deaths.Count == 0 && views.All(v => v.Events.Count == 1), "Laser requires back placement and full lane");
        return;
    }

    int lastTarget = replaceTarget ? reserve : enemyBack;
    int[] targets = { friendly, enemyFront, lastTarget };
    Check(deaths.SetEquals(targets) && board.ActiveSide.Field.Lanes[1].BackCard.InstanceId == dragon,
        "Dragon survives and destroys only current occupants");
    foreach (var view in views)
    {
        Check(view.Events.First() is NormalSummonEvent summon && summon.Move?.CardId == friendly, "Push before laser");
        var laser = view.Events.OfType<EffectActivateEvent>().Single(effect => effect.CardId == dragon);
        var facts = laser.SequentialEvents.Select(entry => entry.MatchEvent).ToList();
        Check(facts.Count == 4 && facts.First() is EffectTriggeredEvent &&
            facts.OfType<DestroyedEvent>().Where(d => d.DestroyCause == DestroyCause.Effect && d.DestroyerId == dragon)
                .Select(d => d.DestroyedCardId).SequenceEqual(targets), "One activation followed by three ordered kills");
    }
}

CheckLaser();
CheckLaser(front: true);
CheckLaser(full: false);
CheckLaser(replaceTarget: true);

int moves = 0;
for (int seed = 0; seed < 100; seed++)
{
    var random = new Random(seed);
    var simulation = new Match(PlayerDeck(), PlayerDeck());
    simulation.InitializeMatch();
    int sequence = 0, ends = 0;
    for (int step = 0; step <= 200; step++)
    {
        MatchResolution result;
        while ((result = simulation.ResolveNext()) != null)
        {
            Check(result.Id == ++sequence, "Resolution ordering");
            if (result.Kind == ResolutionKind.MatchEnd) ends++;
            foreach (var hit in result.Events.OfType<DamagedCardEvent>())
                Check(hit.RemainingHealth == simulation.FindRuntimeCardById(hit.DamagedCardId).CurrentHealth, "Damage result");
        }
        var all = simulation.Sides.SelectMany(s => s.Hand.Concat(s.Deck).Concat(s.Graveyard)
            .Concat(s.GetCardsInField())).ToList();
        Check(all.Count == 18 && all.Select(c => c.InstanceId).Distinct().Count() == 18, "Card conservation");
        var input = simulation.PendingInput;
        if (input.Type == InputRequestType.GameOver) break;
        Check(simulation.TrySubmit(input.SideIndex.Value, input.RequestId, random.Next(input.LegalMoves.Count)), "Legal move");
        moves++;
    }
    Check(ends == 1, $"Game end, seed {seed}");
}
Console.WriteLine($"Passed Laser Dragon, command, privacy, chain, and damage checks plus 100 games ({moves} moves).");

sealed class ReplaceLaserTarget : Effect, IReactiveEffect
{
    private readonly int _reserve;
    public ReplaceLaserTarget(int target, int reserve) : base(target) => _reserve = reserve;
    public override bool ShouldTerminate(Match match) => false;
    public bool CanTrigger(Match match, MatchEvent e) => e is SimpleSummonedEvent;

    public void React(Match match, MatchEvent e)
    {
        var destination = match.FindRuntimeCardById(OwnerInstanceId).Position;
        match.PushAction(new MoveCardAction(_reserve, destination));
        match.PushAction(new MoveCardAction(OwnerInstanceId, match.Sides[0].Field.Lanes[2].BackCell.Position));
    }
}

sealed class Endpoint : IMatchOutput, IPlayerInputController
{
    public readonly List<ViewEvent> Events = new();
    public InputRequest Request;
    public void RequestInput(InputRequest request, Action<int> submit) => Request = request;
    public void Sync(BoardSnapshot state) { }
    public void ShowState(string status, string state) { }
    public void EnqueueNewEvent(ViewEvent output) => Events.Add(output);
}

sealed class TestListener : Effect, IReactiveEffect
{
    private readonly int _id;
    public TestListener(int id) : base(6) => _id = id;
    public override bool ShouldTerminate(Match match) => false;
    public bool CanTrigger(Match match, MatchEvent e) => _id == 3 ? e is DrawnEvent : e is EnteredFieldEvent;
    public void React(Match match, MatchEvent e)
    {
        match.EnqueueEvent(new EffectTriggeredEvent(OwnerInstanceId, _id));
        if (_id == 1) match.PushAction(new TCG.Model.Actions.DrawAction(0));
    }
}
