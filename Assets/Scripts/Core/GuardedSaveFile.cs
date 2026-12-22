using UnityEngine;

namespace FallingWizard.Core
{
    public class GuardedSaveFile
    {
        readonly string fileName;
        readonly string contents;

        bool isUnreadable;
        bool hasWarned;

        public GuardedSaveFile(string fileName, string contents)
        {
            this.fileName = fileName;
            this.contents = contents;
        }

        public string Path => SaveFile.PathFor(fileName);

        public SaveRead Read<T>(out T data) where T : class
        {
            AllowWriting();

            SaveRead read = SaveFile.Read(fileName, out data);
            isUnreadable = read == SaveRead.Unreadable;
            return read;
        }

        public bool Write<T>(T data) where T : class
        {
            if (!isUnreadable)
                return SaveFile.Write(fileName, data);

            WarnOnceAboutNotWriting();
            return false;
        }

        public void Delete()
        {
            if (SaveFile.Delete(fileName))
                AllowWriting();
        }

        void AllowWriting()
        {
            isUnreadable = false;
            hasWarned = false;
        }

        void WarnOnceAboutNotWriting()
        {
            if (hasWarned)
                return;

            hasWarned = true;
            Debug.LogWarning($"Not saving {contents}: {Path} could not be read at launch, so it is " +
                             "left untouched until the next launch.");
        }
    }
}
