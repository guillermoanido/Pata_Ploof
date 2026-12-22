using System;
using System.IO;
using UnityEngine;

namespace FallingWizard.Core
{
    public enum SaveRead
    {
        Missing,
        Loaded,
        Unreadable,
    }

    public static class SaveFile
    {
        const string FolderName = "Saves";

        const string TemporaryExtension = ".tmp";
        const string BackupExtension = ".bak";
        const string CorruptExtension = ".corrupt";
        const string ProbeName = "write.probe";

        static string folder;
        static bool hasAnnounced;

        static string Folder
        {
            get
            {
                if (folder == null)
                    folder = ChooseFolder();

                return folder;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay()
        {
            folder = null;
            hasAnnounced = false;
        }

        public static string PathFor(string fileName) => Path.Combine(Folder, fileName);

        public static void Announce()
        {
            if (hasAnnounced)
                return;

            hasAnnounced = true;
            Debug.Log($"Falling Wizard saves live in {Folder}");
        }

        public static SaveRead Read<T>(string fileName, out T data) where T : class
        {
            data = null;

            string path = PathFor(fileName);
            SaveRead fileRead = ReadText(path, out string text);

            if (fileRead != SaveRead.Loaded)
                return fileRead;

            if (string.IsNullOrWhiteSpace(text))
                return SaveRead.Missing;

            data = ParseJson<T>(path, text);

            if (data != null)
                return SaveRead.Loaded;

            Quarantine(path);
            return SaveRead.Missing;
        }

        public static bool Write<T>(string fileName, T data) where T : class
        {
            if (data == null)
            {
                Debug.LogWarning($"Refusing to write nothing to '{fileName}'.");
                return false;
            }

            string path = PathFor(fileName);
            string temporaryPath = path + TemporaryExtension;

            try
            {
                WriteThroughTemporaryFile(data, temporaryPath, path);
                return true;
            }
            catch (Exception error)
            {
                Debug.LogWarning($"Could not save to {path}. {error.Message}");
                DeleteQuietly(temporaryPath);
                return false;
            }
        }

        public static bool Delete(string fileName)
        {
            string path = PathFor(fileName);

            try
            {
                File.Delete(path);
                return true;
            }
            catch (Exception error)
            {
                Debug.LogWarning($"Could not delete {path}; it comes back next launch. {error.Message}");
                return false;
            }
        }

        static SaveRead ReadText(string path, out string text)
        {
            text = null;

            try
            {
                if (!File.Exists(path))
                    return SaveRead.Missing;

                text = File.ReadAllText(path);
                return SaveRead.Loaded;
            }
            catch (Exception error)
            {
                Debug.LogWarning($"Could not open {path}; starting blank and leaving it untouched. " +
                                 error.Message);
                return SaveRead.Unreadable;
            }
        }

        static T ParseJson<T>(string path, string text) where T : class
        {
            try
            {
                return JsonUtility.FromJson<T>(text);
            }
            catch (Exception error)
            {
                Debug.LogWarning($"{path} is not readable JSON. {error.Message}");
                return null;
            }
        }

        static void Quarantine(string path)
        {
            string kept = path + CorruptExtension;

            try
            {
                DeleteQuietly(kept);
                File.Move(path, kept);
                Debug.LogWarning($"{path} could not be understood; it was set aside as {kept}.");
            }
            catch (Exception error)
            {
                Debug.LogWarning($"{path} could not be understood or set aside; it will be written " +
                                 $"over. {error.Message}");
            }
        }

        static void WriteThroughTemporaryFile(object data, string temporaryPath, string path)
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(temporaryPath, JsonUtility.ToJson(data, true));

            if (File.Exists(path))
                ReplaceOrMove(temporaryPath, path);
            else
                File.Move(temporaryPath, path);
        }

        static void ReplaceOrMove(string temporaryPath, string path)
        {
            if (TryReplace(temporaryPath, path))
                return;

            MoveWithBackup(temporaryPath, path);
        }

        static bool TryReplace(string temporaryPath, string path)
        {
            try
            {
                File.Replace(temporaryPath, path, null);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        static void MoveWithBackup(string temporaryPath, string path)
        {
            string backup = path + BackupExtension;

            DeleteQuietly(backup);
            File.Move(path, backup);

            try
            {
                File.Move(temporaryPath, path);
            }
            catch (Exception)
            {
                File.Move(backup, path);
                throw;
            }

            DeleteQuietly(backup);
        }

        static void DeleteQuietly(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception)
            {
            }
        }

        static string ChooseFolder()
        {
#if UNITY_EDITOR
            return GetFolderBesideTheGame();
#else
            if (Application.platform != RuntimePlatform.OSXPlayer)
            {
                string beside = GetFolderBesideTheGame();

                if (IsWritable(beside))
                    return beside;

                Debug.LogWarning($"Cannot write to {beside}; saving to the system's save folder instead.");
            }

            return Path.GetFullPath(Path.Combine(Application.persistentDataPath, FolderName));
#endif
        }

        static string GetFolderBesideTheGame() =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "..", FolderName));

        static bool IsWritable(string directory)
        {
            string probe = Path.Combine(directory, ProbeName);

            try
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(probe, string.Empty);
                File.Delete(probe);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
