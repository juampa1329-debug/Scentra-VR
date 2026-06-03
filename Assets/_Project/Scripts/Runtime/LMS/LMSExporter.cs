using System.Globalization;
using System.Text;

namespace Scentra.PanelesVR.LMS
{
    public sealed class LMSExporter
    {
        public string ExportTrainingRecordJson(StudentProfile profile, TrainingEvaluationRecord record)
        {
            var builder = new StringBuilder(1024);
            builder.Append('{');
            Pair(builder, "format", "scentra_lms_training_record", true);
            Pair(builder, "studentId", profile.StudentId);
            Pair(builder, "studentName", profile.DisplayName);
            Pair(builder, "cohortId", profile.CohortId);
            Pair(builder, "organizationId", profile.OrganizationId);
            Pair(builder, "sessionId", record.SessionId);
            Pair(builder, "scenarioId", record.ScenarioId);
            Pair(builder, "completedAtUtc", record.CompletedAtUtc);
            Pair(builder, "finalScore", record.FinalScore);
            Pair(builder, "safetyScore", record.SafetyScore);
            Pair(builder, "procedureScore", record.ProcedureScore);
            Pair(builder, "precisionScore", record.PrecisionScore);
            Pair(builder, "timeScore", record.TimeScore);
            Pair(builder, "grade", record.Grade);
            Pair(builder, "passed", record.Passed);
            Pair(builder, "certificateIssued", record.CertificateIssued);
            Pair(builder, "certificateId", record.CertificateId);
            builder.Append('}');
            return builder.ToString();
        }

        public string ExportXApiStatement(StudentProfile profile, TrainingEvaluationRecord record)
        {
            var verb = record.Passed ? "passed" : "failed";
            var builder = new StringBuilder(2048);
            builder.Append('{');
            builder.Append("\"actor\":{\"name\":\"").Append(Escape(profile.DisplayName)).Append("\",\"mbox\":\"mailto:").Append(Escape(profile.Email)).Append("\"},");
            builder.Append("\"verb\":{\"id\":\"http://adlnet.gov/expapi/verbs/").Append(verb).Append("\",\"display\":{\"en-US\":\"").Append(verb).Append("\"}},");
            builder.Append("\"object\":{\"id\":\"urn:scentra:scenario:").Append(Escape(record.ScenarioId)).Append("\",\"definition\":{\"name\":{\"en-US\":\"Solar Installation VR\"}}},");
            builder.Append("\"result\":{\"score\":{\"scaled\":").Append((record.FinalScore / 100f).ToString(CultureInfo.InvariantCulture)).Append(",\"raw\":").Append(record.FinalScore.ToString(CultureInfo.InvariantCulture)).Append(",\"min\":0,\"max\":100},\"success\":").Append(record.Passed ? "true" : "false").Append(",\"completion\":true},");
            builder.Append("\"context\":{\"registration\":\"").Append(Escape(record.SessionId)).Append("\"},");
            builder.Append("\"timestamp\":\"").Append(Escape(record.CompletedAtUtc)).Append("\"");
            builder.Append('}');
            return builder.ToString();
        }

        public string ExportScormManifest(StudentProfile profile, TrainingEvaluationRecord record)
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
                   "<manifest identifier=\"scentra-solar-installation-vr\" version=\"1.0\">\n" +
                   "  <metadata><schema>ADL SCORM</schema><schemaversion>2004 4th Edition Ready</schemaversion></metadata>\n" +
                   "  <organizations default=\"org1\"><organization identifier=\"org1\"><title>Solar Installation VR Certification</title></organization></organizations>\n" +
                   $"  <resources><resource identifier=\"session-{EscapeXml(record.SessionId)}\" type=\"webcontent\" href=\"training_record.json\" /></resources>\n" +
                   "</manifest>";
        }

        private static void Pair(StringBuilder builder, string key, string value, bool first = false)
        {
            if (!first)
                builder.Append(',');
            builder.Append('"').Append(Escape(key)).Append("\":\"").Append(Escape(value)).Append('"');
        }

        private static void Pair(StringBuilder builder, string key, float value)
        {
            builder.Append(',').Append('"').Append(Escape(key)).Append("\":").Append(value.ToString(CultureInfo.InvariantCulture));
        }

        private static void Pair(StringBuilder builder, string key, bool value)
        {
            builder.Append(',').Append('"').Append(Escape(key)).Append("\":").Append(value ? "true" : "false");
        }

        private static string Escape(string value)
        {
            return (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string EscapeXml(string value)
        {
            return (value ?? string.Empty)
                .Replace("&", "&amp;")
                .Replace("\"", "&quot;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;");
        }
    }
}
