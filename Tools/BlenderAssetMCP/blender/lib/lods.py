import bpy

from .common import active_object_or_named, scene_metrics, select_only


def create_lods(payload, project_root):
    target = active_object_or_named(payload["targetObject"])
    prefix = payload.get("namePrefix") or target.name

    for index, ratio in enumerate(payload.get("levels", [0.6, 0.3, 0.15]), start=1):
        lod = target.copy()
        lod.data = target.data.copy()
        lod.name = f"{prefix}_LOD{index}"
        bpy.context.collection.objects.link(lod)
        select_only(lod)
        modifier = lod.modifiers.new(f"MCP_LOD{index}_Decimate", "DECIMATE")
        modifier.ratio = ratio
        bpy.ops.object.modifier_apply(modifier=modifier.name)

    target.name = f"{prefix}_LOD0"
    return {"metrics": scene_metrics()}
