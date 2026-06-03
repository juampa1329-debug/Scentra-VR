# AI Asset Generation MCP Architecture

```mermaid
flowchart TD
  A["Codex / MCP Client"] --> B["AI Asset Generation MCP"]
  B --> C["Validation Layer (Zod Schemas)"]
  C --> D["Provider Adapter"]
  D --> E["Meshy AI API"]
  D --> F["Tripo AI API"]
  D --> G["Rodin API (Optional)"]
  B --> H["Manifest Store"]
  B --> I["Quest Mesh Validation"]
  B --> J["Blender Recipe Writer"]
  J --> K["Blender Asset MCP"]
  K --> L["Blender Python API"]
  L --> M["Optimized Unity XR Asset"]
```

## Modules

- `schemas`: strict JSON schemas for every tool.
- `providers`: REST adapters for Meshy, Tripo, and Rodin.
- `validation`: Quest mesh budget checks.
- `orchestration`: asset classification and Blender recipe generation.
- `storage`: project-safe path reads and writes.
- `tools`: MCP tool registration.
- `logging`: stderr JSON logs.

## Safety Model

- No free shell execution.
- No arbitrary scripts.
- Project-relative paths only.
- Provider list is whitelisted.
- Blender operations are emitted as whitelisted `BlenderAssetMCP` recipes.
- API credentials are read from environment variables, never from tool arguments.

## Provider Boundary

The MCP starts generation jobs and downloads provider assets. It does not assume a provider output is Quest-ready. Every generated asset must pass through validation and Blender optimization before Unity use.

