using System;
using System.Collections.Generic;
using QFramework;
using Unity.Mathematics;
using UnityEngine;

public class MapController : MonoSingleton<MapController>, IController
{
    public enum DebugMode
    {
        None,
        Grid,
        GridIndex,
        Pathfinding,
        PathfindingCostField
    }
    
    // 地图边界 四叉树和FlowMap通用一个最大尺寸 
    public Bounds mainBound;
    // 四叉树最大深度 现在需求是四叉树的最小尺寸为 1x1 之后尽量将gridSize设置为2的n次方 这两个值最好是一样的
    public int maxDepth;
    // 网格尺寸
    // grideSize = mainBound.size.x / (2^maxDepth)
    public float gridSize = 1.0f;
    // 默认代价
    [Range(1, 255)]
    public int defaultCost = 1;
    
    [SerializeField]
    private DebugMode mapDebugMode = DebugMode.Grid;
    
    //对象数据
    public List<GameObject> objList;
    //获取需要管理对象的父对象
    public Transform[] gos;
    
    //Role
    private Role role;
    
    private MapQuadTreeSystem MQTSystem
    {
        get
        {
            if (mqtSystem == null)
            {
                mqtSystem = this.GetSystem<MapQuadTreeSystem>();
            }
            return mqtSystem;
        }
    }
    private MapQuadTreeSystem mqtSystem;
    
    
    private PathfindSystem PathfindSystem
    {
        get
        {
            if (pathfindSystem == null)
            {
                pathfindSystem = this.GetSystem<PathfindSystem>();
            }
            return pathfindSystem;
        }
    }
    private PathfindSystem pathfindSystem;
    
    // 初始化函数
    protected override void Init()
    {
        // 从gos数组中获取所有需要管理的对象
        int count = 0;
        foreach (var go in gos)
        {
            if (go == null) continue;
            // 获取该对象下的所有子对象
            var children = go.GetComponentsInChildren<Transform>();
            foreach (var child in children)
            {
                if (child != go.transform) // 排除父对象本身
                {
                    objList.Add(child.gameObject);
                    count++;
                }
            }
        }
        
        ResourcesManager.Instance.goM = new Dictionary<GameObject, MeshRenderer>(count);
        for (int i = 0; i < count;++i)
        {
            ResourcesManager.Instance.OnActiveObjDic.Add(objList[i]);
            objList[i].GetComponent<MeshRenderer>().enabled = false;
            ResourcesManager.Instance.goM.Add(objList[i], objList[i].GetComponent<MeshRenderer>());
            objList.Add(objList[i]);
        }
        
        //获取Role下的Role脚本组件
        role = GameObject.Find("Role").GetComponent<Role>();
    }
    
    public void Update()
    {
        if (role.bMove)
        {
            MQTSystem?.OnCameraMove(role.mCamera);
        }

        if (Input.GetMouseButtonDown(0))
        {
            var mousePosition = InputUtility.GetMousePositionWS(Camera.main);
            var position2D = new float2(mousePosition.x, mousePosition.z);
            PathfindSystem.GenerateFlowField(position2D);
        }
    }
    
    
    private void OnDrawGizmosSelected()
    {
        // 画出场流地图的边界
        DrawFlowMapCellBounds();
        
        if (mapDebugMode == DebugMode.None)
        {
            this.GetSystem<MapQuadTreeSystem>().DrawDebug(mapDebugMode);
        }
        else
        {
            this.GetSystem<MapGridSystem>().DrawDebug(mapDebugMode);
        }
    }

    private void DrawFlowMapCellBounds()
    {
        Gizmos.color = MapGridUtility.GetDebugColor((byte)defaultCost);
        Gizmos.DrawWireCube(transform.position, mainBound.size);
    }
    
    
    public IArchitecture GetArchitecture()
    {
        return GameArchitecture.Interface;
    }

    public string logTag => "MapController";
    public void Log(object msg, GameObject context = null) => Debug.Log($"[{logTag}] {msg}", context);
    public void LogWarning(object msg, GameObject context = null) => Debug.LogWarning($"[{logTag}] {msg}", context);
    public void LogError(object msg, GameObject context = null) => Debug.LogError($"[{logTag}] {msg}", context);
}
