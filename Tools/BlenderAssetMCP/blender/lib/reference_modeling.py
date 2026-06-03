import math

import bpy
import mathutils

from .common import safe_project_path, scene_metrics


def model_solar_panel_from_reference(payload, project_root):
    asset_name = payload.get("assetName", "XR_SolarPanel_Blender")
    reference_path = payload.get("referenceImagePath")
    width = float(payload.get("width", 1.05))
    height = float(payload.get("height", 1.65))
    thickness = float(payload.get("thickness", 0.055))
    rows = int(payload.get("cellRows", 10))
    columns = int(payload.get("cellColumns", 6))
    include_rear_frame = payload.get("includeRearFrame", True)
    include_junction_box = payload.get("includeJunctionBox", True)
    include_cables = payload.get("includeCables", True)
    clear_scene = payload.get("clearScene", True)

    if reference_path:
        # Validate path without loading it. The image is provenance for the generated model.
        safe_project_path(project_root, reference_path)

    if clear_scene:
        bpy.ops.object.select_all(action="SELECT")
        bpy.ops.object.delete()

    collection = bpy.data.collections.new(asset_name)
    bpy.context.scene.collection.children.link(collection)

    materials = {
        "frame": _material("M_Quest_Anodized_Aluminum", (0.55, 0.57, 0.56, 1.0), roughness=0.68),
        "cell": _material("M_Quest_Dark_PV_Cell", (0.015, 0.018, 0.022, 1.0), roughness=0.42),
        "grid": _material("M_Quest_Cell_Grid_Lines", (0.82, 0.84, 0.82, 1.0), roughness=0.55),
        "back": _material("M_Quest_Backplate", (0.08, 0.09, 0.09, 1.0), roughness=0.72),
        "plastic": _material("M_Quest_Black_Plastic", (0.01, 0.01, 0.012, 1.0), roughness=0.8),
        "cable": _material("M_Quest_DC_Cable", (0.005, 0.005, 0.006, 1.0), roughness=0.75),
    }

    backplate = _box(asset_name, (width, thickness, height), (0, 0, height * 0.5), materials["back"], collection)
    backplate["reference_image"] = reference_path or ""
    backplate["generated_by"] = "BlenderAssetMCP.model_solar_panel_from_reference"
    backplate["asset_type"] = "solar_panel"

    frame_width = max(width * 0.035, 0.025)
    frame_depth = thickness * 1.35
    front_y = -thickness * 0.55
    _box(f"{asset_name}_Frame_Left", (frame_width, frame_depth, height), (-width * 0.5 + frame_width * 0.5, front_y, height * 0.5), materials["frame"], collection)
    _box(f"{asset_name}_Frame_Right", (frame_width, frame_depth, height), (width * 0.5 - frame_width * 0.5, front_y, height * 0.5), materials["frame"], collection)
    _box(f"{asset_name}_Frame_Top", (width, frame_depth, frame_width), (0, front_y, height - frame_width * 0.5), materials["frame"], collection)
    _box(f"{asset_name}_Frame_Bottom", (width, frame_depth, frame_width), (0, front_y, frame_width * 0.5), materials["frame"], collection)

    cell_area_width = width - frame_width * 2.6
    cell_area_height = height - frame_width * 2.6
    gap = min(cell_area_width / columns, cell_area_height / rows) * 0.035
    cell_width = (cell_area_width - gap * (columns - 1)) / columns
    cell_height = (cell_area_height - gap * (rows - 1)) / rows
    start_x = -cell_area_width * 0.5 + cell_width * 0.5
    start_z = frame_width * 1.3 + cell_height * 0.5

    for row in range(rows):
        for column in range(columns):
            x = start_x + column * (cell_width + gap)
            z = start_z + row * (cell_height + gap)
            cell = _box(
                f"{asset_name}_Cell_{row + 1:02d}_{column + 1:02d}",
                (cell_width, thickness * 0.18, cell_height),
                (x, -thickness * 0.72, z),
                materials["cell"],
                collection,
            )
            cell["unity_static_batch_candidate"] = True

    grid_width = max(gap * 0.35, 0.0025)
    for column in range(columns + 1):
        x = -cell_area_width * 0.5 + column * (cell_width + gap) - gap * 0.5
        _box(f"{asset_name}_Grid_V_{column:02d}", (grid_width, thickness * 0.2, cell_area_height), (x, -thickness * 0.78, height * 0.5), materials["grid"], collection)

    for row in range(rows + 1):
        z = frame_width * 1.3 + row * (cell_height + gap) - gap * 0.5
        _box(f"{asset_name}_Grid_H_{row:02d}", (cell_area_width, thickness * 0.2, grid_width), (0, -thickness * 0.79, z), materials["grid"], collection)

    if include_rear_frame:
        rear_y = thickness * 0.72
        rail_width = max(width * 0.028, 0.02)
        rail_depth = thickness * 0.8
        _box(f"{asset_name}_RearRail_Left", (rail_width, rail_depth, height * 0.92), (-width * 0.38, rear_y, height * 0.5), materials["frame"], collection)
        _box(f"{asset_name}_RearRail_Right", (rail_width, rail_depth, height * 0.92), (width * 0.38, rear_y, height * 0.5), materials["frame"], collection)
        _box(f"{asset_name}_RearRail_Top", (width * 0.82, rail_depth, rail_width), (0, rear_y, height * 0.82), materials["frame"], collection)
        _box(f"{asset_name}_RearRail_Bottom", (width * 0.82, rail_depth, rail_width), (0, rear_y, height * 0.18), materials["frame"], collection)

    if include_junction_box:
        junction = _box(
            f"{asset_name}_JunctionBox",
            (width * 0.18, thickness * 1.6, height * 0.09),
            (width * 0.23, thickness * 1.25, height * 0.52),
            materials["plastic"],
            collection,
        )
        junction["training_part"] = "dc_junction_box"

    if include_cables:
        _cable_curve(f"{asset_name}_PositiveLead", (width * 0.31, thickness * 1.45, height * 0.50), materials["cable"], collection, direction=1)
        _cable_curve(f"{asset_name}_NegativeLead", (width * 0.31, thickness * 1.45, height * 0.54), materials["cable"], collection, direction=-1)

    _add_reference_plane(reference_path, width, height, collection)

    bpy.ops.object.select_all(action="DESELECT")
    for obj in collection.objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = backplate

    return {"outputPath": asset_name, "metrics": scene_metrics()}


