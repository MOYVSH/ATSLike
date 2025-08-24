using Unity.Mathematics;

public struct GridCell
{
    public readonly byte initialCost;
    public readonly int2 index;
    public readonly float2 positionWS;

    public float2 flowDirection;
    public byte currentCost;
    public ushort flowFieldCost;
    public bool isBuildable;

    public GridCell(int2 gridIndex, float2 gridPosition, byte cost = 1, bool buildable = false)
    {
        initialCost = cost;
        index = gridIndex;
        positionWS = gridPosition;

        flowDirection = float2.zero;
        currentCost = cost;
        flowFieldCost = ushort.MaxValue;
        isBuildable = buildable;
    }

    public void Reset()
    {
        currentCost = this.IsBlocked() ? byte.MaxValue : initialCost;
        flowFieldCost = ushort.MaxValue;
        flowDirection = float2.zero;
    }

    public override bool Equals(object obj)
    {
        if (obj is GridCell grid)
        {
            return index.Equals(grid.index) && positionWS.Equals(grid.positionWS);
        }
        return false;
    }

    public override int GetHashCode()
    {
        return index.GetHashCode() ^ positionWS.GetHashCode();
    }

    public override string ToString()
    {
        return $"Grid: {index} - {positionWS} - {currentCost} - {flowFieldCost}";
    }     
}