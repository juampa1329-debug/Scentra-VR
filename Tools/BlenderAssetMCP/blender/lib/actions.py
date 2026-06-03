from pathlib import Path

from . import colliders, export, importers, lods, materials, optimize, pivots, reference_modeling, snap_points, validation


ALLOWED_ACTIONS = {
    "import_fbx": importers.import_fbx,
    "import_glb": importers.import_glb,
    "optimize_mesh": optimize.optimize_mesh,
    "decimate_mesh": optimize.decimate_mesh,
    "generate_uvs": optimize.generate_uvs,
    "generate_collider": colliders.generate_collider,
    "create_lods": lods.create_lods,
    "fix_pivots": pivots.fix_pivots,
    "center_origin": pivots.center_origin,
    "apply_transforms": pivots.apply_transforms,
    "generate_snap_points": snap_points.generate_snap_points,
    "validate_asset": validation.validate_asset,
    "export_quest_asset": export.export_quest_asset,
    "export_unity_ready": export.export_unity_ready,
    "bake_textures": materials.bake_textures,
    "reduce_materials": materials.reduce_materials,
    "model_solar_panel_from_reference": reference_modeling.model_solar_panel_from_reference,
    "model_solar_support_structure_from_reference": reference_modeling.model_solar_support_structure_from_reference,
    "model_industrial_cable_from_reference": reference_modeling.model_industrial_cable_from_reference,
    "model_solar_inverter_from_reference": reference_modeling.model_solar_inverter_from_reference,
    "model_industrial_tool_from_reference": reference_modeling.model_industrial_tool_from_reference,
    "model_modular_solar_roof_from_reference": reference_modeling.model_modular_solar_roof_from_reference,
}


def execute_action(action: str, payload: dict, project_root: Path) -> dict:
    if action not in ALLOWED_ACTIONS:
        raise ValueError(f"Action '{action}' is not whitelisted.")

    return ALLOWED_ACTIONS[action](payload, project_root)
