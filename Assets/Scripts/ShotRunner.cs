#if LASTSTAND_SHOTS
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

// Automatyczne zdjęcia ekranów gry na komputerze. Wchodzi tylko do budowania z definicją LASTSTAND_SHOTS.
public sealed class ShotRunner : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod] static void Begin() => new GameObject("Zdjęcia").AddComponent<ShotRunner>();
    string folder="shots";
    static string Arg(string name,string other) { var a=System.Environment.GetCommandLineArgs(); int i=System.Array.IndexOf(a,name); return i<0?other:a[i+1]; }
    IEnumerator Shot(string name,int wait=30)
    {
        for(int i=0;i<wait;i++) yield return null;
        yield return new WaitForEndOfFrame();
        var t=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        t.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
        File.WriteAllBytes(Path.Combine(folder,name+".raw"),t.GetRawTextureData());
        File.WriteAllText(Path.Combine(folder,"size.txt"),Screen.width+" "+Screen.height);
        Destroy(t);
    }
    static void Advance(Battle b,float seconds,Commander player)
    {
        for(int i=0;i<seconds && !b.Ended;i++) { player.Decide(b); b.Step(1); }
    }
    IEnumerator Start()
    {
        Application.runInBackground=true;
        folder=Arg("-shots",folder);
        Directory.CreateDirectory(folder);
        string only=Arg("-only","all");
        bool Want(string s) => only=="all" || only.Split(',').Contains(s);
        yield return null;
        var g=FindFirstObjectByType<Prototype>();
        if(Want("menu")) yield return Shot("01-menu",40);
        g.Play(null,true);
        if(Want("perki")) yield return Shot("02-perki");
        var b=g.Sim;
        b.Choose(0,Perk.Halberds); g.Base();
        if(Want("start")) yield return Shot("03-start",50);
        var p=new Commander(0,Opening.Army);
        Advance(b,150,p);
        g.Paused=false; g.Base();
        if(Want("walka")) yield return Shot("04-walka",90);
        if(Want("srodek")) { g.Jump(Vector2.zero); yield return Shot("05-srodek",60); }
        if(Want("calosc")) { g.Overview(); yield return Shot("06-calosc",60); g.Base(); }
        if(Want("armia")) { g.Hud.OpenCastle(); yield return Shot("07-armia",40); }
        if(Want("oddzialy")) { g.Hud.Show(2); yield return Shot("08-oddzialy"); g.Hud.Show(2,1); yield return Shot("09-umiejetnosc"); }
        if(Want("koszary")) { g.Front(1); g.Hud.OpenGate(); yield return Shot("10-koszary",50); }
        if(Want("obrona")) { g.Hud.Show(4); yield return Shot("11-obrona"); }
        if(Want("bohater")) { g.Hud.Show(5); yield return Shot("12-bohater"); }
        if(Want("obozy")) { g.Hud.OpenCamps(); yield return Shot("13-obozy"); }
        if(Want("rywal")) { g.Rival(1); g.Hud.OpenRival(1); yield return Shot("14-rywal",60); }
        g.Hud.Close();
        if(Want("jednostka")) { g.Base(); for(int i=0;i<40;i++) yield return null; b.selected=b.units.FirstOrDefault(u=>u.team==0 && u.kind==5) ?? b.units.First(u=>u.team==0); yield return Shot("15-jednostka"); b.selected=null; }
        if(Want("pauza")) { g.Menu(); yield return Shot("16-pauza"); g.Resume(); }
        if(Want("pozno")) { Advance(b,500,p); g.Base(); yield return Shot("17-pozno",60); g.Overview(); yield return Shot("18-pozno-calosc",60); }
        if(Want("wyniki")) { Advance(b,3000,p); yield return Shot("19-wyniki",60); }
        if(Want("pojedynek"))
        {
            g.Play(Opening.Army,false); b=g.Sim; b.Choose(0,Perk.Banner); p=new Commander(0,Opening.Market);
            Advance(b,140,p); g.Paused=false; yield return Shot("20-pojedynek",60);
            b.Summon(0,0); g.Hud.OpenGate(); yield return Shot("21-pojedynek-koszary",40);
        }
        if(Want("testy")) { g.Play(null,false); yield return Shot("22-testy",240); g.Hud.Show(100); yield return Shot("23-testy-panel"); }
        if(Want("tempo"))
        {
            // Pomiar klatek przy pełnej mapie.
            QualitySettings.vSyncCount=0; Application.targetFrameRate=1000;
            g.Play(null,true); b=g.Sim; b.Choose(0,Perk.Camps); p=new Commander(0,Opening.Army); Advance(b,600,p); g.Paused=false; g.Overview();
            for(int i=0;i<60;i++) yield return null;
            float t=Time.realtimeSinceStartup; int n=0; while(Time.realtimeSinceStartup-t<5) { n++; yield return null; }
            Debug.Log($"TEMPO {n/(Time.realtimeSinceStartup-t):0} FPS, jednostek {b.units.Count}");
        }
        Application.Quit();
    }
}
#endif
