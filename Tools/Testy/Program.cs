// Testy zasad bez Unity, w kilka sekund:  dotnet run -c Release --project Tools/Testy
// Pełny zestaw, razem z zapisem ustawień, uruchamia Unity przy imporcie i budowaniu.
namespace UnityEngine { public sealed class SerializeReference : System.Attribute { } }
static class Program
{
    static int Main(string[] args)
    {
        System.Console.OutputEncoding=System.Text.Encoding.UTF8;
        if(args.Length>0)
        {
            // Tylko wybrane testy, na przykład po błędzie:  dotnet run -c Release --project Tools/Testy -- CheckMakers CheckWards
            int bad=0;
            foreach(var name in args)
                try
                {
                    // Całe zestawy: CampaignChecks, LandChecks, LessonChecks, GloryChecks, ScoreChecks.
                    var set=typeof(BattleChecks).Assembly.GetType(name);
                    if(set!=null) set.GetMethod("Run").Invoke(null,null);
                    else typeof(BattleChecks).GetMethod(name,System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic,System.Type.EmptyTypes).Invoke(null,null);
                    System.Console.WriteLine(name+" przeszedł");
                }
                catch(System.Exception e) { bad++; System.Console.WriteLine("BŁĄD "+name+": "+(e.InnerException??e).Message+"\n"+(e.InnerException??e).StackTrace); }
            return bad>0 ? 1 : 0;
        }
        try { BattleChecks.Run(); }
        catch(System.Exception e) { System.Console.WriteLine("BŁĄD "+e.Message+"\n"+e.StackTrace); return 1; }
        System.Console.WriteLine("Testy zasad przeszły");
        return 0;
    }
}
