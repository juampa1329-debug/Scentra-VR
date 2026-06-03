using System.IO;
using UnityEngine;

namespace Scentra.PanelesVR.LMS
{
    public sealed class SessionPersistenceSystem
    {
        public string RootDirectory { get; private set; }

        public string Initialize(string folderName)
        {
            RootDirectory = Path.Combine(Application.persistentDataPath, folderName);
            Directory.CreateDirectory(RootDirectory);
            return RootDirectory;
        }

        public string CreateSessionDirectory(string sessionId)
        {
            var directory = Path.Combine(RootDirectory, sessionId);
            Directory.CreateDirectory(directory);
            return directory;
        }

        public void WriteText(string directory, string fileName, string content)
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, fileName), content);
        }
    }
}
