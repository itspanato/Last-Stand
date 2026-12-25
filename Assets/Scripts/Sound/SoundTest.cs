#if LASTSTAND_SHOTS
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Nagrywa to, co naprawdę wychodzi z gry, i wycisza głośniki komputera. Uruchamianie: LastStand.exe -only dzwiek -rasa demony.
public sealed class SoundTest : MonoBehaviour
{
    readonly List<float> tape=new List<float>(48000*2*120);
    int channels=2;
    void OnAudioFilterRead(float[] data,int count)
    {
        lock(tape) { channels=count; tape.AddRange(data); }
        System.Array.Clear(data,0,data.Length);
    }
    void Write(string file)
    {
        float[] x; lock(tape) x=tape.ToArray();
        using var w=new BinaryWriter(File.Create(file));
        int rate=AudioSettings.outputSampleRate;
        w.Write("RIFF".ToCharArray()); w.Write(36+x.Length*4); w.Write("WAVEfmt ".ToCharArray());
        w.Write(16); w.Write((short)3); w.Write((short)channels); w.Write(rate); w.Write(rate*channels*4); w.Write((short)(channels*4)); w.Write((short)32);
        w.Write("data".ToCharArray()); w.Write(x.Length*4);
        var raw=new byte[x.Length*4]; System.Buffer.BlockCopy(x,0,raw,0,raw.Length); w.Write(raw);
    }
    static void Expect(string what,bool ok) => Debug.Log("DZWIEK "+(ok?"OK ":"BLAD ")+what);
    static IEnumerator Wait(float s) { float end=Time.realtimeSinceStartup+s; while(Time.realtimeSinceStartup<end) yield return null; }

    public static IEnumerator Run(Prototype g,Race race,string folder)
    {
        var sound=Sound.Me;
        var tape=sound.gameObject.AddComponent<SoundTest>();
        float music=Sound.Music, effects=Sound.Effects;
        Sound.Music=Sound.Effects=.75f;
        Application.targetFrameRate=60;
        float zero=Time.realtimeSinceStartup;
        void Mark(string what) => Debug.Log($"DZWIEK {Time.realtimeSinceStartup-zero:0.0} s: {what}; {sound.Status}");
        g.Play(null,true); g.Pick(race);
        yield return Wait(5);
        Mark("wybór perku, próbka "+sound.Position);
        Expect("spokojny motyw rasy gra",sound.Status.Contains("gra True/True") && sound.Heat==0 && sound.Position>44100);
        var b=g.Sim; var p=new Commander(0,Opening.Army);
        b.Choose(0,Races.Pick(race,Perk.Order));
        yield return null; yield return null;
        Expect("wybór perku słychać",sound.played.ContainsKey("perk"));
        for(int i=0;i<330 && !b.Ended;i++) { p.Decide(b); b.Step(1); }
        for(int i=0;i<60 && b.heroes[0].Body==null;i++) { b.Summon(0,1); p.Decide(b); b.Step(1); }
        g.Paused=false; g.Speed=1;
        yield return Wait(.5f);
        sound.played.Clear();
        for(int i=0;i<7;i++)
        {
            // Kamera nad najgęstszą walką gracza.
            var eye=b.units.Where(u=>u.team==0).OrderByDescending(u=>b.units.Count(v=>v.team!=0 && Mathf.Abs(v.x-u.x)+Mathf.Abs(v.z-u.z)<5)).FirstOrDefault();
            if(eye!=null) g.Jump(new Vector2(eye.x,eye.z));
            if(i==2) b.Cast(0,b.lane,Spell.Rally);
            if(i==4) b.Cast(0,b.lane,Spell.Heal);
            yield return Wait(1.8f);
        }
        Mark("walka");
        Expect("bitewna warstwa weszła",sound.Heat>.25f);
        Expect("warstwy idą równo: "+sound.Slip,Mathf.Abs(sound.Slip)<2500);
        // Zaklęcie zamku, superbroń i alarm: wrogowie stają pod zamkiem.
        g.Base();
        for(int i=0;i<14;i++) b.units.Add(new Fighter { id=910000+i,team=1,race=b.races[1],kind=i%3,stats=b.stats[i%3],hp=b.stats[i%3].maxHp,x=b.HomeX(0)*.72f+i%5*.7f,z=b.HomeZ(0)*.72f+i/5*.7f,attacker=1,dest=0,entry=1,lane=1 });
        yield return Wait(1);
        bool ward=b.Ward(0);
        yield return Wait(3.4f);
        // Czas do superbroni mija bez strat w zamkach, żeby każda rasa mogła ją odpalić.
        void Mend() { for(int t=0;t<4;t++) b.hp[t]=b.CastleMax(t); }
        void Skip() { for(int k=0;k<30;k++) { b.Step(1/30f); Mend(); } }
        IEnumerator Hold(float time) { float end=Time.realtimeSinceStartup+time; while(Time.realtimeSinceStartup<end) { Mend(); yield return null; } }
        for(int i=0;i<900 && b.WeaponWait(0)>0;i++) Skip();
        Mark("broń za "+b.WeaponWait(0));
        int target=System.Array.FindIndex(b.hp,1,h=>h>0);
        for(int i=0;i<200 && (b.economies[0].Gold<Battle.WeaponCost || !b.CanFire(0,target));i++) Skip();
        bool fire=!b.Ended && target>0 && b.Fire(0,target);
        yield return Hold(3);
        if(fire) { for(int i=0;i<11;i++) Skip(); yield return Hold(3.5f); }
        g.Paused=true;
        yield return Wait(.3f);
        Mark($"zaklęcie {ward}, superbroń {fire}");
        string[] name={ "ludzie","grzyby","kamienie","demony","nieumarli" };
        Expect("zaklęcie rasy",ward && sound.played.ContainsKey("zaklecie-"+name[(int)race]));
        Expect("superbroń",fire && sound.played.ContainsKey("superbron-start") && sound.played.ContainsKey("superbron-cios"));
        g.Paused=false;
        // Koniec bitwy. Jeśli gracz padł już wcześniej, porażka zagrała w tamtej chwili.
        bool won=race!=Race.Fungi && !b.Ended;
        b.hp[0]=0; b.hp[2]=0; b.hp[3]=0;
        if(won) { b.hp[0]=500; b.hp[1]=0; }
        yield return Wait(6);
        Expect("koniec bitwy",sound.played.ContainsKey(won ? "zwyciestwo" : "porazka"));
        Mark("koniec");
        g.Leave();
        g.Pick(race);
        yield return Wait(2);
        Mark("menu");
        Expect("menu bez odgłosów walki",sound.Goal==0);
        Debug.Log("DZWIEK zagrane: "+string.Join(", ",sound.played.OrderByDescending(q=>q.Value).Select(q=>q.Key+" "+q.Value)));
        tape.Write(Path.Combine(folder,"nagranie.wav"));
        Sound.Music=music; Sound.Effects=effects;
        PlayerPrefs.Save();
    }
}
#endif
