import bpy
from mathutils import Vector

from .common import mesh_objects, scene_metrics, select_only


def _bounds_center(obj):
    corners = [obj.matrix_world @ Vector(corner) for corner in obj.bound_box]
    return sum(corners, Vector()) / 8


def _bottom_center(obj):
    center = _bounds_center(obj)
    min_z = min((obj.matrix_world @ Vector(corner)).z for corner in obj.bound_box)
    return Vector((center.x, center.y, min_z))


def fix_pivots(payload, project_root):
    mode = payload.get("mode", "bounds_center")
    for obj in mesh_objects(payload.get("targetObject")):
        if mode == "bounds_center":
            bpy.context.scene.cursor.location = _bounds_center(obj)
        elif mode == "bottom_center":
            bpy.context.scene.cursor.location = _bottom_center(obj)
        elif mode == "world_origin":
            bpy.context.scene.cursor.location = (0, 0, 0)

        select_only(obj)
        bpy.ops.object.origin_set(type="ORIGIN_CURSOR", center="MEDIAN")

    return {"metrics": scene_metrics()}


def center_origin(payload, project_root):
    for obj in mesh_objects(payload.get("targetObject")):
        select_only(obj)
        if payload.get("moveGeometryToOrigin", False):
            obj.location = (0, 0, 0)
        bpy.ops.object.origin_set(type="ORIGIN_GEOMETRY", center="BOUNDS")

    return {"metrics": scene_metrics()}


def apply_transforms(payload, project_root):
    for obj in mesh_objects(payload.get("targetObject")):
        select_only(obj)
        bpy.ops.object.transform_apply(
            location=payload.get("location", False),
            rotation=payload.get("rotation", True),
            scale=payload.get("scale", True),
        )

    return {"metrics": scene_metrics()}
