namespace RealityStrike.Core
{
    /// <summary>The gameplay mode selected by the player.</summary>
    public enum GameMode
    {
        None = 0,
        ArPractice = 1,
        SoloSurvival = 2,
        Multiplayer = 3
    }

    /// <summary>High level application flow state.</summary>
    public enum GameFlowState
    {
        Boot = 0,
        Menu = 1,
        Setup = 2,
        Placement = 3,
        Playing = 4,
        Paused = 5,
        GameOver = 6
    }

    /// <summary>Weapon families available in the game.</summary>
    public enum WeaponType
    {
        LaserRifle = 0,
        RapidFire = 1,
        Precision = 2,
        Heavy = 3
    }
}