def model_solar_support_structure_from_reference(payload, project_root):
    asset_name = payload.get("assetName", "XR_SolarPanelSupport_Blender")
    reference_path = payload.get("referenceImagePath")
    panel_width = float(payload.get("panelWidth", 1.05))
    panel_height = float(payload.get("panelHeight", 1.65))
    rail_depth = float(payload.get("railDepth", 0.055))
    tilt_degrees = float(payload.get("tiltDegrees", 12))
    clear_scene = payload.get("clearScene", True)

    if reference_path:
        safe_project_path(project_root, reference_path)

    if clear_scene:
        bpy.ops.object.select_all(action="SELECT")
        bpy.ops.object.delete()

    collection = bpy.data.collections.new(asset_name)
    bpy.context.scene.collection.children.link(collection)

    materials = {
        "steel": _material("M_Quest_Galvanized_Steel", (0.48, 0.5, 0.49, 1.0), roughness=0.72),
        "dark": _material("M_Quest_Dark_Anodized_Frame", (0.045, 0.047, 0.05, 1.0), roughness=0.68),
        "bolt": _material("M_Quest_Dark_Bolts", (0.025, 0.025, 0.025, 1.0), roughness=0.75),
    }

    width = panel_width * 1.08
    height = panel_height * 1.05
    rail = max(rail_depth, 0.045)
    rear_y = 0.12
    z_center = panel_height * 0.5

    main = _box(asset_name, (rail, rail, height), (-width * 0.5, rear_y, z_center), materials["steel"], collection)
    main["reference_image"] = reference_path or ""
    main["generated_by"] = "BlenderAssetMCP.model_solar_support_structure_from_reference"
    main["asset_type"] = "solar_support_structure"
    main["compatible_panel"] = payload.get("compatiblePanelAssetId", "xr_solarpanel_blender")

    _box(f"{asset_name}_RightVerticalRail", (rail, rail, height), (width * 0.5, rear_y, z_center), materials["steel"], collection)
    _box(f"{asset_name}_TopRail", (width, rail, rail), (0, rear_y, height - rail * 0.5), materials["steel"], collection)
    _box(f"{asset_name}_BottomRail", (width, rail, rail), (0, rear_y, rail * 0.5), materials["steel"], collection)

    _box(f"{asset_name}_UpperPanelRail", (width * 0.86, rail * 0.9, rail * 0.75), (0, rear_y - 0.035, panel_height * 0.72), materials["dark"], collection)
    _box(f"{asset_name}_LowerPanelRail", (width * 0.86, rail * 0.9, rail * 0.75), (0, rear_y - 0.035, panel_height * 0.28), materials["dark"], collection)
    _box(f"{asset_name}_CenterCrossBrace", (rail * 0.8, rail * 0.8, height * 0.84), (0, rear_y + 0.025, z_center), materials["steel"], collection)

    _diagonal_bar(f"{asset_name}_DiagonalBrace_A", (-width * 0.42, rear_y + 0.035, rail), (width * 0.42, rear_y + 0.035, height - rail), rail * 0.5, materials["steel"], collection)
    _diagonal_bar(f"{asset_name}_DiagonalBrace_B", (width * 0.42, rear_y + 0.04, rail), (-width * 0.42, rear_y + 0.04, height - rail), rail * 0.5, materials["steel"], collection)

    tilt = math.radians(tilt_degrees)
    leg_back_offset = math.sin(tilt) * panel_height * 0.42 + 0.24
    _diagonal_bar(f"{asset_name}_LeftRearSupportLeg", (-width * 0.42, rear_y + 0.02, height * 0.72), (-width * 0.62, rear_y + leg_back_offset, 0.04), rail * 0.72, materials["steel"], collection)
    _diagonal_bar(f"{asset_name}_RightRearSupportLeg", (width * 0.42, rear_y + 0.02, height * 0.72), (width * 0.62, rear_y + leg_back_offset, 0.04), rail * 0.72, materials["steel"], collection)
    _box(f"{asset_name}_LeftFootPlate", (rail * 2.6, rail * 2.0, rail * 0.35), (-width * 0.62, rear_y + leg_back_offset, 0.02), materials["steel"], collection)
    _box(f"{asset_name}_RightFootPlate", (rail * 2.6, rail * 2.0, rail * 0.35), (width * 0.62, rear_y + leg_back_offset, 0.02), materials["steel"], collection)

    clamp_positions = [
        (-width * 0.43, rear_y - 0.08, panel_height * 0.72),
        (width * 0.43, rear_y - 0.08, panel_height * 0.72),
        (-width * 0.43, rear_y - 0.08, panel_height * 0.28),
        (width * 0.43, rear_y - 0.08, panel_height * 0.28),
    ]
    for index, position in enumerate(clamp_positions, start=1):
        _box(f"{asset_name}_PanelClamp_{index:02d}", (rail * 1.1, rail * 0.7, rail * 0.45), position, materials["bolt"], collection)
        _bolt(f"{asset_name}_ClampBolt_{index:02d}", (position[0], position[1] - 0.025, position[2]), rail * 0.22, rail * 0.55, materials["bolt"], collection)

    hole_positions = [
        (-width * 0.5, rear_y - 0.032, height * 0.18),
        (-width * 0.5, rear_y - 0.032, height * 0.5),
        (-width * 0.5, rear_y - 0.032, height * 0.82),
        (width * 0.5, rear_y - 0.032, height * 0.18),
        (width * 0.5, rear_y - 0.032, height * 0.5),
        (width * 0.5, rear_y - 0.032, height * 0.82),
    ]
    for index, position in enumerate(hole_positions, start=1):
        _bolt(f"{asset_name}_MountingHoleMarker_{index:02d}", position, rail * 0.18, rail * 0.08, materials["bolt"], collection)

    bpy.ops.object.empty_add(type="ARROWS", location=(0, rear_y - 0.08, panel_height * 0.72))
    bpy.context.object.name = "SNAP_panel_top_rail"
    bpy.context.object["unity_snap_point"] = "panel_top_rail"
    _move_to_collection(bpy.context.object, collection)

    bpy.ops.object.empty_add(type="ARROWS", location=(0, rear_y - 0.08, panel_height * 0.28))
    bpy.context.object.name = "SNAP_panel_bottom_rail"
    bpy.context.object["unity_snap_point"] = "panel_bottom_rail"
    _move_to_collection(bpy.context.object, collection)

    bpy.ops.object.empty_add(type="ARROWS", location=(0, rear_y, z_center))
    bpy.context.object.name = "SNAP_support_center"
    bpy.context.object["unity_snap_point"] = "support_center"
    _move_to_collection(bpy.context.object, collection)

    bpy.ops.object.select_all(action="DESELECT")
    for obj in collection.objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = main

    return {"outputPath": asset_name, "metrics": scene_metrics()}


