# ProjectLivingCards architecture review

**Keep the typed match model. Invest first in how the game decides what happened, who can react, and how a fresh view can display the result.** Those decisions affect every card you write.

## Evidence and limits

I reviewed the working tree, including the edited card data, the active Unity scene wiring in CardDebug, initialization, model, presenter, input and animation paths. I ran the active C# rules outside Unity with .NET 10, stubbed Unity logging and loaded the eight JSON definitions with System.Text.Json. Both players used the nine-entry CardDebug deck in scene order. I did not run Unity Play Mode, render the prefabs or profile a build. The playback findings below come from tracing code.

In 100 games with random seeds 0 through 99, choosing uniformly from offered moves, all reached GameOver within 200 decisions each, totaling 3,743 moves. At decision boundaries all 18 cards appeared exactly once, zone and side membership agreed, and field cards had positive health and matching positions. That is encouraging for basic bookkeeping. These checks would happily pass a game that awarded the wrong buff or declared the wrong winner. No project-owned automated tests were present.

## Fix first

### 1. Decide when a trigger becomes eligible

Reproduce in CardDebug by playing NimbleScout, StoneGolem, then SimpleWarrior, all to the front of lane 0 on the opening turn. StoneGolem pushes NimbleScout back. The third play ejects NimbleScout. The model emitted the following events in order, with the Event suffix omitted.

~~~text
NormalSummoned → Pushed → Pushed → Destroyed → Moved
→ SimpleSummoned → EnteredField → EffectTriggered → StatChanged
~~~

SimpleWarrior got +1 for a death that preceded its entry. Its base attack was 1, CurrentAttack was 1, and CalculateStat returned 2. Combat uses the calculated value. The timing is a design choice, but the present implementation makes the choice implicitly.

