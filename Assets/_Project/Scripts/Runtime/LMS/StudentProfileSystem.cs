using System.IO;
using UnityEngine;

namespace Scentra.PanelesVR.LMS
{
    public sealed class StudentProfileSystem
    {
        private const string FileName = "student_profile.json";

        public StudentProfile ActiveProfile { get; private set; }

        public StudentProfile LoadOrCreate(string rootDirectory)
        {
            Directory.CreateDirectory(rootDirectory);
            var path = Path.Combine(rootDirectory, FileName);
            if (File.Exists(path))
            {
                ActiveProfile = JsonUtility.FromJson<StudentProfile>(File.ReadAllText(path));
                return ActiveProfile;
            }

            ActiveProfile = new StudentProfile();
            File.WriteAllText(path, JsonUtility.ToJson(ActiveProfile, true));
            return ActiveProfile;
        }

        public void Save(string rootDirectory)
        {
            if (ActiveProfile == null)
                ActiveProfile = new StudentProfile();

            Directory.CreateDirectory(rootDirectory);
            File.WriteAllText(Path.Combine(rootDirectory, FileName), JsonUtility.ToJson(ActiveProfile, true));
        }
    }
}
