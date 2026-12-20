using System;
using System.IO;
using UnityEngine;

namespace RealityStrike.SaveSystem
{
    /// <summary>
    /// Stores the profile as JSON in Application.persistentDataPath.
    /// Writes to a temporary file first so a crash cannot leave a half-written save.
    /// A corrupt file is copied to "*.corrupt" and a fresh profile is returned.
    /// </summary>
    public sealed class LocalFileSaveStore : ISaveStore
    {
        private readonly string path;

        public LocalFileSaveStore(string fileName)
        {
            path = Path.Combine(Application.persistentDataPath, fileName);
        }

        /// <inheritdoc />
        public SaveData Load()
        {
            try
            {
                if (!File.Exists(path))
                {
                    return new SaveData();
                }

                string json = File.ReadAllText(path);
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                return data ?? new SaveData();
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[RealityStrike] Save file unreadable, starting fresh: " + exception.Message);
                BackupCorruptFile();
                return new SaveData();
            }
        }

        /// <inheritdoc />
        public bool Save(SaveData data)
        {
            if (data == null)
            {
                return false;
            }

            try
            {
                string temp = path + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(data));
                File.Copy(temp, path, true);
                File.Delete(temp);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[RealityStrike] Could not write save file: " + exception.Message);
                return false;
            }
        }

        private void BackupCorruptFile()
        {
            try
            {
                if (File.Exists(path))
                {
                    File.Copy(path, path + ".corrupt", true);
                }
            }
            catch (Exception)
            {
                // Nothing else can be done; the corrupt file will be overwritten on the next save.
            }
        }
    }
}
