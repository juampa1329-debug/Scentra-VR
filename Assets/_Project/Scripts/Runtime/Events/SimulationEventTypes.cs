namespace Scentra.PanelesVR.Events
{
    public static class SimulationEventTypes
    {
        public const string Any = "*";
        public const string ObjectGrabbed = "object_grabbed";
        public const string ObjectMoved = "object_moved";
        public const string ObjectReleased = "object_released";
        public const string ObjectDropped = "object_dropped";
        public const string ObjectSnapped = "object_snapped";
        public const string ObjectSocketed = "object_socketed";
        public const string ObjectUnsocketed = "object_unsocketed";
        public const string ToolUsed = "tool_used";
        public const string WrongToolUsed = "wrong_tool_used";
        public const string PanelInstalled = "panel_installed";
        public const string PanelPlaced = "panel_placed";
        public const string PanelAligned = "panel_aligned";
        public const string PanelMisaligned = "panel_misaligned";
        public const string CableConnected = "cable_connected";
        public const string CableDisconnected = "cable_disconnected";
        public const string ElectricalConnectionStarted = "electrical_connection_started";
        public const string ElectricalConnectionCompleted = "electrical_connection_completed";
        public const string ElectricalConnectionIncomplete = "electrical_connection_incomplete";
        public const string WrongSocket = "wrong_socket";
        public const string CableMismatch = "cable_mismatch";
        public const string DangerousConnection = "dangerous_connection";
        public const string PolarityVerified = "polarity_verified";
        public const string PolarityError = "polarity_error";
        public const string SafetyViolation = "safety_violation";
        public const string PpeVerified = "ppe_verified";
        public const string StructureVerified = "structure_verified";
        public const string SupportInstalled = "support_installed";
        public const string SupportFixed = "support_fixed";
        public const string ConnectionsVerified = "connections_verified";
        public const string SystemActivated = "system_activated";
        public const string ProcedureStepStarted = "procedure_step_started";
        public const string ProcedureStepCompleted = "procedure_step_completed";
        public const string ProcedureError = "procedure_error";
        public const string ScoreUpdated = "score_updated";
        public const string HintRequested = "hint_requested";
        public const string AIInstructorMessage = "ai_instructor_message";
        public const string SessionStarted = "session_started";
        public const string SessionCompleted = "session_completed";
        public const string EvaluationFinalized = "evaluation_finalized";
    }
}
