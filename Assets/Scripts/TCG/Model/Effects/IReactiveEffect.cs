using TCG.Model.Events;
using TCG.Model.Core;
using TCG.Model.Enums;

namespace TCG.Model.Effects
{
    public interface IReactiveEffect
    {
        // Eligibility is evaluated after the entire root action has completed.
        bool CanTrigger(Match match, MatchEvent e);
        void React(Match match, MatchEvent e);
    }

    public interface IBuff
    {
        public int BuffId { get; }
        public int SourceInstanceId { get; }
        public int TargetInstanceId { get; }
        int? Stack { get; }
    }
    
    
    public interface IStatModifier
    {
        public int TargetInstanceId { get; }
        int ModifyStat(Match match, StatType statType, int currentValue);
    }

    public interface ICheckEveryTurn
    {
        void Process(Match match);
    }
}