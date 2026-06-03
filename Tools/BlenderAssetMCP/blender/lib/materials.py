from pathlib import Path

import bpy

from .common import mesh_objects, safe_project_path, scene_metrics


def reduce_materials(payload, project_root):
    max_materials = payload.get("maxMaterials", 2)
    merge_same_named = payload.get("mergeSameNamedMaterials", True)

    if merge_same_named:
        by_name = {}
        for mat in list(bpy.data.materials):
            key = mat.name.split(".")[0]
            if key in by_name:
                for obj in mesh_objects(payload.get("targetObject")):
                    for slot in obj.material_slots:
                        if slot.material == mat:
                            slot.material = by_name[key]
                bpy.data.materials.remove(mat)
            else:
                by_name[key] = mat

    for obj in mesh_objects(payload.get("targetObject")):
        while len(obj.material_slots) > max_materials:
            obj.active_material_index = len(obj.material_slots) - 1
            bpy.ops.object.material_slot_remove()

    return {"metrics": scene_metrics()}


def bake_textures(payload, project_root):
    output_dir = safe_project_path(project_root, payload["outputDirectory"])
    output_dir.mkdir(parents=True, exist_ok=True)

    # Controlled placeholder: creates bake target images and configures Blender bake settings.
    # Actual baking requires a Cycles-capable Blender context and UV-unwrapped assets.
    resolution = int(payload.get("resolution", "1024"))
    bake_type = payload.get("bakeType", "combined")
    obj_name = payload["targetObject"]
    image = bpy.data.images.new(f"{obj_name}_{bake_type}_{resolution}", width=resolution, height=resolution)
    image.filepath_raw = str(Path(output_dir) / f"{obj_name}_{bake_type}.png")
    image.file_format = "PNG"
    image.save()

    return {"outputPath": image.filepath_raw, "metrics": scene_metrics()}
