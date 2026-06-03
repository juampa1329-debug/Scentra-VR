import { toolSchemas } from "../schemas/toolSchemas.js";
import { UnityFileQueue } from "../transport/fileQueue.js";
import { Logger } from "../logging/logger.js";
const definitions = [
    {
        name: "create_xr_scene",
        description: "Create a minimal Unity XR training scene with optional floor, light, and XR Origin.",
        schema: toolSchemas.create_xr_scene.shape
    },
    {
        name: "setup_xr_origin",
        description: "Add or reposition an XR Origin configured for Quest controller workflows.",
        schema: toolSchemas.setup_xr_origin.shape
    },
    {
        name: "create_xr_grabbable",
        description: "Create a deterministic XR Grab Interactable object or prefab.",
        schema: toolSchemas.create_xr_grabbable.shape
    },
    {
        name: "create_snap_zone",
        description: "Create a snap validation zone with accepted object and alignment tolerances.",
        schema: toolSchemas.create_snap_zone.shape
    },
    {
        name: "create_socket_interactor",
        description: "Create an XR Socket Interactor configured for a training object.",
        schema: toolSchemas.create_socket_interactor.shape
    },
    {
        name: "register_xr_event",
        description: "Register an XR event bridge on an existing object.",
        schema: toolSchemas.register_xr_event.shape
    },
    {
        name: "create_interactable_tool",
        description: "Create a Quest-ready interactable training tool with event metadata.",
        schema: toolSchemas.create_interactable_tool.shape
    },
    {
        name: "create_procedure_trigger",
        description: "Create a trigger volume that emits procedural training events.",
        schema: toolSchemas.create_procedure_trigger.shape
    },
    {
        name: "create_validation_zone",
        description: "Create a validation zone for safety, alignment, presence, polarity, or procedure checks.",
        schema: toolSchemas.create_validation_zone.shape
    },
    {
        name: "create_quest_prefab",
        description: "Create an optimized prefab shell for Quest-ready simulator assets.",
        schema: toolSchemas.create_quest_prefab.shape
    },
    {
        name: "configure_openxr",
        description: "Configure Unity project settings for OpenXR and Meta Quest support.",
        schema: toolSchemas.configure_openxr.shape
    },
    {
        name: "connect_interaction_event",
        description: "Connect a Unity interaction event to a simulation event name.",
        schema: toolSchemas.connect_interaction_event.shape
    }
];
export function registerUnityXrTools(server) {
    const queue = new UnityFileQueue();
    const logger = new Logger();
    for (const definition of definitions) {
        server.tool(definition.name, definition.description, definition.schema, async (args) => {
            const parsed = toolSchemas[definition.name].parse(args);
            const command = await queue.enqueue(definition.name, parsed);
            logger.write("info", "Queued Unity XR MCP command", {
                id: command.id,
                action: command.action
            });
            return {
                content: [
                    {
                        type: "text",
                        text: JSON.stringify({
                            queued: true,
                            commandId: command.id,
                            action: command.action,
                            next: "Open Unity or run UnityXrMcpBridge.ProcessPendingCommands from the Editor."
                        }, null, 2)
                    }
                ]
            };
        });
    }
}
