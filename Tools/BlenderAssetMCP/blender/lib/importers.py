import bpy

from .common import safe_project_path, scene_metrics


def import_fbx(payload, project_root):
    source = safe_project_path(project_root, payload["sourcePath"])
    if not source.exists():
        raise FileNotFoundError(source)

    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=str(source), global_scale=payload.get("scale", 1))
    imported = [obj for obj in bpy.data.objects if obj not in before]

    collection_name = payload.get("collectionName", "Imported_FBX")
    collection = bpy.data.collections.new(collection_name)
    bpy.context.scene.collection.children.link(collection)
    for obj in imported:
        for existing in obj.users_collection:
            existing.objects.unlink(obj)
        collection.objects.link(obj)

    if payload.get("applyTransforms", True):
        for obj in imported:
            obj.select_set(True)
        bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

    return {"metrics": scene_metrics()}


def import_glb(payload, project_root):
    source = safe_project_path(project_root, payload["sourcePath"])
    if not source.exists():
        raise FileNotFoundError(source)

    bpy.ops.import_scene.gltf(filepath=str(source))

    if payload.get("mergeVertices", True):
        for obj in bpy.context.selected_objects:
            if obj.type == "MESH":
                bpy.context.view_layer.objects.active = obj
                bpy.ops.object.mode_set(mode="EDIT")
                bpy.ops.mesh.remove_doubles(threshold=0.001)
                bpy.ops.object.mode_set(mode="OBJECT")

    return {"metrics": scene_metrics()}
