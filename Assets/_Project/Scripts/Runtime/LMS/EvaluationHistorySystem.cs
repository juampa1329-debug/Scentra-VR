using System.IO;
using System.Linq;
using UnityEngine;

namespace Scentra.PanelesVR.LMS
{
    public sealed class EvaluationHistorySystem
    {
        private const string FileName = "evaluation_history.json";

        public EvaluationHistory History { get; private set; } = new();

        public void Load(string rootDirectory)
        {
            Directory.CreateDirectory(rootDirectory);
            var path = Path.Combine(rootDirectory, FileName);
            if (File.Exists(path))
                History = JsonUtility.FromJson<EvaluationHistory>(File.ReadAllText(path)) ?? new EvaluationHistory();
        }

        public void AddRecord(TrainingEvaluationRecord record)
        {
            History.Records.Add(record);
        }

        public float BestScoreFor(string scenarioId)
        {
            return History.Records
                .Where(record => record.ScenarioId == scenarioId)
                .Select(record => record.FinalScore)
                .DefaultIfEmpty(0f)
                .Max();
        }

        public void Save(string rootDirectory)
        {
            Directory.CreateDirectory(rootDirectory);
            File.WriteAllText(Path.Combine(rootDirectory, FileName), JsonUtility.ToJson(History, true));
        }
    }
}
