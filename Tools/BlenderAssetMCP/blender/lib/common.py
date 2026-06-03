from pathlib import Path
import re

import bpy

SAFE_RELATIVE_PATH = re.compile(r"^[A-Za-z0-9_./() -]+$")


def safe_project_path(project_root: Path, relative_path: str) -> Path:
    if not relative_path or ".." in relative_path or not SAFE_RELATIVE_PATH.match(relative_path):
        raise ValueError(f"Unsafe path: {relative_path}")

    resolved = (project_root / relative_path).resolve()
    root = project_root.resolve()
    if root not in resolved.parents and resolved != root:
        raise ValueError(f"Path escapes project root: {relative_path}")

    return resolved


def mesh_objects(target_name=None):
    objects = [obj for obj in bpy.context.scene.objects if obj.type == "MESH"]
    if target_name:
        objects = [obj for obj in objects if obj.name == target_name]
        if not objects:
            raise ValueError(f"Mesh object not found: {target_name}")
    return objects


def active_object_or_named(target_name=None):
    if target_name:
        obj = bpy.data.objects.get(target_name)
        if obj is None:
            raise ValueError(f"Object not found: {target_name}")
        return obj

    obj = bpy.context.object
    if obj is None:
        meshes = mesh_objects()
        if not meshes:
            raise ValueError("No active object or mesh objects found.")
        return meshes[0]
    return obj


def select_only(obj):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj


def triangle_count(obj):
    if obj.type != "MESH":
        return 0
    return sum(len(poly.vertices) - 2 for poly in obj.data.polygons)


def scene_metrics():
    meshes = mesh_objects()
    return {
        "meshCount": len(meshes),
        "triangleCount": sum(triangle_count(obj) for obj in meshes),
        "materialSlots": sum(len(obj.material_slots) for obj in meshes),
    }