def model_industrial_cable_from_reference(payload, project_root):
    asset_name = payload.get("assetName", "XR_DC_Cable_Blender")
    polarity = payload.get("polarity", "positive")
    component_kind = payload.get("componentKind", "cable_with_connectors")
    length = float(payload.get("length", 0.85))
    radius = float(payload.get("radius", 0.012))
    connector_radius = float(payload.get("connectorRadius", 0.035))
    connector_length = float(payload.get("connectorLength", 0.11))
    clear_scene = payload.get("clearScene", True)

    if clear_scene:
        bpy.ops.object.select_all(action="SELECT")
        bpy.ops.object.delete()

    collection = bpy.data.collections.new(asset_name)
    bpy.context.scene.collection.children.link(collection)

    color = (0.82, 0.04, 0.035, 1.0) if polarity == "positive" else (0.015, 0.015, 0.018, 1.0)
    accent = (0.95, 0.12, 0.08, 1.0) if polarity == "positive" else (0.05, 0.05, 0.055, 1.0)
    materials = {
        "insulation": _material(f"M_Quest_DC_{polarity.capitalize()}_Cable", color, roughness=0.78),
        "connector": _material(f"M_Quest_{polarity.capitalize()}_Connector_Plastic", accent, roughness=0.72),
        "metal": _material("M_Quest_Tin_Plated_Terminal", (0.72, 0.72, 0.68, 1.0), roughness=0.48),
    }

    if component_kind == "terminal_socket":
        terminal = _terminal_socket(asset_name, polarity, connector_radius, connector_length, materials, collection)
        terminal["asset_type"] = "electrical_terminal_socket"
        terminal["polarity"] = polarity
        return {"outputPath": asset_name, "metrics": scene_metrics()}

    cable = _flexible_cable_mesh(asset_name, length, radius, materials["insulation"], collection)
    cable["asset_type"] = "dc_cable"
    cable["polarity"] = polarity
    cable["generated_by"] = "BlenderAssetMCP.model_industrial_cable_from_reference"

    start_x = -length * 0.5
    end_x = length * 0.5
    _connector_body(f"{asset_name}_StartConnector", (start_x, 0, 0), connector_radius, connector_length, materials, collection, direction=-1)
    _connector_body(f"{asset_name}_EndConnector", (end_x, 0, 0), connector_radius, connector_length, materials, collection, direction=1)
    _terminal_lug(f"{asset_name}_StartTerminal", (start_x - connector_length * 0.68, 0, 0), connector_radius * 0.72, materials, collection, direction=-1)
    _terminal_lug(f"{asset_name}_EndTerminal", (end_x + connector_length * 0.68, 0, 0), connector_radius * 0.72, materials, collection, direction=1)

    for name, position in [
        ("start_connector", (start_x - connector_length * 0.5, 0, 0)),
        ("end_connector", (end_x + connector_length * 0.5, 0, 0)),
        ("cable_mid_grab", (0, 0.05, 0)),
    ]:
        bpy.ops.object.empty_add(type="ARROWS", location=position)
        empty = bpy.context.object
        empty.name = f"SNAP_{name}"
        empty.empty_display_size = 0.075
        empty["unity_snap_point"] = name
        empty["polarity"] = polarity
        _move_to_collection(empty, collection)

    bpy.ops.object.select_all(action="DESELECT")
    for obj in collection.objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = cable

    return {"outputPath": asset_name, "metrics": scene_metrics()}


