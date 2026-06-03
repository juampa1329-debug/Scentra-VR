using System;
using System.Collections.Generic;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.LMS
{
    public sealed class LMSIntegrationManager : MonoBehaviour
    {
        [SerializeField] private string lmsDirectory = "LMS";
        [SerializeField] private string scenarioId = "solar_installation_vr_full";
        [SerializeField] private float minimumCertificationScore = 80f;

        private readonly StudentProfileSystem _studentProfiles = new();
        private readonly EvaluationHistorySystem _history = new();
        private readonly SessionPersistenceSystem _persistence = new();
        private readonly LMSExporter _exporter = new();
        private CertificationManager _certificationManager;
        private StudentProfile _student;
        private bool _exported;

        private void Awake()
        {
            var root = _persistence.Initialize(lmsDirectory);
            _student = _studentProfiles.LoadOrCreate(root);
            _history.Load(root);
            _certificationManager = new CertificationManager(minimumCertificationScore);
        }

        private void OnEnable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Subscribe(SimulationEventTypes.EvaluationFinalized, OnEvaluationFinalized);
        }

        private void OnDisable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Unsubscribe(SimulationEventTypes.EvaluationFinalized, OnEvaluationFinalized);
        }

        private void OnEvaluationFinalized(ISimulationEvent evt)
        {
            if (_exported)
                return;

            var result = FindFirstObjectByType<EvaluationManager>()?.CurrentResult;
            if (result == null)
                result = ResultFromEvent(evt);

            Persist(result, evt);
            _exported = true;
        }

        private void Persist(Scentra.PanelesVR.Data.AssessmentResult result, ISimulationEvent evt)
        {
            var sessionId = evt.Metadata.TryGetValue("session_id", out var eventSessionId)
                ? eventSessionId
                : $"lms_session_{DateTime.UtcNow:yyyyMMdd_HHmmss}";

            var record = new TrainingEvaluationRecord
            {
                SessionId = sessionId,
                StudentId = _student.StudentId,
                ScenarioId = scenarioId,
                CompletedAtUtc = DateTime.UtcNow.ToString("O"),
                FinalScore = result.FinalScore,
                SafetyScore = result.SafetyScore,
                ProcedureScore = result.ProcedureScore,
                PrecisionScore = result.PrecisionScore,
                TimeScore = result.TimeScore,
                Grade = result.Grade,
                Passed = result.Passed
            };

            CertificationRecord certificate = null;
            if (_certificationManager.IsEligible(result))
            {
                certificate = _certificationManager.Issue(_student, result, scenarioId);
                record.CertificateIssued = true;
                record.CertificateId = certificate.CertificateId;
            }

            _history.AddRecord(record);
            _history.Save(_persistence.RootDirectory);
            _studentProfiles.Save(_persistence.RootDirectory);

            var directory = _persistence.CreateSessionDirectory(record.SessionId);
            _persistence.WriteText(directory, "training_record.json", _exporter.ExportTrainingRecordJson(_student, record));
            _persistence.WriteText(directory, "xapi_statement.json", _exporter.ExportXApiStatement(_student, record));
            _persistence.WriteText(directory, "imsmanifest.xml", _exporter.ExportScormManifest(_student, record));
            if (certificate != null)
                _persistence.WriteText(directory, "certificate.json", JsonUtility.ToJson(certificate, true));

            PublishLmsExported(record);
            Debug.Log($"LMS package exported: {directory}");
        }

        private static Scentra.PanelesVR.Data.AssessmentResult ResultFromEvent(ISimulationEvent evt)
        {
            return new Scentra.PanelesVR.Data.AssessmentResult
            {
                FinalScore = ReadFloat(evt, "final_score"),
                SafetyScore = ReadFloat(evt, "safety_score"),
                ProcedureScore = ReadFloat(evt, "procedure_score"),
                PrecisionScore = ReadFloat(evt, "precision_score"),
                TimeScore = ReadFloat(evt, "time_score"),
                Grade = evt.Metadata.TryGetValue("grade", out var grade) ? grade : "N/A",
                Passed = evt.Correct == true
            };
        }

        private static float ReadFloat(ISimulationEvent evt, string key)
        {
            return evt.Metadata.TryGetValue(key, out var value) && float.TryParse(value, out var parsed) ? parsed : 0f;
        }

        private void PublishLmsExported(TrainingEvaluationRecord record)
        {
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                "lms_record_exported",
                "lms",
                true,
                metadata: new Dictionary<string, string>
                {
                    { "session_id", record.SessionId },
                    { "student_id", record.StudentId },
                    { "certificate_issued", record.CertificateIssued.ToString() },
                    { "certificate_id", record.CertificateId ?? string.Empty }
                }));
        }
    }
}
