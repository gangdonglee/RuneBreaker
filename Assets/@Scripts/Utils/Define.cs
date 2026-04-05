using System.Collections.Generic;

public class Define
{
    #region Enums - Game

    public enum EScene
    {
        Unknown,
        TitleScene,
        MainMenuScene,
        GameScene,
        LoadingScene,
    }

    public enum ESound
    {
        Bgm,
        Effect,
        Max,
    }

    public enum EUIEvent
    {
        Click,
        Pressed,
        PointerDown,
        PointerUp,
        BeginDrag,
        Drag,
        EndDrag,
    }

    #endregion

    #region Enums - Board / Tile

    public enum ETileColor
    {
        None,
        Fire,
        Water,
        Nature,
        Lightning,
        Dark,
    }

    public enum ESpecialTileType
    {
        None,
        LineClear,
        Bomb,
        ColorClear,
    }

    public enum ETileState
    {
        Normal,
        Matched,
        Falling,
        Spawning,
        Jammed,
        EmberSeed,
    }

    #endregion

    #region Enums - Combat

    public enum EBattleState
    {
        None,
        Init,
        PlayerTurn,
        ResolveMatch,
        ApplyTileEffects,
        SpawnSpecialTiles,
        ResolveCascade,
        ApplyRelicModifiers,
        CheckEnemyDeath,
        EnemyTurn,
        CheckPlayerDeath,
        Victory,
        Defeat,
    }

    public enum ETargetRule
    {
        FrontEnemy,
        AllEnemies,
        RandomEnemy,
        RandomEnemiesNoRepeat,
        LowestHpEnemy,
        AdjacentEnemies,
        Self,
    }

    public enum EStatusEffect
    {
        None,
        Burn,
        Poison,
        Weak,
        Vulnerable,
        Shock,
        Regen,
        Barrier,
    }

    public enum EStatusStackingRule
    {
        DurationRefreshValueStack,
        ValueStackDurationRefresh,
        DurationRefresh,
        ValueStack,
    }

    public enum EStatusTickTiming
    {
        None,
        StartOfOwnerTurn,
        EndOfTargetTurn,
    }

    #endregion

    #region Enums - Build / Relic

    public enum ERelicRarity
    {
        Common,
        Rare,
        Epic,
        Legendary,
    }

    public enum ESkillRarity
    {
        Starter,
        Common,
        Rare,
        Epic,
    }

    public enum ESkillTargeting
    {
        SingleEnemy,
        AllEnemies,
        MultiEnemy,
        Self,
    }

    #endregion

    #region Enums - Map / Run

    public enum ENodeType
    {
        None,
        BattleNormal,
        BattleElite,
        Shop,
        Event,
        Rest,
        Boss,
    }

    public enum ERunState
    {
        None,
        StartRun,
        ChooseStartBonus,
        MapNavigation,
        ResolvingNode,
        Reward,
        EndRun,
    }

    public enum EEnemyCategory
    {
        Normal,
        Elite,
        Boss,
    }

    #endregion

    #region Enums - Event System

    public enum EEventType
    {
        OnBattleStart,
        OnBattleEnd,
        OnTurnStart,
        OnTurnEnd,
        OnPlayerTurnStart,
        OnPlayerTurnEnd,
        OnEnemyTurnStart,
        OnEnemyTurnEnd,
        OnMatch,
        OnFireMatch,
        OnWaterMatch,
        OnNatureMatch,
        OnLightningMatch,
        OnDarkMatch,
        OnCascade,
        OnSpecialTileActivated,
        OnDealDamage,
        OnTakeDamage,
        OnGainBarrier,
        OnGainMana,
        OnHeal,
        OnStatusApplied,
        OnStatusRemoved,
        OnEnemyDeath,
        OnPlayerDeath,
        OnSkillUsed,
        OnRelicAcquired,
        OnRelicRemoved,
        OnGoldChanged,
        OnHpChanged,
        OnManaChanged,
        OnRunStart,
        OnRunEnd,
        OnNodeEnter,
        OnBoardStabilized,
        UIRefresh,
    }

    #endregion

    #region Enums - Meta

    public enum EMetaCurrency
    {
        SoulShard,
    }

    #endregion

    #region Constants

    public const int BOARD_WIDTH = 8;
    public const int BOARD_HEIGHT = 8;
    public const int MIN_MATCH_COUNT = 3;
    public const int MAX_SKILL_SLOTS = 2;
    public const int SHOP_INVENTORY_SLOTS = 4;
    public const int MAX_SYNTHESIS_MATERIAL = 12;
    public const int REWARD_OFFER_COUNT = 3;
    public const int META_BASE_PER_RUN = 10;
    public const int META_PER_NORMAL = 2;
    public const int META_PER_ELITE = 6;
    public const int META_PER_BOSS = 20;

    #endregion
}
