import json
from pathlib import Path

import bpy

from .common import safe_project_path, scene_metrics


def export_quest_asset(payload, project_root):
    output = safe_project_path(project_root, payload["outputPath"])
    output.parent.mkdir(parents=True, exist_ok=True)
    selected_only = payload.get("selectedOnly", False)
    fmt = payload.get("format", "fbx")

    if payload.get("applyTransforms", True):
        bpy.ops.object.select_all(action="SELECT")
        bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

    if fmt == "glb":
        bpy.ops.export_scene.gltf(filepath=str(output), export_format="GLB", use_selection=selected_only)
    else:
        bpy.ops.export_scene.fbx(
            filepath=str(output),
            use_selection=selected_only,
            apply_unit_scale=True,
            bake_space_transform=False,
            object_types={"MESH", "EMPTY"},
        )

    return {"outputPath": str(output), "metrics": scene_metrics()}


def export_unity_ready(payload, project_root):
    out_dir = safe_project_path(project_root, payload.get("outputDirectory", "Assets/_Project/Art/Models/Generated"))
    out_dir.mkdir(parents=True, exist_ok=True)
    asset_name = payload["assetName"]

    outputs = []
    if payload.get("exportFbx", True):
        fbx = out_dir / f"{asset_name}.fbx"
        bpy.ops.export_scene.fbx(filepath=str(fbx), apply_unit_scale=True, object_types={"MESH", "EMPTY"})
        outputs.append(str(fbx))

    if payload.get("exportGlbPreview", False):
        glb = out_dir / f"{asset_name}_preview.glb"
        bpy.ops.export_scene.gltf(filepath=str(glb), export_format="GLB")
        outputs.append(str(glb))

    metrics = scene_metrics()
    if payload.get("writeManifest", True):
        manifest = out_dir / f"{asset_name}.asset_manifest.json"
        manifest.write_text(json.dumps({"assetName": asset_name, "outputs": outputs, "metrics": metrics}, indent=2), encoding="utf-8")
        outputs.append(str(manifest))

    return {"outputPath": str(out_dir), "metrics": metrics}
