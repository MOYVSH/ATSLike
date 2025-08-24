using QFramework;
using Unity.Mathematics;
using UnityEngine;

public class MapQuadTreeSystem : AbstractSystem
{
    public bool AfterSceneInited = false;
    
    private QuadTree tree;
    
    private Bounds mainBound;
    private int maxDepth;
    protected override void OnInit()
    {
        
    }

    public void AfterSceneInit()
    {
        AfterSceneInited = false;
        
        mainBound = MapController.Instance.mainBound;
        maxDepth = MapController.Instance.maxDepth;
        var objList = MapController.Instance.objList;
        
        // 初始化四叉树
        tree = new QuadTree(mainBound, maxDepth);
        
        var quadNodeSize = mainBound.size.x / math.pow(2, maxDepth);
        Log("QuadNodeSize:" + quadNodeSize);

        
        //将泛型集合中的所有对象数据插入四叉树中
        foreach (var t in objList)
        {
            tree.InsertObj(t);
        }
        
        // 计算地图宽度和高度
        int width = (int)mainBound.size.x;
        int height = (int)mainBound.size.z;
        
        AfterSceneInited = true;
    }
    
    

    public void OnCameraMove(Camera camera)
    {
        if (!AfterSceneInited) 
            return;
        tree.TriggerMove(camera);
    }
    
    public void DrawDebug(object parameter)
    {
        tree.DrawBound();
    }
}