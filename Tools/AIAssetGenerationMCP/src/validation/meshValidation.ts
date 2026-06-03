export type MeshMetrics = {
  triangles?: number;
  vertices?: number;
  materials?: number;
  textures?: number;
  hasUv0?: boolean;
  hasReadableGeometry?: boolean;
};

export type QuestBudget = {
  maxTriangles: number;
  maxMaterials: number;
  textureResolution: string;
  requireCollider: boolean;
  requireLods: boolean;
};

export function validateMesh(metrics: MeshMetrics, budget: QuestBudget): { valid: boolean; issues: string[]; recommendations: string[] } {
  const issues: string[] = [];
  const recommendations: string[] = [];

  if (metrics.triangles !== undefined && metrics.triangles > budget.maxTriangles) {
    issues.push(`triangles_exceed_budget:${metrics.triangles}/${budget.maxTriangles}`);
    recommendations.push("Run Blender decimate_mesh and create_lods before importing into Unity.");
  }

  if (metrics.materials !== undefined && metrics.materials > budget.maxMaterials) {
    issues.push(`materials_exceed_budget:${metrics.materials}/${budget.maxMaterials}`);
    recommendations.push("Run reduce_materials and bake_textures to lower draw calls.");
  }

  if (metrics.hasUv0 === false) {
    issues.push("missing_uv0");
    recommendations.push("Generate UVs or bake textures in Blender before Unity import.");
  }

  if (metrics.hasReadableGeometry === false) {
    issues.push("unreadable_geometry");
    recommendations.push("Re-export with mesh data available for validation and collider generation.");
  }

  if (budget.requireCollider) {
    recommendations.push("Generate an explicit collider mesh or Unity primitive collider for XR interactions.");
  }

  if (budget.requireLods) {
    recommendations.push("Create LOD0/LOD1/LOD2 variants for Quest performance.");
  }

  return {
    valid: issues.length === 0,
    issues,
    recommendations: [...new Set(recommendations)]
  };
}
