# Data-Driven Procedure and Evaluation

## Goal

The solar simulator now uses configurable assets for its training procedure and assessment profile. This lets the platform support new procedures and industries without recompiling runtime code.

## Assets

- `Assets/_Project/ScriptableObjects/ProcedureDefinitions/SolarInstallation/PRC_SolarInstallationIndustrial.asset`
- `Assets/_Project/ScriptableObjects/ProcedureDefinitions/SolarInstallation/STEP_*.asset`
- `Assets/_Project/ScriptableObjects/AssessmentProfiles/ASP_SolarInstallationIndustrial.asset`

## Runtime Flow

1. `MultiStepProcedureManager` receives a `ProcedureDefinition`.
2. The definition creates ordered `ProcedureStepRuntime` instances.
3. `ProcedureSequenceValidator` validates incoming events against the current procedural state.
4. `EvaluationManager` uses the assigned `AssessmentProfile`.
5. If no profile is assigned directly, evaluation resolves the active procedure profile through runtime services.

## Extension Rule

New simulators should create new `ProcedureDefinition` and `AssessmentProfile` assets instead of modifying `MultiStepProcedureManager` or `ScoringEngine`.

## Current Solar Procedure

1. Verificar EPP
2. Verificar estructura
3. Instalar soporte
4. Fijar soporte
5. Instalar panel
6. Conectar positivo
7. Conectar negativo
8. Validar polaridad
9. Verificar conexiones
10. Activar sistema

## Regression Coverage

EditMode tests cover:

- procedure asset ordering
- skipped step detection
- scoring weights and critical safety penalty behavior

Results are written to:

- `unity-test-results-phase2-editmode.xml`
