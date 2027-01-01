# ProjectLivingCards
Unity TCG Project

Open `Assets/Scenes/CardDebug.unity` in Unity 2022.3.62f3 for the local two-player prototype.
Run `dotnet run --project Tests/ModelChecks` with the .NET 10 SDK for headless model and presenter checks.

## Card illustration files

Use the exact JSON `CardId` as the filename. Import the image as a Default texture.
For example, `Assets/Resources/CardArt/LaserDragon.png` supplies both the board and hover preview.
An optional `Assets/Resources/CardArt/Details/LaserDragon.png` overrides the preview only.
Use one file per ID per folder. The preview falls back to the board texture.
Missing art leaves the face blank. The Artwork quad in CardObject controls the frame
size and aspect ratio. It starts square and crops the image evenly around its center.

## Resolution rules

`Match.ResolveNext()` runs one root and its entire stack of children. It returns an ordered
`MatchResolution`, or null when `PendingInput` is ready. The current implementation checks
eligible listeners on the completed board, in event order and then effect registration order.
Triggers run in separate FIFO resolutions. A newly placed Scavenger therefore sees a death
from the same push. Attack changes are compared across the chain for surviving field cards.
Damage events carry the target's resulting health or life.

## Future multiplayer host

Run one authoritative match per game and serialize command handling on the host.
Bind each connection to a match and seat. Supply the seat from that binding and pass
the client's request ID and option index to `MatchPresenter.SubmitInput`. Request IDs
are match-local. Only the deciding seat should receive its options.

`IMatchOutput` and `IPlayerInputController` let the host run without Unity views.
They are local interfaces. A network adapter still needs authenticated connections,
versioned messages, viewer-specific reconnect snapshots and delivery sequencing.
Never send a raw match, resolution, or internal board snapshot to clients.
The local presenter masks opponent draws with temporary handles until normal summons.
New hidden-zone mechanics need their own projection tests before network use.