[Match.Tick and ReactEvents](Assets/Scripts/TCG/Model/Core/Match.cs#L129) empty the action stack before dispatching queued facts to the *current* effect list. [CardEnterFieldAction](Assets/Scripts/TCG/Model/Actions/CardEnterFieldAction.cs) registers Scavenger in that interval. The reverse case is also important. An effect that witnessed an event may lose its source before dispatch. Scavenger checks current board presence again.

I would keep full-lane pushes and let only cards already watching the death earn this bonus. When destruction commits, capture eligible trigger instances and the facts they need, including former position and controller. Resolve those triggers after the push and placement finish. Decide per ability whether the source must still exist. A death ability usually needs its last known data even when its source is gone. Capturing a list of mutable effect references alone will still give you late reads.

Give each rule a named timing point. A shield modifies proposed damage before it lands. A damage reaction sees applied damage. A death reaction sees confirmed removal. A lane battle is a useful place to finish all reactions before starting the next lane. For simultaneous damage, compute all hits, apply the batch, collect deaths together, then order triggers. Pick a stable tie-breaker such as active side first, then lane, row and effect creation sequence. If using a stack, push in reverse resolution order.

Two implementation traps in Match deserve tests. Adding an effect inside the live foreach can invalidate enumeration. An effect emitting another event that triggers itself can keep [ContinueMatch](Assets/Scripts/TCG/Presenter/MatchPresenter.cs#L39) on the Unity thread indefinitely. Collect trigger work before executing it. Add a resolution step budget per decision with a diagnostic trace of source, target, event and parent action. Treat exhaustion as a rules error. Define a separate game rule for genuine infinite loops.

### 2. Protect the input boundary

[MainPhase](Assets/Scripts/TCG/Model/Phases/MainPhase.cs#L60) discards the result of CanSummonToPosition. That predicate rejects full lanes, yet [VerticalPushAction](Assets/Scripts/TCG/Model/Actions/VerticalPushAction.cs) explicitly handles them. Simply adding an if would remove the ejection mechanic. Decide the rule, update the predicate, then use it to generate and validate plays.

The request reference and option index checks are useful. However, [PlayCardMove.Position](Assets/Scripts/TCG/PlayerMove.cs#L16) is writable. In a separate probe I changed an offered move to side 1, lane 1, front before submitting its index as side 0. Card 6 landed on the opposing field. The stock buttons do not perform this mutation. A controller can do it without bypassing ReceiveInput.

Make the position a get-only value, keep canonical options inside the engine and validate bounds, ownership, zone, costs and destination at submission. For delayed actions, check targets again at resolution. A target that left play can legitimately make an effect do nothing. A malformed command must fail before any push or payment. BaseCost is displayed but never paid, BaseDefense is unused, and passing with an empty deck has no penalty. Document these as prototype choices or complete their rules. Two players can pass forever.

### 3. Guarantee that playback can finish

| Path | Failure | First fix |
|---|---|---|
| [SequentialAnimator](Assets/Scripts/TCG/View/Animations/SequentialAnimator.cs#L35) | A draw inside an effect returns true while its Play call is commented out. SequentialAnimationPlayer waits forever. Ordinary draw groups have a separate working path. | Project the draw for that viewer and play it through the working draw handler. |
| [DestroyAnimation](Assets/Scripts/TCG/View/Animations/DestroyAnimations/DestroyAnimation.cs#L18) | EffectDamage and Effect never invoke completion. A sequential effect kill can block all subsequent input. | Route ordinary kills to a default destroy handler. Reserve falling for pushes. |
| [MatchPresenter](Assets/Scripts/TCG/Presenter/MatchPresenter.cs#L81) | A group starting with standalone damage or movement throws. Grouping assumes adjacent equal IDs and a recognized first event. | Give every visible fact a basic presentation. Let specialized choreography consume known patterns. |
| [StandardLaneBattleEvent](Assets/Scripts/TCG/View/Events/StandardLaneBattleEvent.cs) | One slot per damage and destruction type overwrites prior hits of that type in the group. | Preserve ordered lists of hits and deaths. |
| [StandardDestroyAnimation](Assets/Scripts/TCG/View/Animations/DestroyAnimations/StandardDestroyAnimation.cs#L14) | Hiding a card leaves its cell occupied in the view. Registry removal throws, and an existing inactive card is returned unchanged. | Detach, deactivate and release consistently. Rebind and reactivate on reuse. |

These are distinct failures. The current card set mostly avoids effect draws and kills. Add one test card that kills a unit and draws a card to exercise all three layers before expanding content.

## Model design as the card pool grows

Side, Field, Lane and Cell express the board rules clearly. A RuntimeCard with a stable InstanceId already has entity identity. Keep StaticCard for shared definitions and PersistentCard for deck entries. A universal property dictionary or ECS migration would add work without resolving the timing problems.

* **Identity and location.** Add a match-owned dictionary keyed by instance ID. [Side.FindRuntimeCardById](Assets/Scripts/TCG/Model/Core/Side.cs) scans multiple zones and cannot find exiled cards or cards in an abyss cell. Use one transition operation to verify the source, validate the destination, update both containers, update state and position, and record the outcome. Keep ordered hands and decks. Make position optional off board. Preserve the former position in the departure event. Expose read-only collections to consumers.
* **Control changes.** Owner can remain fixed when controller changes. Decide where a stolen unit goes on death and whose hand receives a returned card. The current summon removes from Owner.Hand. Make this explicit before adding theft. If leaving and reentering should invalidate old targets, pair instance ID with an incrementing zone-change counter.
* **Abyss.** Push currently destroys to the owner's graveyard. The view animates a fall. EnterAbyssAction only reads a cell. If the abyss has no gameplay, keep it visual. If cards can return from it, implement a real zone with lookup, occupancy, events, saves and tests.
* **Stats.** Remove the stale CurrentAttack path or make it the sole computed getter. Define base, additive, multiplicative, override and clamp order as needed. Track damage separately from maximum health and decide what happens when a health aura expires. Queue a death check after health modifiers change. Include actual damage and resulting health in facts so shields, overkill and healing display correctly.
* **Ability lifetime.** RuntimeCard creates effect objects once and CardEnterFieldAction registers them on entry. Removing an effect from Match leaves the object on the card. Reentry can retain Scavenger stacks. Define what resets, distinguish a printed ability from its active state, and assign each activation a unique ID. Test leaving and reentering. Terminate is currently never called by RemoveTerminatedEffects.
* **Scale.** A thousand definitions do not imply a thousand active listeners. With twelve field slots, scanning active effects is a reasonable starting point. Measure long chains, simulation throughput and per-turn allocations before indexing listeners or pooling. Watch repeated hand searches during move generation and the creation of six buttons per hand card. Isolate rules from Unity logging, scene assets and debug strings so tests and bots can run cheaply.

### How to author unusual cards

Use data for numbers and choices shared by many cards. Keep C# for behavior that genuinely needs its own logic. The existing EffectLibrary factory is a good extension point. Replace bare strings gradually with a type key and typed parameters. Validate the entire catalog at load or in an editor test. Reject duplicate IDs instead of silently overwriting, unknown effects, missing lists, invalid values and bad deck references. Report the file and card ID. Freeze the loaded definitions for each match.

| Example rule | Implementation that scales |
|---|---|
| Gain 2 attack when another ally dies | A death trigger, controller filter and stack modifier with amount 2. No special case in Match. |
| Prevent the first hit each turn | A pre-damage rule with a last-used turn counter. Consume it once and record prevention. |
| Other allies in this lane get +1 health | A continuous modifier with a lane predicate. Re-evaluate on movement, control changes and removal. Test an injured ally losing the aura. |
| Choose a survivor, then copy its attack | A typed target request with stable choices and a resumable effect step carrying source and target IDs. Revalidate on resume. |
| On death, summon a token and hit every enemy | A custom C# effect using token creation, placement and a damage batch. Define the occupied-slot fallback and whether the token can witness the batch. |

The last two expose limitations early. ReceiveInput currently accepts only SelectMove and MainPhase consumes the pending move. A mid-effect choice needs a continuation owned by the resolving effect. Avoid building a card scripting language until real examples demonstrate repeated patterns.

## Reconstruction and saving

There are three different records worth keeping. Each answers a different question.

| Record | Purpose | Contents |
|---|---|---|
| MatchSave | What must the engine know to continue? | Complete private state for both sides, including future draws and effect state |
| ViewerSnapshot | What may this player see right now? | Visible cards with final stats, hidden backs or counts, layout, life, status and permitted choices |
| Presentation events | How did we get here? | Ordered changes and optional animation cues since the last snapshot |

### Rebuild the board without replay

[BoardSnapshot](Assets/Scripts/TCG/DisplayData.cs) holds life, hand and field IDs, active side and buffs. It lacks a card data table. [MatchView.Sync](Assets/Scripts/TCG/View/MatchView.cs#L95) only sets life totals. Summon playback expects the earlier draw to have created a CardView. A fresh scene joining midgame cannot reproduce the board.

1. At each decision or game over, project one complete snapshot per viewer. Use explicit positions and ordered hands, card data keyed by visible ID, deck counts, public discard information, status and result. Only the deciding viewer gets actionable choices.
2. Extend the existing SnapshotProjector to cover every route. EffectActivateEvent currently forwards the original EventSnapshot list, so a future effect draw could expose hidden card data. Redact before handing anything to a view. For online play, sequential instance IDs can reveal deck order. Use opaque handles for hidden cards and refresh them when tracking should be lost. Two local cameras alone provide no online privacy boundary.
3. Implement an instant Sync that cancels old playback, invalidates old callbacks and buttons, clears stale containers, removes missing cards, creates or refreshes required views, sets visibility, parents and final transforms, and updates life, buffs and status. Reapplying the same snapshot must have no observable effect. Avoid replaying entry effects or fanning the hand once per card during rebuild.
4. During normal play, animate the changes, then reconcile with the final snapshot before accepting the next input. On skip, interruption or missing animation, jump to that same snapshot. Keep the final debug state text from revealing future outcomes during playback. Currently ShowState runs immediately after enqueue.

**Acceptance test** — start with an empty scene, load a position with a damaged unit, a buffed unit and hidden cards, and sync twice for each viewer. Compare card IDs, positions, displayed stats, hidden faces, occupied cells and life against normal playback. Repeat after cancelling halfway through a push. No duplicates, orphan views or stale input callbacks should remain.

### Save at a decision first

There is no complete save/load path today. PersistentCard stores a definition ID. The display snapshot and the emitted events both omit private simulation state. Start with saves at a stable main-phase prompt, after all action and reaction queues are empty and before a choice is submitted. The view can still be animating. Loading can snap to the resolved position.

* Save a schema version and rules/catalog version, turn number, active side, phase and step, player data, life, resources, outcome if terminal, and next instance, effect and group IDs. Preserve RNG state once randomness is introduced.
* Save every instance once with definition ID, owner, controller, damage and persistent changes. Reference IDs in ordered decks, hands, graveyards and occupied positions. Preserve the current last-element-is-top draw convention. Save active effect type, unique ID, source, targets, counters, expiry and ordering. Keep one canonical record for each fact.
* Load into a fresh match without calling InitializeMatch or rerunning setup and phase entry effects. Validate versions and references, create all instances, attach zones, restore effects once, verify invariants, regenerate the input request and project both views. Use a separate restore entry on MatchPresenter, since StartMatch currently initializes a new game. Reject corrupt data before replacing the live match.
* Test by saving after the Scavenger scenario, restoring, making the same next ten decisions in both copies and comparing legal moves, ordered events, draws, health and stacks after each. Also test a missing definition and duplicate instance ID. Keep command replays for debugging with initial decks, rules version, RNG and stable command values. Option indexes alone are fragile across versions.

Saving during a choice inside a resolving effect additionally requires the pending choice, action stack, reaction queues and resumable effect steps. Defer that complexity until the game supports such a choice. Unity objects, callbacks and tween progress need no place in a rules save.

## Class-based animations

The existing IAnimation<T> and attack impact callbacks already separate several responsibilities well. The cost comes from having three scheduling conventions across ViewEventHandler, SequentialAnimator and the composite animations. Pick one completion convention. A small plain C# class can describe each step, with one MonoBehaviour hosting the coroutine and scene references supplied by a context.

Illustrative C# using the project's existing registry and DOTween. The example assumes the runner has already resolved a viewer-safe card ID. The interface and class are proposals.

~~~csharp
public interface IAnimationStep
{
    IEnumerator Play(CardViewRegistry cards);
}

public sealed class LungeStep : IAnimationStep
{
    private readonly int attackerId, targetId;
    private readonly IAnimationStep impact;

    public LungeStep(int attackerId, int targetId, IAnimationStep impact)
    {
        this.attackerId = attackerId;
        this.targetId = targetId;
        this.impact = impact;
    }

    public IEnumerator Play(CardViewRegistry cards)
    {
        var attacker = cards.GetCard(attackerId);
        var target = cards.GetCard(targetId);
        if (!attacker || !target) yield break;

        var body = attacker.transform;
        var origin = body.position;
        yield return body.DOMove(target.transform.position, .2f).WaitForCompletion();
        yield return impact.Play(cards);
        if (attacker && attacker.isActiveAndEnabled)
            yield return body.DOMove(origin, .2f).WaitForCompletion();
    }
}
~~~

The runner can iterate steps with yield return step.Play(cards). An impact updates the displayed health to the recorded final value and shows damage. This example waits for impact to finish. If the number should float during retreat, put the two in a parallel step and define which visuals block input. A summon can run push and placement together, then play the fall. Keep timings in serialized settings. Use a shared set of motion, reveal, damage, stat and removal steps across many cards.

The runner must own cancellation. Stop the old coroutine, kill its owned tweens, dispose transient visuals and apply the latest snapshot. Skipping a missing target should log the problem and still reach reconciliation. The existing DamageCardAnimation leaves its damage text instantiated, and StandardLaneBattleAnimation finishes without waiting for all damage visuals. Make that lifetime explicit.

## Suggested pull requests

1. **Lock down current rules.** Add Unity Edit Mode tests for full lanes in both directions, the Scavenger example, an already-present Scavenger, stale requests, illegal destinations, lethal combat and empty decks. Decide what should happen before writing each assertion. Preserve the debug deck as a fixture.
2. **Make resolution predictable.** Centralize zone changes, fix stat reads, capture triggers at the defined time and trace resolution. Add tests for two listeners, a source leaving play, a shield and a loop. Keep simulation independent of the presenter.
3. **Make the view disposable.** Implement per-viewer snapshot projection, instant Sync and cleanup. Add Play Mode tests for repeated sync, cancellation, effect draw and effect kill. Migrate the existing animations incrementally.
4. **Add decision saves and a small set of demanding cards.** Round-trip the same game, then try an aura, a death trigger, a shield and a targeted effect. Use these cases to decide which abstractions earn their upkeep.

Before sharing a standalone build, check the scene list. ProjectSettings/EditorBuildSettings.asset currently lists no scenes. Also fix winner numbering in MatchEndAnimation, which displays the zero-based index while the presenter labels players from 1, and handle ties. Document how to start CardDebug in the README. Archive the competing Dump and Experimental examples outside the active compilation path once their useful ideas have been captured.

The milestone I would use before adding dozens of cards is a single scripted match that can run without a scene, restore from a decision, and end with identical visible boards whether animations play, are skipped, or are interrupted.