def model_solar_inverter_from_reference(payload, project_root):
    asset_name = payload.get("assetName", "XR_SolarInverter_Blender")
    reference_path = payload.get("referenceImagePath")
    width = float(payload.get("width", 0.72))
    height = float(payload.get("height", 0.95))
    depth = float(payload.get("depth", 0.18))
    clear_scene = payload.get("clearScene", True)

    if reference_path:
        safe_project_path(project_root, reference_path)

    if clear_scene:
        bpy.ops.object.select_all(action="SELECT")
        bpy.ops.object.delete()

    collection = bpy.data.collections.new(asset_name)
    bpy.context.scene.collection.children.link(collection)

    materials = {
        "body": _material("M_Quest_Inverter_WhitePowderCoat", (0.82, 0.82, 0.78, 1.0), roughness=0.7),
        "lower": _material("M_Quest_Inverter_DarkLowerPanel", (0.035, 0.036, 0.034, 1.0), roughness=0.76),
        "black": _material("M_Quest_Inverter_BlackGlass", (0.003, 0.004, 0.006, 1.0), roughness=0.28),
        "blue": _material("M_Quest_Inverter_BlueTrim", (0.02, 0.55, 0.95, 1.0), roughness=0.35),
        "metal": _material("M_Quest_Inverter_MetalContacts", (0.62, 0.62, 0.58, 1.0), roughness=0.5),
        "connector": _material("M_Quest_Inverter_DarkConnector", (0.018, 0.019, 0.017, 1.0), roughness=0.62),
        "label": _material("M_Quest_Inverter_LabelRed", (0.55, 0.05, 0.04, 1.0), roughness=0.65),
    }

    body = _box(asset_name, (width, depth, height), (0, 0, height * 0.5), materials["body"], collection)
    body["asset_type"] = "solar_inverter"
    body["reference_image"] = reference_path or ""
    body["generated_by"] = "BlenderAssetMCP.model_solar_inverter_from_reference"

    _box(f"{asset_name}_LowerServicePanel", (width, depth * 1.03, height * 0.27), (0, -0.006, height * 0.135), materials["lower"], collection)
    _box(f"{asset_name}_TopMountBar", (width * 0.9, depth * 0.45, height * 0.035), (0, depth * 0.15, height + height * 0.03), materials["black"], collection)
    _bolt(f"{asset_name}_TopSlot_Left", (-width * 0.28, depth * 0.16, height + height * 0.032), height * 0.012, depth * 0.12, materials["metal"], collection)
    _bolt(f"{asset_name}_TopSlot_Right", (width * 0.28, depth * 0.16, height + height * 0.032), height * 0.012, depth * 0.12, materials["metal"], collection)

    display_z = height * 0.62
    display_y = -depth * 0.54
    _cylinder_disc(f"{asset_name}_Display_BlueRing", (0, display_y - 0.006, display_z), width * 0.235, depth * 0.035, materials["blue"], collection)
    _cylinder_disc(f"{asset_name}_Display_BlackFace", (0, display_y - 0.024, display_z), width * 0.195, depth * 0.038, materials["black"], collection)
    _box(f"{asset_name}_DisplayScreen", (width * 0.16, depth * 0.018, height * 0.065), (0, display_y - 0.047, display_z + height * 0.015), materials["metal"], collection)

    for index, x in enumerate([-0.055, 0, 0.055], start=1):
        _bolt(f"{asset_name}_DisplayButton_{index}", (x, display_y - 0.052, display_z - height * 0.082), height * 0.006, depth * 0.018, materials["metal"], collection)

    _box(f"{asset_name}_BrandMark", (width * 0.16, depth * 0.012, height * 0.03), (-width * 0.29, display_y - 0.02, height * 0.84), materials["label"], collection)
    _bolt(f"{asset_name}_ServiceScrew", (0, display_y - 0.045, height * 0.36), height * 0.012, depth * 0.022, materials["metal"], collection)

    socket_specs = [
        ("PV_Positive_Input", "positive", -width * 0.32),
        ("PV_Negative_Input", "negative", -width * 0.22),
        ("Battery_Positive", "positive", -width * 0.08),
        ("Battery_Negative", "negative", width * 0.02),
        ("AC_Output", "unknown", width * 0.20),
    ]
    for name, polarity, x in socket_specs:
        _inverter_socket(asset_name, name, polarity, (x, -depth * 0.58, -height * 0.025), height * 0.025, materials, collection)

    _box(f"{asset_name}_LeftSideVent", (width * 0.035, depth * 0.025, height * 0.38), (-width * 0.52, -depth * 0.02, height * 0.52), materials["black"], collection)
    _box(f"{asset_name}_RightSideVent", (width * 0.035, depth * 0.025, height * 0.38), (width * 0.52, -depth * 0.02, height * 0.52), materials["black"], collection)

    anchor_data = [
        ("inverter_center", (0, -depth * 0.62, height * 0.5), "unknown"),
        ("pv_positive_socket", (-width * 0.32, -depth * 0.68, -height * 0.025), "positive"),
        ("pv_negative_socket", (-width * 0.22, -depth * 0.68, -height * 0.025), "negative"),
        ("battery_positive_socket", (-width * 0.08, -depth * 0.68, -height * 0.025), "positive"),
        ("battery_negative_socket", (width * 0.02, -depth * 0.68, -height * 0.025), "negative"),
        ("ac_output_socket", (width * 0.20, -depth * 0.68, -height * 0.025), "unknown"),
        ("wall_mount_top", (0, depth * 0.17, height + height * 0.03), "unknown"),
    ]
    for name, location, polarity in anchor_data:
        bpy.ops.object.empty_add(type="ARROWS", location=location)
        empty = bpy.context.object
        empty.name = f"SNAP_{name}"
        empty.empty_display_size = 0.065
        empty["unity_snap_point"] = name
        empty["polarity"] = polarity
        _move_to_collection(empty, collection)

    bpy.ops.object.select_all(action="DESELECT")
    for obj in collection.objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = body

    return {"outputPath": asset_name, "metrics": scene_metrics()}


def model_industrial_tool_from_reference(payload, project_root):
    asset_name = payload.get("assetName", "XR_IndustrialTool_Blender")
    reference_path = payload.get("referenceImagePath")
    tool_kind = payload.get("toolKind", "drill")
    scale = float(payload.get("scale", 1.0))
    include_grip_anchors = payload.get("includeGripAnchors", True)
    clear_scene = payload.get("clearScene", True)

    if reference_path:
        safe_project_path(project_root, reference_path)

    if clear_scene:
        bpy.ops.object.select_all(action="SELECT")
        bpy.ops.object.delete()

    collection = bpy.data.collections.new(asset_name)
    bpy.context.scene.collection.children.link(collection)

    materials = {
        "dark": _material("M_Quest_Tool_DarkRubber", (0.025, 0.026, 0.024, 1.0), roughness=0.82),
        "body": _material("M_Quest_Tool_IndustrialHousing", (0.86, 0.68, 0.12, 1.0), roughness=0.68),
        "blue": _material("M_Quest_Tool_MultimeterBlue", (0.05, 0.17, 0.24, 1.0), roughness=0.72),
        "metal": _material("M_Quest_Tool_BrushedMetal", (0.62, 0.62, 0.58, 1.0), roughness=0.46),
        "connector": _material("M_Quest_Tool_PortPlastic", (0.012, 0.012, 0.014, 1.0), roughness=0.72),
        "rubber": _material("M_Quest_Tool_BlackGrip", (0.006, 0.006, 0.007, 1.0), roughness=0.86),
        "red": _material("M_Quest_Tool_RedLead", (0.85, 0.035, 0.025, 1.0), roughness=0.78),
        "screen": _material("M_Quest_Tool_DisplayGlass", (0.02, 0.05, 0.055, 1.0), roughness=0.36),
    }

    builders = {
        "drill": _build_drill_tool,
        "wrench": _build_wrench_tool,
        "screwdriver": _build_screwdriver_tool,
        "multimeter": _build_multimeter_tool,
    }
    root = builders.get(tool_kind, _build_drill_tool)(asset_name, scale, materials, collection)
    root["asset_type"] = "industrial_tool"
    root["tool_kind"] = tool_kind
    root["reference_image"] = reference_path or ""
    root["generated_by"] = "BlenderAssetMCP.model_industrial_tool_from_reference"

    if include_grip_anchors:
        for name, location, rotation in _tool_anchor_data(tool_kind, scale):
            bpy.ops.object.empty_add(type="ARROWS", location=location, rotation=rotation)
            empty = bpy.context.object
            empty.name = f"SNAP_{name}"
            empty.empty_display_size = 0.055 * scale
            empty["unity_snap_point"] = name
            empty["interaction_role"] = "xr_tool_grip"
            empty["tool_kind"] = tool_kind
            _move_to_collection(empty, collection)

    bpy.ops.object.select_all(action="DESELECT")
    for obj in collection.objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = root

    return {"outputPath": asset_name, "metrics": scene_metrics()}


