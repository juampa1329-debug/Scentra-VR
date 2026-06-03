from .common import mesh_objects, scene_metrics, triangle_count


def validate_asset(payload, project_root):
    max_triangles = payload.get("maxTriangles", 10000)
    max_materials = payload.get("maxMaterials", 4)
    require_applied_scale = payload.get("requireAppliedScale", True)
    require_collider = payload.get("requireCollider", False)

    issues = []
    for obj in mesh_objects(payload.get("targetObject")):
        tris = triangle_count(obj)
        if tris > max_triangles:
            issues.append(f"{obj.name} has {tris} triangles, max is {max_triangles}.")

        if len(obj.material_slots) > max_materials:
            issues.append(f"{obj.name} has {len(obj.material_slots)} materials, max is {max_materials}.")

        if require_applied_scale and tuple(round(v, 4) for v in obj.scale) != (1, 1, 1):
            issues.append(f"{obj.name} scale is not applied.")

    if require_collider:
        has_collider = any(obj.name.startswith("COL_") or obj.get("unity_collider") for obj in mesh_objects())
        if not has_collider:
            issues.append("No collider object found.")

    metrics = scene_metrics()
    metrics["issues"] = issues
    metrics["valid"] = len(issues) == 0
    return {"metrics": metrics}
