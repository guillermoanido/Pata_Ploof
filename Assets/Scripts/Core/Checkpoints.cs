using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FallingWizard.Core
{
    public static class Checkpoints
    {
        public const int CodeLength = 5;

        public const string Letters = "BCDFGHJKNPRSTXZ";

        const string FileName = "checkpoints.json";

        const int FormatVersion = 1;

        const int MostPerLevel = 30;

        static readonly List<Checkpoint> saved = new List<Checkpoint>();

        static Checkpoint dueBack;

        static bool isFileUnreadable;
        static bool hasWarnedAboutUnreadable;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => Forget();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Load()
        {
            Forget();

            SaveRead read = SaveFile.Read(FileName, out SaveData data);
            isFileUnreadable = read == SaveRead.Unreadable;

            if (read == SaveRead.Loaded && data.checkpoints != null)
                saved.AddRange(data.checkpoints.FindAll(IsWhole));
        }

        public static string Save(string level)
        {
            Checkpoint checkpoint = Keep(level);

            Write();
            return checkpoint.code;
        }

        public static string SaveAt(string level, Vector2 spot)
        {
            Checkpoint checkpoint = Keep(level);

            checkpoint.hasSpot = true;
            checkpoint.x = spot.x;
            checkpoint.y = spot.y;

            Write();
            return checkpoint.code;
        }

        public static bool TryGoBack(out string level)
        {
            dueBack = saved.FindLast(checkpoint =>
                checkpoint.hasSpot && Progress.IsThisRun(checkpoint.progress.runId));

            level = dueBack != null ? dueBack.level : string.Empty;

            if (dueBack != null)
                Progress.Restore(dueBack.progress);

            return dueBack != null;
        }

        public static bool TryTakeSpot(string level, out Vector2 spot)
        {
            Checkpoint due = dueBack;

            dueBack = null;
            spot = due != null ? new Vector2(due.x, due.y) : Vector2.zero;

            return due != null && due.level == level;
        }

        public static bool TryFind(string code, out Checkpoint found)
        {
            found = saved.Find(checkpoint => checkpoint.code == code);
            return found != null;
        }

        public static void EraseAll()
        {
            if (SaveFile.Delete(FileName))
                Forget();
            else
                saved.Clear();
        }

        static void Forget()
        {
            saved.Clear();
            dueBack = null;
            isFileUnreadable = false;
            hasWarnedAboutUnreadable = false;
        }

        static bool IsWhole(Checkpoint checkpoint) =>
            checkpoint != null && checkpoint.progress != null && checkpoint.progress.version > 0 &&
            !string.IsNullOrEmpty(checkpoint.code) && !string.IsNullOrEmpty(checkpoint.level);

        static Checkpoint Keep(string level)
        {
            string run = Progress.NameThisRun();
            Checkpoint checkpoint = TakeOut(run, level) ??
                                    new Checkpoint { code = MakeUnusedCode(), level = level };

            checkpoint.progress = Progress.TakeSnapshot();
            saved.Add(checkpoint);

            DropTheOldestIn(level);
            return checkpoint;
        }

        static Checkpoint TakeOut(string run, string level)
        {
            Checkpoint known = saved.Find(checkpoint =>
                checkpoint.progress.runId == run && checkpoint.level == level);

            saved.Remove(known);
            return known;
        }

        static string MakeUnusedCode()
        {
            string code = MakeCode();

            while (TryFind(code, out _))
                code = MakeCode();

            return code;
        }

        static string MakeCode()
        {
            var unused = new List<char>(Letters);
            var code = new char[CodeLength];

            for (int i = 0; i < CodeLength; i++)
            {
                int pick = Random.Range(0, unused.Count);
                code[i] = unused[pick];
                unused.RemoveAt(pick);
            }

            return new string(code);
        }

        static void DropTheOldestIn(string level)
        {
            List<Checkpoint> inLevel = saved.FindAll(checkpoint => checkpoint.level == level);

            for (int i = 0; i < inLevel.Count - MostPerLevel; i++)
                saved.Remove(inLevel[i]);
        }

        static void Write()
        {
            if (isFileUnreadable)
            {
                WarnOnceAboutNotSaving();
                return;
            }

            SaveFile.Write(FileName, new SaveData { version = FormatVersion, checkpoints = saved });
        }

        static void WarnOnceAboutNotSaving()
        {
            if (hasWarnedAboutUnreadable)
                return;

            hasWarnedAboutUnreadable = true;
            Debug.LogWarning($"Not saving checkpoint codes: {SaveFile.PathFor(FileName)} could not be " +
                             "read when the game started, and writing over it would throw away " +
                             "every code in there. Codes given now only work until the game closes. " +
                             "Relaunch once whatever is holding that file has let go of it.");
        }

        [Serializable]
        public class Checkpoint
        {
            public string code;
            public string level;
            public bool hasSpot;
            public float x;
            public float y;
            public Progress.SaveData progress;
        }

        [Serializable]
        class SaveData
        {
            public int version;
            public List<Checkpoint> checkpoints;
        }
    }
}