def model_modular_solar_roof_from_reference(payload, project_root):
    asset_name = payload.get("assetName", "XR_ModularSolarRoof_Blender")
    reference_path = payload.get("referenceImagePath")
    columns = int(payload.get("moduleColumns", 3))
    rows = int(payload.get("moduleRows", 2))
    module_width = float(payload.get("moduleWidth", 1.2))
    module_depth = float(payload.get("moduleDepth", 1.0))
    thickness = float(payload.get("roofThickness", 0.08))
    tilt_degrees = float(payload.get("tiltDegrees", 18))
    panel_slots = int(payload.get("panelSlots", 4))
    clear_scene = payload.get("clearScene", True)

    if reference_path:
        safe_project_path(project_root, reference_path)

    if clear_scene:
        bpy.ops.object.select_all(action="SELECT")
        bpy.ops.object.delete()

    collection = bpy.data.collections.new(asset_name)
    bpy.context.scene.collection.children.link(collection)

    materials = {
        "surface": _material("M_Quest_Roof_Modular_DarkComposite", (0.13, 0.135, 0.13, 1.0), roughness=0.82),
        "seam": _material("M_Quest_Roof_Seam_Lines", (0.035, 0.036, 0.034, 1.0), roughness=0.86),
        "rail": _material("M_Quest_Roof_Aluminum_Rails", (0.52, 0.54, 0.52, 1.0), roughness=0.62),
        "edge": _material("M_Quest_Roof_Edge_Trim", (0.08, 0.082, 0.078, 1.0), roughness=0.78),
        "zone": _material("M_Quest_Roof_SnapZone_Ghost", (0.08, 0.28, 0.18, 1.0), roughness=0.9),
    }

    total_width = columns * module_width
    total_depth = rows * module_depth
    tilt = math.radians(tilt_degrees)
    base_z = math.sin(tilt) * total_depth * 0.5

    root = _box(asset_name, (total_width, total_depth, thickness), (0, 0, base_z), materials["surface"], collection)
    root.rotation_euler[0] = tilt
    root["asset_type"] = "modular_solar_roof"
    root["reference_image"] = reference_path or ""
    root["generated_by"] = "BlenderAssetMCP.model_modular_solar_roof_from_reference"
    root["tilt_degrees"] = tilt_degrees

    for row in range(rows):
        for column in range(columns):
            x = -total_width * 0.5 + module_width * (column + 0.5)
            y = -total_depth * 0.5 + module_depth * (row + 0.5)
            tile = _box(f"{asset_name}_Module_{row + 1:02d}_{column + 1:02d}", (module_width * 0.985, module_depth * 0.985, thickness * 0.22), (x, y, base_z + thickness * 0.08), materials["surface"], collection)
            tile.rotation_euler[0] = tilt
            tile["training_part"] = "roof_module"

    for column in range(columns + 1):
        x = -total_width * 0.5 + column * module_width
        seam = _box(f"{asset_name}_VerticalSeam_{column:02d}", (0.012, total_depth, thickness * 0.35), (x, 0, base_z + thickness * 0.15), materials["seam"], collection)
        seam.rotation_euler[0] = tilt

    for row in range(rows + 1):
        y = -total_depth * 0.5 + row * module_depth
        seam = _box(f"{asset_name}_HorizontalSeam_{row:02d}", (total_width, 0.012, thickness * 0.35), (0, y, base_z + thickness * 0.16), materials["seam"], collection)
        seam.rotation_euler[0] = tilt

    rail_count = max(2, min(rows + 1, 4))
    for index in range(rail_count):
        t = index / max(rail_count - 1, 1)
        y = -total_depth * 0.38 + total_depth * 0.76 * t
        rail = _box(f"{asset_name}_MountRail_{index + 1:02d}", (total_width * 0.88, 0.045, 0.045), (0, y, base_z + thickness * 0.62), materials["rail"], collection)
        rail.rotation_euler[0] = tilt
        rail["training_part"] = "panel_mount_rail"

    _roof_edge_trim(asset_name, total_width, total_depth, thickness, base_z, tilt, materials, collection)
    _roof_panel_slots(asset_name, panel_slots, total_width, total_depth, thickness, base_z, tilt, materials, collection)

    collider = _box(f"COL_{asset_name}", (total_width, total_depth, thickness * 1.4), (0, 0, base_z), materials["surface"], collection)
    collider.rotation_euler[0] = tilt
    collider.display_type = "WIRE"
    collider.hide_render = True
    collider["unity_collider"] = "box"

    bpy.ops.object.select_all(action="DESELECT")
    for obj in collection.objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = root

    return {"outputPath": asset_name, "metrics": scene_metrics()}


def _material(name, color, roughness=0.65):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = color
        bsdf.inputs["Roughness"].default_value = roughness
        if "Metallic" in bsdf.inputs:
            bsdf.inputs["Metallic"].default_value = 0.0
    return mat


def _box(name, dimensions, location, material, collection):
    bpy.ops.mesh.primitive_cube_add(size=1, location=location)
    obj = bpy.context.object
    obj.name = name
    obj.data.name = f"{name}_Mesh"
    obj.dimensions = dimensions
    if material:
        obj.data.materials.append(material)
    _move_to_collection(obj, collection)
    return obj


