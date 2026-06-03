import bpy

from .common import active_object_or_named, scene_metrics, select_only


def generate_collider(payload, project_root):
    target = active_object_or_named(payload["targetObject"])
    collider_type = payload["colliderType"]
    output_name = payload.get("outputName") or f"COL_{target.name}"

    if collider_type == "box":
        bpy.ops.mesh.primitive_cube_add(size=1, location=target.location)
        collider = bpy.context.object
        collider.dimensions = target.dimensions
        collider.rotation_euler = target.rotation_euler
    elif collider_type == "sphere":
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=8, radius=max(target.dimensions) * 0.5, location=target.location)
        collider = bpy.context.object
    elif collider_type == "capsule":
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=8, radius=max(target.dimensions.x, target.dimensions.y) * 0.5, location=target.location)
        collider = bpy.context.object
        collider.scale.z = max(target.dimensions.z, 0.1)
    else:
        collider = target.copy()
        collider.data = target.data.copy()
        bpy.context.collection.objects.link(collider)
        select_only(collider)
        modifier = collider.modifiers.new("MCP_Collider_Decimate", "DECIMATE")
        modifier.ratio = 0.15 if collider_type == "low_poly_mesh" else 0.35
        bpy.ops.object.modifier_apply(modifier=modifier.name)

    collider.name = output_name
    collider.display_type = "WIRE"
    collider.hide_render = True
    collider["unity_collider"] = collider_type
    return {"metrics": scene_metrics()}
