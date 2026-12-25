// Testy zasad bez Unity, w kilka sekund:  dotnet run -c Release --project Tools/Testy
// Pełny zestaw, razem z zapisem ustawień, uruchamia Unity przy imporcie i budowaniu.
namespace UnityEngine { public sealed class SerializeReference : System.Attribute { } }
static class Program
{
    static int Main()
    {
        System.Console.OutputEncoding=System.Text.Encoding.UTF8;
        try { BattleChecks.Run(); }
        catch(System.Exception e) { System.Console.WriteLine("BŁĄD "+e.Message+"\n"+e.StackTrace); return 1; }
        System.Console.WriteLine("Testy zasad przeszły");
        return 0;
    }
}
