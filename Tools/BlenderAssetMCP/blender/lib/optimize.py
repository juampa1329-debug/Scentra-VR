import bpy

from .common import mesh_objects, scene_metrics, select_only, triangle_count


def optimize_mesh(payload, project_root):
    for obj in mesh_objects(payload.get("targetObject")):
        select_only(obj)

        if payload.get("removeLooseGeometry", True):
            bpy.ops.object.mode_set(mode="EDIT")
            bpy.ops.mesh.delete_loose()
            bpy.ops.object.mode_set(mode="OBJECT")

        if payload.get("mergeByDistance", True):
            bpy.ops.object.mode_set(mode="EDIT")
            bpy.ops.mesh.remove_doubles(threshold=payload.get("mergeDistance", 0.001))
            bpy.ops.object.mode_set(mode="OBJECT")

        if payload.get("recalculateNormals", True):
            bpy.ops.object.mode_set(mode="EDIT")
            bpy.ops.mesh.normals_make_consistent(inside=False)
            bpy.ops.object.mode_set(mode="OBJECT")

    return {"metrics": scene_metrics()}


def decimate_mesh(payload, project_root):
    ratio = payload.get("ratio", 0.5)
    max_triangles = payload.get("maxTriangles")

    for obj in mesh_objects(payload.get("targetObject")):
        current = triangle_count(obj)
        effective_ratio = ratio
        if max_triangles and current > max_triangles:
            effective_ratio = min(effective_ratio, max_triangles / current)

        modifier = obj.modifiers.new("MCP_Decimate_Quest", "DECIMATE")
        modifier.ratio = effective_ratio
        select_only(obj)
        bpy.ops.object.modifier_apply(modifier=modifier.name)

    return {"metrics": scene_metrics()}


def generate_uvs(payload, project_root):
    method = payload.get("method", "smart_project")
    island_margin = payload.get("islandMargin", 0.02)

    for obj in mesh_objects(payload.get("targetObject")):
        select_only(obj)
        bpy.ops.object.mode_set(mode="EDIT")
        bpy.ops.mesh.select_all(action="SELECT")

        if method == "cube_project":
            bpy.ops.uv.cube_project(cube_size=1.0)
        else:
            bpy.ops.uv.smart_project(island_margin=island_margin)

        bpy.ops.object.mode_set(mode="OBJECT")

    return {"metrics": scene_metrics()}
