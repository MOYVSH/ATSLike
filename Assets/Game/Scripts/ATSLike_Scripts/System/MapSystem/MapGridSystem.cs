using QFramework;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;

public class MapGridSystem : AbstractSystem
{
    internal NativeGridSurface gridSurface;
    private MapController mapController;
    
    private bool _isInitialized;
    public bool IsInitialized => _isInitialized;
    
    protected override void OnInit()
    {
        
    }

    public void AfterSceneInit()
    {
        _isInitialized = false;
        
        mapController = MapController.Instance;
        if (mapController == null)
        {
            throw new System.Exception("MapController is not initialized. Please ensure it is set before calling AfterSceneInit.");
        }
        
        gridSurface = new NativeGridSurface(mapController, Allocator.Persistent);

        FindAndInitializeGrids();
        
        _isInitialized = true;
    }
    
    /// <summary>
    /// Find all MapGridArea2D and calculate grids.
    /// </summary>
    public void FindAndInitializeGrids()
    {
        var gridAreas = Object.FindObjectsByType<MapGridArea2D>(FindObjectsSortMode.None);
        InitializeGrids(gridAreas);
    }
    
    private void InitializeGrids(MapGridArea2D[] gridAreas)
    {
        Profiler.BeginSample("MapGridSystem.InitializeGrids");

        using var nativeGridAreas = new NativeGridAreaArray(gridAreas, Allocator.TempJob);
        using var nativeBoundsArray = new NativeArray<GridArea2DBounds>(1, Allocator.TempJob);

        var job = new GridInitializationJob
        {
            grids = gridSurface.buffer,

            gridVolume = gridSurface.bounds,
            gridAreas = nativeGridAreas.buffer,
            gridSize = gridSurface.gridSize,

            xCount = gridSurface.dimensions.x,
            yCount = gridSurface.dimensions.y,
            startingPoint = new float2(math.floor(gridSurface.bounds.Min.x / gridSurface.gridSize) * gridSurface.gridSize,
                math.floor(gridSurface.bounds.Min.y / gridSurface.gridSize) * gridSurface.gridSize),
            defaultCost = gridSurface.defaultCost,
        };

        var jobHandle = job.Schedule(gridSurface.buffer.Length, 64);
        jobHandle.Complete();

        Profiler.EndSample();
    }
    
    /// <summary>
    /// Align the position to the grid.
    /// </summary>
    /// <param name="positionWS"></param>
    /// <returns></returns>
    public float3 AlignPositionToGrid(float3 positionWS)
    {
        var x = math.floor(positionWS.x / gridSurface.gridSize) * gridSurface.gridSize;
        var y = math.floor(positionWS.y / gridSurface.gridSize) * gridSurface.gridSize;
        var z = math.floor(positionWS.z / gridSurface.gridSize) * gridSurface.gridSize;
        return new float3(x, y, z);
    }
    
    /// <summary>
    /// Try to claim grids.
    /// </summary>
    /// <param name="positionWS"></param>
    /// <param name="size"></param>
    /// <param name="alignedPosition"></param>
    /// <returns></returns>
    public bool TryClaimGrids(float3 positionWS, int2 size, out float3 alignedPosition)
    {
        alignedPosition = AlignPositionToGrid(positionWS);
    
        /*if (!_isInitialized)
        {
            return false;
        }*/
    
        var min = alignedPosition - new float3(size.x * gridSurface.gridSize, 0.0f, size.y * gridSurface.gridSize);
    
        if (!gridSurface.bounds.isPointInside(alignedPosition.xz) || !gridSurface.bounds.isPointInside(min.xz))
        {
            return false;
        }
    
        return gridSurface.TrySetGridsCost(alignedPosition.xz, size, byte.MaxValue);
    }
    
    public void DrawDebug(object parameter)
    {
        if (parameter is not MapController.DebugMode debugMode)
        {
            return;
        }
    
        if (!gridSurface.buffer.IsCreated)
        {
            return;
        }
    
        switch (debugMode)
        {
            case MapController.DebugMode.Grid:
                for (int i = 0; i < gridSurface.buffer.Length; i++)
                {
                    var grid = gridSurface.buffer[i];
                    Gizmos.color = grid.GetDebugColor();
                    Gizmos.DrawWireCube(
                        new Vector3(grid.positionWS.x, 0.0f, grid.positionWS.y),
                        new Vector3(gridSurface.gridSize, 0.0f, gridSurface.gridSize));
                }
                break;
    
            case MapController.DebugMode.GridIndex:
                /*for (int i = 0; i < gridSurface.buffer.Length; i++)
                {
                    var grid = gridSurface.buffer[i];
                    Handles.Label(new Vector3(grid.positionWS.x, 0.0f, grid.positionWS.y), grid.index.ToString());
                }*/
                break;
    
            case MapController.DebugMode.Pathfinding:
                for (var i = 0; i < gridSurface.buffer.Length; i++)
                {
                    var grid = gridSurface.buffer[i];
    
                    if (grid.IsBlocked())
                    {
                        Gizmos.color = Color.red;
                        GizmosUtility.DrawX(new Vector3(grid.positionWS.x, 0.0f, grid.positionWS.y), gridSurface.gridSize * 0.5f);
                        continue;
                    }
    
                    if (math.all(grid.flowDirection == float2.zero))
                    {
                        continue;
                    }
    
                    var gridPosition = new float3(grid.positionWS.x, 0, grid.positionWS.y);
                    var gridDirection = math.normalizesafe(new float3(grid.flowDirection.x, 0, grid.flowDirection.y));
    
                    // gridDirection vector to gizmos color.
                    var absDirection = math.abs(gridDirection);
                    Gizmos.color = new Color(absDirection.x, absDirection.y, absDirection.z);
    
                    GizmosUtility.DrawArrow(
                        gridPosition - gridSurface.gridSize * 0.5f * gridDirection,
                        gridPosition + gridSurface.gridSize * 0.5f * gridDirection,
                        0.25f, 20.0f);
                }
                break;
    
            case MapController.DebugMode.PathfindingCostField:
                /*for (var i = 0; i < gridSurface.buffer.Length; i++)
                {
                    var grid = gridSurface.buffer[i];
                    if (grid.IsBlocked())
                    {
                        Handles.Label(new Vector3(grid.positionWS.x, 0.0f, grid.positionWS.y), ushort.MaxValue.ToString());
                        continue;
                    }
                    Handles.Label(new Vector3(grid.positionWS.x, 0.0f, grid.positionWS.y), grid.flowFieldCost.ToString());
                }*/
                break;
    
            default:
                break;
        }
    }
    
    public void Destroy()
    {
        gridSurface.Dispose();
    }
}