def _bolt(name, location, radius, depth, material, collection):
    bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=radius, depth=depth, location=location, rotation=(math.radians(90), 0, 0))
    obj = bpy.context.object
    obj.name = name
    obj.data.name = f"{name}_Mesh"
    if material:
        obj.data.materials.append(material)
    _move_to_collection(obj, collection)
    return obj


def _build_drill_tool(asset_name, scale, materials, collection):
    s = scale
    root = _box(asset_name, (0.30 * s, 0.13 * s, 0.16 * s), (0, 0, 0.18 * s), materials["body"], collection)
    _box(f"{asset_name}_RearMotorHousing", (0.12 * s, 0.145 * s, 0.17 * s), (-0.10 * s, 0, 0.18 * s), materials["dark"], collection)
    _box(f"{asset_name}_Handle", (0.075 * s, 0.095 * s, 0.24 * s), (-0.055 * s, 0, 0.005 * s), materials["rubber"], collection)
    _box(f"{asset_name}_BatteryPack", (0.16 * s, 0.12 * s, 0.07 * s), (-0.06 * s, 0, -0.13 * s), materials["dark"], collection)
    _box(f"{asset_name}_Trigger", (0.025 * s, 0.105 * s, 0.055 * s), (0.015 * s, -0.006 * s, 0.065 * s), materials["dark"], collection)
    _cylinder_axis(f"{asset_name}_Chuck", (0.195 * s, 0, 0.18 * s), 0.045 * s, 0.095 * s, "X", materials["metal"], collection, vertices=16)
    _cylinder_axis(f"{asset_name}_Bit", (0.285 * s, 0, 0.18 * s), 0.009 * s, 0.16 * s, "X", materials["metal"], collection, vertices=10)
    for index, z in enumerate([0.14, 0.18, 0.22], start=1):
        _box(f"{asset_name}_GripRib_{index}", (0.079 * s, 0.102 * s, 0.012 * s), (-0.055 * s, -0.002 * s, z * s - 0.17 * s), materials["dark"], collection)
    return root


def _build_wrench_tool(asset_name, scale, materials, collection):
    s = scale
    root = _box(asset_name, (0.09 * s, 0.035 * s, 0.52 * s), (0, 0, 0), materials["metal"], collection)
    _box(f"{asset_name}_GripInset", (0.066 * s, 0.041 * s, 0.28 * s), (0, -0.004 * s, -0.075 * s), materials["dark"], collection)
    _cylinder_axis(f"{asset_name}_BoxEnd", (0, 0, -0.295 * s), 0.065 * s, 0.036 * s, "Y", materials["metal"], collection, vertices=18)
    _cylinder_axis(f"{asset_name}_OpenEndNeck", (0, 0, 0.285 * s), 0.055 * s, 0.035 * s, "Y", materials["metal"], collection, vertices=16)
    left_jaw = _box(f"{asset_name}_OpenJaw_Left", (0.045 * s, 0.04 * s, 0.13 * s), (-0.045 * s, 0, 0.36 * s), materials["metal"], collection)
    left_jaw.rotation_euler[1] = math.radians(-23)
    right_jaw = _box(f"{asset_name}_OpenJaw_Right", (0.045 * s, 0.04 * s, 0.13 * s), (0.045 * s, 0, 0.36 * s), materials["metal"], collection)
    right_jaw.rotation_euler[1] = math.radians(23)
    _bolt(f"{asset_name}_BoxEndHoleMarker", (0, -0.024 * s, -0.295 * s), 0.036 * s, 0.012 * s, materials["dark"], collection)
    return root


def _build_screwdriver_tool(asset_name, scale, materials, collection):
    s = scale
    root = _cylinder_axis(asset_name, (-0.19 * s, 0, 0), 0.055 * s, 0.28 * s, "X", materials["rubber"], collection, vertices=18)
    for index, x in enumerate([-0.27, -0.22, -0.17, -0.12], start=1):
        _cylinder_axis(f"{asset_name}_GripBand_{index}", (x * s, 0, 0), 0.058 * s, 0.012 * s, "X", materials["dark"], collection, vertices=16)
    _cylinder_axis(f"{asset_name}_Shaft", (0.02 * s, 0, 0), 0.015 * s, 0.32 * s, "X", materials["metal"], collection, vertices=12)
    tip = _box(f"{asset_name}_FlatTip", (0.055 * s, 0.01 * s, 0.025 * s), (0.205 * s, 0, 0), materials["metal"], collection)
    tip.rotation_euler[0] = math.radians(0)
    _box(f"{asset_name}_EndCap", (0.018 * s, 0.09 * s, 0.09 * s), (-0.335 * s, 0, 0), materials["body"], collection)
    return root


def _build_multimeter_tool(asset_name, scale, materials, collection):
    s = scale
    root = _box(asset_name, (0.24 * s, 0.065 * s, 0.36 * s), (0, 0, 0), materials["blue"], collection)
    _box(f"{asset_name}_RubberBoot", (0.265 * s, 0.075 * s, 0.39 * s), (0, 0.008 * s, 0), materials["rubber"], collection)
    _box(f"{asset_name}_Display", (0.15 * s, 0.016 * s, 0.065 * s), (0, -0.043 * s, 0.095 * s), materials["screen"], collection)
    _cylinder_axis(f"{asset_name}_SelectorDial", (0, -0.046 * s, -0.045 * s), 0.058 * s, 0.018 * s, "Y", materials["dark"], collection, vertices=24)
    _box(f"{asset_name}_DialPointer", (0.018 * s, 0.02 * s, 0.07 * s), (0, -0.058 * s, -0.02 * s), materials["metal"], collection)
    _inverter_socket(asset_name, "PositiveProbePort", "positive", (0.058 * s, -0.046 * s, -0.155 * s), 0.014 * s, materials, collection)
    _inverter_socket(asset_name, "NegativeProbePort", "negative", (-0.058 * s, -0.046 * s, -0.155 * s), 0.014 * s, materials, collection)
    _cable_curve(f"{asset_name}_RedProbeLead", (0.058 * s, -0.045 * s, -0.175 * s), materials["red"], collection, direction=1)
    _cable_curve(f"{asset_name}_BlackProbeLead", (-0.058 * s, -0.045 * s, -0.175 * s), materials["dark"], collection, direction=-1)
    _box(f"{asset_name}_RedProbe", (0.012 * s, 0.018 * s, 0.12 * s), (0.215 * s, 0.03 * s, -0.235 * s), materials["red"], collection)
    _box(f"{asset_name}_BlackProbe", (0.012 * s, 0.018 * s, 0.12 * s), (-0.215 * s, 0.03 * s, -0.235 * s), materials["dark"], collection)
    return root


