#ifndef GPU_DRIVEN_COMMON
#define GPU_DRIVEN_COMMON

#define PATCH_MESH_SIZE 8
#define PATCH_MESH_GRID_SIZE 0.5
#define PATCH_MESH_GRID_COUNT 16

struct RenderPatch
{
    float2 position;
    uint lod;
    uint lodDelta;
};

struct Bounds
{
    float3 center;
    float3 extents;
};

#endif