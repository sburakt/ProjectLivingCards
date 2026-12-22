namespace TCG.Model.Enums
{
    public enum DamageType
    {
        AttackDamage,
        EffectDamage,
    }

    public enum DestroyCause
    {
        AttackDamage,
        EffectDamage,
        Effect,
        Push
    }
    
    public enum VerticalPushDirection
    {
        Front,
        Back
    }
    

    public enum BattleType
    {
        AttackCard,
        AttackSide,
        NoBattle
    }    
    
    public enum InputRequestType
    {
        SelectMove,
        GameOver
    }
    
    public enum StatType
    {
        Attack,
        Health
    }
    
    public enum CardState
    {
        InDeck,
        InHand,
        OnBoard,
        InGraveyard,
        Exiled
    }
}


