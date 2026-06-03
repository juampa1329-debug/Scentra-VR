import bpy

from .common import active_object_or_named, scene_metrics


def generate_snap_points(payload, project_root):
    target = active_object_or_named(payload["targetObject"])

    for point in payload["points"]:
        empty = bpy.data.objects.new(f"SNAP_{point['name']}", None)
        pos = point["position"]
        rot = point.get("rotationEuler", {"x": 0, "y": 0, "z": 0})
        empty.empty_display_type = "ARROWS"
        empty.empty_display_size = 0.1
        empty.location = (pos["x"], pos["y"], pos["z"])
        empty.rotation_euler = (rot["x"], rot["y"], rot["z"])
        empty.parent = target
        empty["unity_snap_point"] = point["name"]
        bpy.context.collection.objects.link(empty)

    return {"metrics": scene_metrics()}
