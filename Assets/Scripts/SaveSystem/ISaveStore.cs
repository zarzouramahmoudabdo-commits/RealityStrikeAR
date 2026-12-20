namespace RealityStrike.SaveSystem
{
    /// <summary>
    /// Storage backend for the player profile. The local file store is used now;
    /// a cloud store can implement this interface later without changing game code.
    /// </summary>
    public interface ISaveStore
    {
        /// <summary>Loads the profile. Must never return null.</summary>
        SaveData Load();

        /// <summary>Persists the profile. Returns true on success.</summary>
        bool Save(SaveData data);
    }
}
