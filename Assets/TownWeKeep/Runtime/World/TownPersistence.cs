using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace TownWeKeep
{
    internal sealed class TownPersistence
    {
        private readonly string savePath;
        private readonly string backupPath;

        public TownPersistence()
        {
            savePath = Path.Combine(Application.persistentDataPath, "town.json");
            backupPath = savePath + ".backup";
        }

        public bool HasSave => File.Exists(savePath) || File.Exists(backupPath);

        public bool TrySave(TownSimulation town, out string message)
        {
            string temporary = savePath + ".writing";
            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                byte[] contents = Encoding.UTF8.GetBytes(JsonUtility.ToJson(town.State, true));
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    stream.Write(contents, 0, contents.Length);
                    stream.Flush(true);
                }

                if (File.Exists(savePath))
                    File.Replace(temporary, savePath, backupPath);
                else
                    File.Move(temporary, savePath);

                message = "Town saved.";
                return true;
            }
            catch (Exception exception) when (IsFileOperationError(exception))
            {
                Debug.LogWarning($"Town save failed: {exception.Message}");
                message = "Could not save your town. Your existing save is still available.";
                return false;
            }
        }

        public bool TryLoad(out TownSimulation town, out string message)
        {
            if (TryRead(savePath, out town))
            {
                message = "Town loaded.";
                return true;
            }

            if (TryRead(backupPath, out town))
            {
                message = "Loaded the previous save. The latest save could not be opened.";
                return true;
            }

            message = HasSave ? "Could not open this save." : "There is no saved town yet.";
            return false;
        }

        private static bool TryRead(string path, out TownSimulation town)
        {
            town = null;
            if (!File.Exists(path))
                return false;

            try
            {
                TownState state = JsonUtility.FromJson<TownState>(File.ReadAllText(path, Encoding.UTF8));
                town = new TownSimulation(state);
                return true;
            }
            catch (Exception exception) when (IsFileOperationError(exception))
            {
                Debug.LogWarning($"Town save could not be read: {exception.Message}");
                return false;
            }
        }

        private static bool IsFileOperationError(Exception exception)
        {
            return exception is IOException || exception is UnauthorizedAccessException
                || exception is ArgumentException || exception is InvalidOperationException
                || exception is System.Security.SecurityException;
        }
    }
}
