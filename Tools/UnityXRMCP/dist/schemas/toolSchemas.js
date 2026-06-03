import { z } from "zod";
export const unityPathSchema = z
    .string()
    .min(1)
    .regex(/^Assets\/[A-Za-z0-9_./ -]+$/, "Path must stay inside Assets/");
export const objectIdSchema = z
    .string()
    .min(1)
    .max(80)
    .regex(/^[a-zA-Z0-9_.:-]+$/);
export const vector3Schema = z.object({
    x: z.number().finite(),
    y: z.number().finite(),
    z: z.number().finite()
});
export const quaternionEulerSchema = z.object({
    x: z.number().finite().default(0),
    y: z.number().finite().default(0),
    z: z.number().finite().default(0)
});
export const createXrSceneSchema = z.object({
    scenePath: unityPathSchema.default("Assets/_Project/Scenes/Training/SCN_XRTraining.unity"),
    sceneName: z.string().min(1).max(80).default("SCN_XRTraining"),
    includeXrOrigin: z.boolean().default(true),
    includeLighting: z.boolean().default(true),
    includeFloor: z.boolean().default(true)
});
export const setupXrOriginSchema = z.object({
    scenePath: unityPathSchema,
    originName: z.string().min(1).max(80).default("XR Origin - Quest 3"),
    position: vector3Schema.default({ x: 0, y: 0, z: 0 })
});
export const createXrGrabbableSchema = z.object({
    scenePath: unityPathSchema.optional(),
    prefabPath: unityPathSchema.optional(),
    objectName: z.string().min(1).max(80),
    objectId: objectIdSchema,
    shape: z.enum(["cube", "sphere", "cylinder"]).default("cube"),
    position: vector3Schema.default({ x: 0, y: 1, z: 1 }),
    scale: vector3Schema.default({ x: 0.25, y: 0.25, z: 0.25 }),
    mass: z.number().positive().max(50).default(1),
    questReady: z.boolean().default(true)
});
export const createSnapZoneSchema = z.object({
    scenePath: unityPathSchema.optional(),
    zoneName: z.string().min(1).max(80),
    zoneId: objectIdSchema,
    acceptedObjectId: objectIdSchema,
    position: vector3Schema,
    size: vector3Schema.default({ x: 0.5, y: 0.2, z: 0.5 }),
    maxPositionErrorMeters: z.number().positive().max(2).default(0.03),
    maxAngleErrorDegrees: z.number().positive().max(180).default(5)
});
export const createSocketInteractorSchema = z.object({
    scenePath: unityPathSchema.optional(),
    socketName: z.string().min(1).max(80),
    socketId: objectIdSchema,
    acceptedObjectId: objectIdSchema.optional(),
    position: vector3Schema,
    radius: z.number().positive().max(2).default(0.2)
});
export const registerXrEventSchema = z.object({
    targetObjectName: z.string().min(1).max(80),
    objectId: objectIdSchema,
    eventName: z.string().min(1).max(80).regex(/^[a-z0-9_]+$/),
    eventKind: z.enum(["grab", "release", "snap", "socket", "trigger", "tool_use", "validation"])
});
export const createInteractableToolSchema = z.object({
    scenePath: unityPathSchema.optional(),
    toolName: z.string().min(1).max(80),
    toolId: objectIdSchema,
    toolType: z.enum(["screwdriver", "torque_wrench", "multimeter", "generic"]),
    position: vector3Schema.default({ x: 0.5, y: 1, z: 1 }),
    validTargetTag: z.string().min(1).max(40).default("TrainingTarget")
});
export const createProcedureTriggerSchema = z.object({
    scenePath: unityPathSchema.optional(),
    triggerName: z.string().min(1).max(80),
    triggerId: objectIdSchema,
    stepId: objectIdSchema,
    requiredEvent: z.string().min(1).max(80).regex(/^[a-z0-9_]+$/),
    position: vector3Schema,
    size: vector3Schema.default({ x: 0.5, y: 0.5, z: 0.5 })
});
export const createValidationZoneSchema = z.object({
    scenePath: unityPathSchema.optional(),
    zoneName: z.string().min(1).max(80),
    zoneId: objectIdSchema,
    validationType: z.enum(["safety", "alignment", "presence", "polarity", "procedure"]),
    position: vector3Schema,
    size: vector3Schema.default({ x: 1, y: 1, z: 1 })
});
export const createQuestPrefabSchema = z.object({
    prefabPath: unityPathSchema,
    prefabName: z.string().min(1).max(80),
    objectId: objectIdSchema,
    category: z.enum(["panel", "tool", "cable", "mount", "inverter", "ppe", "generic"]),
    grabbable: z.boolean().default(false),
    usePrimitiveCollider: z.boolean().default(true)
});
export const configureOpenXrSchema = z.object({
    target: z.enum(["android"]).default("android"),
    enableMetaQuestSupport: z.boolean().default(true),
    enableQuestTouchPlus: z.boolean().default(true),
    packageName: z.string().regex(/^[a-z][a-z0-9_]*(\.[a-z][a-z0-9_]*)+$/).default("com.scentra.instalacionpanelesvr")
});
export const connectInteractionEventSchema = z.object({
    sourceObjectName: z.string().min(1).max(80),
    sourceEvent: z.enum(["grabbed", "released", "snapped", "socketed", "trigger_entered", "tool_used"]),
    simulationEvent: z.string().min(1).max(80).regex(/^[a-z0-9_]+$/),
    objectId: objectIdSchema,
    correctByDefault: z.boolean().default(true)
});
export const toolSchemas = {
    create_xr_scene: createXrSceneSchema,
    setup_xr_origin: setupXrOriginSchema,
    create_xr_grabbable: createXrGrabbableSchema,
    create_snap_zone: createSnapZoneSchema,
    create_socket_interactor: createSocketInteractorSchema,
    register_xr_event: registerXrEventSchema,
    create_interactable_tool: createInteractableToolSchema,
    create_procedure_trigger: createProcedureTriggerSchema,
    create_validation_zone: createValidationZoneSchema,
    create_quest_prefab: createQuestPrefabSchema,
    configure_openxr: configureOpenXrSchema,
    connect_interaction_event: connectInteractionEventSchema
};
