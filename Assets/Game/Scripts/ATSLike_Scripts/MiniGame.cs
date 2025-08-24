using UnityEngine;

public class MiniGame : ArchitectureProxy<MiniGame>
{
    public override void Init()
    {
        Debug.Log("<color=green>MiniGame Architecture Init</color>");
        RegisterUtility();
        RegisterModel();
        RegisterSystem();
    }

    private void RegisterModel()
    {
        
    }

    private void RegisterSystem()
    {
        this.RegisterSystem(new MapGridSystem());
        this.RegisterSystem(new MapQuadTreeSystem());
        this.RegisterSystem(new PathfindSystem());
    }

    private void RegisterUtility()
    {
        this.RegisterUtility<YooassetUtility>(new YooassetUtility());
        this.RegisterUtility<LubanUtility>(new LubanUtility());
    }
}
