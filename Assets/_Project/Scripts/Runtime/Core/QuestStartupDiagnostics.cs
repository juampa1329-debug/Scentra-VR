using System;
using System.IO;
using UnityEngine;

namespace Scentra.PanelesVR.Core
{
    public static class QuestStartupDiagnostics
    {
        private const string FileName = "quest_startup.log";
        private static string _path;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            try
            {
                _path = Path.Combine(Application.persistentDataPath, FileName);
                Write("startup diagnostics initialized");
                Write($"platform={Application.platform} unity={Application.unityVersion} dataPath={Application.dataPath}");
                Application.logMessageReceived += OnLogMessageReceived;
            }
            catch
            {
                // Startup diagnostics must never block boot on restricted devices.
            }
        }

        private static void OnLogMessageReceived(string condition, string stackTrace, LogType type)
        {
            if (type != LogType.Exception && type != LogType.Error && type != LogType.Assert)
                return;

            Write($"{type}: {condition}\n{stackTrace}");
        }

        public static void Write(string message)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_path))
                    _path = Path.Combine(Application.persistentDataPath, FileName);

                File.AppendAllText(_path, $"{DateTime.UtcNow:O} {message}\n");
            }
            catch
            {
                // File IO can fail on early startup; diagnostics are best-effort only.
            }
        }
    }
}
