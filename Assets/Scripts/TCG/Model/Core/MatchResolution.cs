using System.Collections.Generic;
using TCG.Model.Events;

namespace TCG.Model.Core
{
    public enum ResolutionKind { Other, Draw, NormalSummon, LaneBattle, Trigger, MatchEnd }

    // One root action and all its children, in execution order. IDs are local to this match.
    public sealed class MatchResolution
    {
        public int Id { get; }
        public ResolutionKind Kind { get; }
        public IReadOnlyList<MatchEvent> Events { get; }

        internal MatchResolution(int id, ResolutionKind kind, List<MatchEvent> events)
        {
            Id = id;
            Kind = kind;
            Events = events.AsReadOnly();
        }
    }
}