def _tool_anchor_data(tool_kind, scale):
    s = scale
    if tool_kind == "drill":
        return [
            ("primary_grip", (-0.055 * s, -0.075 * s, 0.01 * s), (0, 0, 0)),
            ("trigger_point", (0.015 * s, -0.075 * s, 0.065 * s), (0, 0, 0)),
            ("tool_tip", (0.37 * s, 0, 0.18 * s), (0, math.radians(90), 0)),
        ]
    if tool_kind == "wrench":
        return [
            ("primary_grip", (0, -0.035 * s, -0.08 * s), (0, 0, 0)),
            ("open_jaw_snap", (0, -0.04 * s, 0.39 * s), (0, 0, 0)),
            ("box_end_snap", (0, -0.04 * s, -0.295 * s), (0, 0, 0)),
        ]
    if tool_kind == "screwdriver":
        return [
            ("primary_grip", (-0.20 * s, -0.065 * s, 0), (0, 0, 0)),
            ("tool_tip", (0.24 * s, 0, 0), (0, math.radians(90), 0)),
        ]
    return [
        ("primary_grip", (0, -0.06 * s, -0.02 * s), (0, 0, 0)),
        ("positive_probe_port", (0.058 * s, -0.075 * s, -0.155 * s), (0, 0, 0)),
        ("negative_probe_port", (-0.058 * s, -0.075 * s, -0.155 * s), (0, 0, 0)),
    ]


def _cylinder_axis(name, location, radius, depth, axis, material, collection, vertices=16):
    rotation = (0, 0, 0)
    if axis == "X":
        rotation = (0, math.radians(90), 0)
    elif axis == "Y":
        rotation = (math.radians(90), 0, 0)
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius, depth=depth, location=location, rotation=rotation)
    obj = bpy.context.object
    obj.name = name
    obj.data.name = f"{name}_Mesh"
    if material:
        obj.data.materials.append(material)
    _move_to_collection(obj, collection)
    return obj


def _roof_edge_trim(asset_name, total_width, total_depth, thickness, base_z, tilt, materials, collection):
    trim_depth = 0.07
    trim_height = thickness * 0.7
    pieces = [
        (f"{asset_name}_LeftEdgeTrim", (trim_depth, total_depth, trim_height), (-total_width * 0.5, 0, base_z + thickness * 0.38)),
        (f"{asset_name}_RightEdgeTrim", (trim_depth, total_depth, trim_height), (total_width * 0.5, 0, base_z + thickness * 0.38)),
        (f"{asset_name}_FrontEdgeTrim", (total_width, trim_depth, trim_height), (0, -total_depth * 0.5, base_z + thickness * 0.38)),
        (f"{asset_name}_RearEdgeTrim", (total_width, trim_depth, trim_height), (0, total_depth * 0.5, base_z + thickness * 0.38)),
    ]
    for name, size, location in pieces:
        trim = _box(name, size, location, materials["edge"], collection)
        trim.rotation_euler[0] = tilt


