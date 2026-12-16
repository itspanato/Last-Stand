using System;
using System.Collections.Generic;

// Build before simultaneous attack planning. The order in each list matches the battle
// list, so two equidistant targets keep the same tie-break as a full scan.
sealed class TargetGrid
{
    const int Width=8, Size=8;
    readonly List<Fighter>[] cells=new List<Fighter>[Width*Width];

    public TargetGrid()
    {
        for(int i=0;i<cells.Length;i++) cells[i]=new List<Fighter>(64);
    }

    static int Cell(float p) => Math.Max(0,Math.Min(Width-1,(int)Math.Floor(p/Size)+Width/2));

    public void Rebuild(List<Fighter> units)
    {
        foreach(var cell in cells) cell.Clear();
        foreach(var f in units)
        {
            int x=Cell(f.x),z=Cell(f.z);
            for(int j=Math.Max(0,z-1);j<=Math.Min(Width-1,z+1);j++)
                for(int i=Math.Max(0,x-1);i<=Math.Min(Width-1,x+1);i++)
                    cells[j*Width+i].Add(f);
        }
    }

    public List<Fighter> Candidates(Fighter f,List<Fighter> all)
    {
        // Wider custom profiles must retain their entire range.
        if(f.stats.detection>=Size || f.stats.range>=Size) return all;
        return cells[Cell(f.z)*Width+Cell(f.x)];
    }
}
