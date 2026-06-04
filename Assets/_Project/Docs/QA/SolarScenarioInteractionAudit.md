# Solar Scenario Interaction Audit

| Object | Role | Manipulable | Rigidbody | Colliders | Repairs |
| --- | --- | --- | --- | --- | --- |
| INT_SolarPanel_ToInstall | solar panel | yes | dynamic 8kg | 1 | training object normalized; dynamic XR grab configured; SolarPanelInteractable added;  |
| INT_Cable_Positive | positive cable | yes | dynamic 0,35kg | 1 | training object normalized; dynamic XR grab configured; electrical cable runtime configured;  |
| INT_Cable_Negative | negative cable | yes | dynamic 0,35kg | 1 | training object normalized; dynamic XR grab configured; electrical cable runtime configured;  |
| TOOL_Drill | Drill | yes | dynamic 0,8kg | 1 | training object normalized; dynamic XR grab configured; tool runtime configured;  |
| TOOL_Screwdriver | Screwdriver | yes | dynamic 0,8kg | 1 | training object normalized; dynamic XR grab configured; tool runtime configured;  |
| TOOL_Wrench | Wrench | yes | dynamic 0,8kg | 1 | training object normalized; dynamic XR grab configured; tool runtime configured;  |
| TOOL_Multimeter | Multimeter | yes | dynamic 0,8kg | 1 | training object normalized; dynamic XR grab configured; tool runtime configured;  |
| TOOL_ElectricalPliers | ElectricalPliers | yes | dynamic 0,8kg | 1 | training object normalized; dynamic XR grab configured; tool runtime configured;  |
| ENV_ModularSolarRoof | fixed equipment | no | kinematic | 1 | training object normalized; QuestReadyGrabInteractable removed from fixed object; XRGrabEventBridge removed from fixed object; XRGrabInteractable removed from fixed object; fixed rigidbody configured;  |
| EQ_SolarInverter | fixed equipment | no | kinematic | 5 | training object normalized; QuestReadyGrabInteractable removed from fixed object; XRGrabEventBridge removed from fixed object; XRGrabInteractable removed from fixed object; fixed rigidbody configured;  |
| EQ_DC_DisconnectSwitch | fixed equipment | no | kinematic | 1 | training object normalized; fixed rigidbody configured;  |
| SP_panel_slot_01 | panel snap zone | no | none | 1 | PanelSnapZone added; snap collider set trigger; snap radius normalized;  |
| SOCKET_xr_solarinverter_blender_pv_positive_socket | electrical socket | no | none | 1 | ok |
| SOCKET_xr_solarinverter_blender_pv_negative_socket | electrical socket | no | none | 1 | ok |
| SOCKET_xr_solarinverter_blender_battery_positive_socket | electrical socket | no | none | 1 | ok |
| SOCKET_xr_solarinverter_blender_battery_negative_socket | electrical socket | no | none | 1 | ok |