def _roof_panel_slots(asset_name, panel_slots, total_width, total_depth, thickness, base_z, tilt, materials, collection):
    slot_columns = min(panel_slots, max(1, int(total_width // 0.8)))
    slot_rows = max(1, math.ceil(panel_slots / slot_columns))
    slot_width = min(1.05, total_width / max(slot_columns, 1) * 0.74)
    slot_depth = min(1.65, total_depth / max(slot_rows, 1) * 0.74)
    start_x = -total_width * 0.5 + total_width / (slot_columns + 1)
    start_y = -total_depth * 0.5 + total_depth / (slot_rows + 1)
    index = 0

    for row in range(slot_rows):
        for column in range(slot_columns):
            if index >= panel_slots:
                return
            x = start_x + column * total_width / (slot_columns + 1)
            y = start_y + row * total_depth / (slot_rows + 1)
            z = base_z + thickness * 0.82
            zone = _box(f"{asset_name}_PanelSnapZone_{index + 1:02d}", (slot_width, slot_depth, 0.012), (x, y, z), materials["zone"], collection)
            zone.rotation_euler[0] = tilt
            zone.display_type = "WIRE"
            zone["training_part"] = "panel_snap_zone"
            zone["accepted_object_id"] = "xr_solarpanel_blender"

            bpy.ops.object.empty_add(type="ARROWS", location=(x, y, z + 0.045), rotation=(tilt, 0, 0))
            empty = bpy.context.object
            empty.name = f"SNAP_panel_slot_{index + 1:02d}"
            empty.empty_display_size = 0.12
            empty["unity_snap_point"] = f"panel_slot_{index + 1:02d}"
            empty["accepted_object_id"] = "xr_solarpanel_blender"
            empty["interaction_role"] = "roof_panel_snap_zone"
            _move_to_collection(empty, collection)
            index += 1


def _diagonal_bar(name, start, end, thickness, material, collection):
    sx, sy, sz = start
    ex, ey, ez = end
    midpoint = ((sx + ex) * 0.5, (sy + ey) * 0.5, (sz + ez) * 0.5)
    dx, dy, dz = ex - sx, ey - sy, ez - sz
    length = math.sqrt(dx * dx + dy * dy + dz * dz)

    bpy.ops.mesh.primitive_cube_add(size=1, location=midpoint)
    obj = bpy.context.object
    obj.name = name
    obj.data.name = f"{name}_Mesh"
    obj.dimensions = (thickness, thickness, length)
    direction = mathutils.Vector((dx, dy, dz)).normalized()
    obj.rotation_euler = direction.to_track_quat("Z", "Y").to_euler()
    if material:
        obj.data.materials.append(material)
    _move_to_collection(obj, collection)
    return obj


def _cable_curve(name, start, material, collection, direction=1):
    curve = bpy.data.curves.new(name, "CURVE")
    curve.dimensions = "3D"
    curve.resolution_u = 12
    curve.bevel_depth = 0.008
    curve.bevel_resolution = 4
    spline = curve.splines.new("BEZIER")
    spline.bezier_points.add(3)

    points = [
        start,
        (start[0] + 0.08 * direction, start[1] + 0.05, start[2] - 0.03),
        (start[0] + 0.15 * direction, start[1] + 0.08, start[2] + 0.02),
        (start[0] + 0.24 * direction, start[1] + 0.07, start[2] - 0.05),
    ]
    for point, coords in zip(spline.bezier_points, points):
        point.co = coords
        point.handle_left_type = "AUTO"
        point.handle_right_type = "AUTO"

    obj = bpy.data.objects.new(name, curve)
    obj.data.materials.append(material)
    collection.objects.link(obj)
    obj["training_part"] = "dc_cable"

    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.convert(target="MESH")
    converted = bpy.context.object
    converted.name = name
    converted.rotation_euler[2] = math.radians(0)
    return converted


def _flexible_cable_mesh(name, length, radius, material, collection):
    curve = bpy.data.curves.new(name, "CURVE")
    curve.dimensions = "3D"
    curve.resolution_u = 16
    curve.bevel_depth = radius
    curve.bevel_resolution = 5
    spline = curve.splines.new("BEZIER")
    spline.bezier_points.add(4)

    points = [
        (-length * 0.5, 0, 0),
        (-length * 0.25, 0.08, 0.025),
        (0, -0.04, -0.018),
        (length * 0.25, 0.06, 0.02),
        (length * 0.5, 0, 0),
    ]

    for point, coords in zip(spline.bezier_points, points):
        point.co = coords
        point.handle_left_type = "AUTO"
        point.handle_right_type = "AUTO"

    obj = bpy.data.objects.new(name, curve)
    obj.data.materials.append(material)
    collection.objects.link(obj)
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.convert(target="MESH")
    converted = bpy.context.object
    converted.name = name
    converted.data.name = f"{name}_Mesh"
    return converted


def _connector_body(name, location, radius, length, materials, collection, direction=1):
    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=radius, depth=length, location=location, rotation=(0, math.radians(90), 0))
    body = bpy.context.object
    body.name = name
    body.data.name = f"{name}_Mesh"
    body.scale.x = 1
    body["training_part"] = "electrical_connector"
    body.data.materials.append(materials["connector"])
    _move_to_collection(body, collection)

    bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=radius * 0.45, depth=length * 0.45, location=(location[0] + direction * length * 0.55, location[1], location[2]), rotation=(0, math.radians(90), 0))
    contact = bpy.context.object
    contact.name = f"{name}_MetalContact"
    contact.data.name = f"{name}_MetalContact_Mesh"
    contact["training_part"] = "electrical_contact"
    contact.data.materials.append(materials["metal"])
    _move_to_collection(contact, collection)
    return body


def _terminal_lug(name, location, radius, materials, collection, direction=1):
    bpy.ops.mesh.primitive_cube_add(size=1, location=location)
    lug = bpy.context.object
    lug.name = name
    lug.data.name = f"{name}_Mesh"
    lug.dimensions = (radius * 1.8, radius * 0.35, radius * 1.2)
    lug["training_part"] = "terminal_lug"
    lug.data.materials.append(materials["metal"])
    _move_to_collection(lug, collection)

    bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=radius * 0.33, depth=radius * 0.4, location=(location[0] + direction * radius * 0.7, location[1], location[2]), rotation=(math.radians(90), 0, 0))
    hole = bpy.context.object
    hole.name = f"{name}_HoleMarker"
    hole.data.name = f"{name}_HoleMarker_Mesh"
    hole["training_part"] = "terminal_hole_marker"
    hole.data.materials.append(materials["connector"])
    _move_to_collection(hole, collection)
    return lug


def _terminal_socket(asset_name, polarity, radius, length, materials, collection):
    base = _box(asset_name, (length * 1.35, radius * 1.9, radius * 1.9), (0, 0, 0), materials["connector"], collection)
    _connector_body(f"{asset_name}_SocketContact", (length * 0.28, 0, 0), radius * 0.55, length * 0.75, materials, collection, direction=1)
    base["training_part"] = "terminal_socket"
    base["socket_polarity"] = polarity
    bpy.ops.object.empty_add(type="ARROWS", location=(length * 0.72, 0, 0))
    empty = bpy.context.object
    empty.name = f"SNAP_{polarity}_terminal_socket"
    empty["unity_snap_point"] = f"{polarity}_terminal_socket"
    empty["polarity"] = polarity
    _move_to_collection(empty, collection)
    return base


def _cylinder_disc(name, location, radius, depth, material, collection):
    bpy.ops.mesh.primitive_cylinder_add(vertices=40, radius=radius, depth=depth, location=location, rotation=(math.radians(90), 0, 0))
    obj = bpy.context.object
    obj.name = name
    obj.data.name = f"{name}_Mesh"
    if material:
        obj.data.materials.append(material)
    _move_to_collection(obj, collection)
    return obj


def _inverter_socket(asset_name, name, polarity, location, radius, materials, collection):
    socket = _connector_body(f"{asset_name}_{name}", location, radius, radius * 2.7, materials, collection, direction=-1)
    socket["training_part"] = "inverter_socket"
    socket["expected_polarity"] = polarity
    socket["socket_id"] = name
    return socket


def _add_reference_plane(reference_path, width, height, collection):
    if not reference_path:
        return None

    bpy.ops.mesh.primitive_plane_add(size=1, location=(width * 0.75, 0.12, height * 0.5))
    plane = bpy.context.object
    plane.name = "REF_SolarPanel_Image_Guide"
    plane.dimensions = (width * 0.45, height * 0.45, 1)
    plane.rotation_euler[0] = math.radians(90)
    plane.display_type = "WIRE"
    plane.hide_render = True
    plane["reference_image"] = reference_path
    _move_to_collection(plane, collection)
    return plane


def _move_to_collection(obj, collection):
    for source in list(obj.users_collection):
        source.objects.unlink(obj)
    collection.objects.link(obj)
