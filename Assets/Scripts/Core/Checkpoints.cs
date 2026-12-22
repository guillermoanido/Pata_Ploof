using System;
using System.Collections.Generic;
using UnityEngine;

namespace FallingWizard.Core
{
    public static class Checkpoints
    {
        const string FileName = "checkpoints.json";

        const int FormatVersion = 2;

        const int MostPerLevel = 30;

        static readonly List<Checkpoint> lanterns = new List<Checkpoint>();
        static readonly List<Checkpoint> worldStarts = new List<Checkpoint>();
        static readonly GuardedSaveFile file = new GuardedSaveFile(FileName, "lanterns and world starts");

        static Checkpoint dueBack;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => Forget();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Load()
        {
            Forget();

            if (file.Read(out SaveData data) != SaveRead.Loaded)
                return;

            KeepTheWholeOnes(data.checkpoints, lanterns);
            KeepTheWholeOnes(data.worldStarts, worldStarts);
        }

        public static void SaveAt(string level, Vector2 spot)
        {
            Checkpoint lantern = Keep(level);

            lantern.hasSpot = true;
            lantern.x = spot.x;
            lantern.y = spot.y;

            Write();
        }

        public static void SaveFirstArrival(int world, string level)
        {
            if (HasWorldStart(world))
                return;

            Progress.SaveData progress = Progress.TakeSnapshot();
            progress.runId = string.Empty;

            worldStarts.Add(new Checkpoint
            {
                level = level,
                world = world,
                savedAt = DateTime.UtcNow.Ticks,
                progress = progress,
            });

            Write();
        }

        public static bool HasWorldStart(int world) =>
            worldStarts.Exists(start => start.world == world);

        public static void RollBackTheRun()
        {
            if (TryFindLastLantern(out Checkpoint lantern))
                Progress.Restore(lantern.progress);
            else
                Progress.ResetSave();
        }

        public static List<Checkpoint> PlacesToComeBackTo()
        {
            var places = new List<Checkpoint>(worldStarts);

            if (TryFindLastLantern(out Checkpoint lantern))
                places.Add(lantern);

            places.Sort((first, second) => second.savedAt.CompareTo(first.savedAt));
            return places;
        }

        public static string GoBackTo(Checkpoint place)
        {
            Progress.Restore(place.progress);
            dueBack = place.hasSpot ? place : null;

            return place.level;
        }

        public static bool TryTakeSpot(string level, out Vector2 spot)
        {
            Checkpoint due = dueBack;

            dueBack = null;
            spot = due != null ? new Vector2(due.x, due.y) : Vector2.zero;

            return due != null && due.level == level;
        }

        public static void EraseAll()
        {
            file.Delete();
            Forget();
        }

        static void Forget()
        {
            lanterns.Clear();
            worldStarts.Clear();
            dueBack = null;
        }

        static void KeepTheWholeOnes(List<Checkpoint> read, List<Checkpoint> into)
        {
            if (read != null)
                into.AddRange(read.FindAll(IsWhole));
        }

        static bool IsWhole(Checkpoint checkpoint) =>
            checkpoint != null && checkpoint.progress != null && checkpoint.progress.version > 0 &&
            !string.IsNullOrEmpty(checkpoint.level) && (checkpoint.hasSpot || checkpoint.IsWorldStart);

        static Checkpoint Keep(string level)
        {
            string run = Progress.NameThisRun();
            Checkpoint lantern = TakeOut(run, level) ?? new Checkpoint { level = level };

            lantern.savedAt = DateTime.UtcNow.Ticks;
            lantern.progress = Progress.TakeSnapshot();
            lanterns.Add(lantern);

            DropTheOldestIn(level);
            return lantern;
        }

        static Checkpoint TakeOut(string run, string level)
        {
            Checkpoint known = lanterns.Find(checkpoint =>
                checkpoint.progress.runId == run && checkpoint.level == level);

            lanterns.Remove(known);
            return known;
        }

        static void DropTheOldestIn(string level)
        {
            List<Checkpoint> inLevel = lanterns.FindAll(checkpoint => checkpoint.level == level);

            for (int i = 0; i < inLevel.Count - MostPerLevel; i++)
                lanterns.Remove(inLevel[i]);
        }

        static void Write() => file.Write(new SaveData
        {
            version = FormatVersion,
            checkpoints = lanterns,
            worldStarts = worldStarts,
        });

        static bool TryFindLastLantern(out Checkpoint lantern)
        {
            lantern = lanterns.FindLast(checkpoint => Progress.IsThisRun(checkpoint.progress.runId));
            return lantern != null;
        }

        [Serializable]
        public class Checkpoint
        {
            public string level;
            public int world;
            public bool hasSpot;
            public float x;
            public float y;
            public long savedAt;
            public Progress.SaveData progress;

            public bool IsWorldStart => world > 0;
        }

        [Serializable]
        class SaveData
        {
            public int version;
            public List<Checkpoint> checkpoints;
            public List<Checkpoint> worldStarts;
        }
    }
}
