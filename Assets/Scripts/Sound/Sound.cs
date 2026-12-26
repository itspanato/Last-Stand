using System.Collections.Generic;
using UnityEngine;

// Odtwarzanie: głośność, głosy odgłosów i dwie warstwy muzyki. Kto i kiedy ma coś zagrać, decyduje BattleEar.
// Pliki leżą w Resources/Dzwieki, a powstają w Art/Audio. Brak pliku oznacza ciszę, nie błąd.
public sealed class Sound : MonoBehaviour
{
    const string MusicKey="sound.music", EffectsKey="sound.effects", Folder="Dzwieki/";
    // Suwaki stoją na trzech czwartych. Muzyka ma zostać pod odgłosami.
    const float Start_=.75f, MusicTop=.7f, EffectsTop=1.2f;
    const int Voices=24;
    // Przy dwustu żołnierzach cios przypada co klatkę. Strzały (0) i trafienia (1) mają osobne limity,
    // żeby łucznicy nie zagłuszyli mieczy.
    static readonly float[] Crowd={ .13f,.07f };
    readonly float[] crowded=new float[2];

    public static Sound Me { get; private set; }
    static float music=-1, effects=-1;
    public static float Music { get { Read(); return music; } set { music=Mathf.Clamp01(value); PlayerPrefs.SetFloat(MusicKey,music); } }
    public static float Effects { get { Read(); return effects; } set { effects=Mathf.Clamp01(value); PlayerPrefs.SetFloat(EffectsKey,effects); } }
    static void Read()
    {
        if(music>=0) return;
        music=PlayerPrefs.GetFloat(MusicKey,Start_);
        effects=PlayerPrefs.GetFloat(EffectsKey,Start_);
    }
    // Ucho słyszy głośność logarytmicznie, więc suwak idzie po kwadracie.
    static float Curve(float v) => v*v;

    [RuntimeInitializeOnLoadMethod]
    static void Begin()
    {
        var o=new GameObject("Dźwięk",typeof(AudioListener));
        DontDestroyOnLoad(o);
        Me=o.AddComponent<Sound>();
    }

    // Odgłosy jednej nazwy: warianty pliku i czas ostatniego użycia.
    sealed class Family { public AudioClip[] clips; public float last=-10; public int turn; }
    readonly Dictionary<string,Family> families=new Dictionary<string,Family>();
    GameObject speaker;
    readonly AudioSource[] voices=new AudioSource[Voices];
    readonly int[] ranks=new int[Voices];
    readonly float[] levels=new float[Voices];
    readonly Deck[] decks=new Deck[2];
    int deck;
    Race? theme;
    // Zwycięstwo i wielkie wybuchy na chwilę uciszają muzykę.
    float duck=1, duckUntil, duckLevel=1;
    public float Heat { get; private set; }
    // Jak gorąco ma być: od samego spokojnego motywu do pełnej bitwy.
    public float Goal;
    public BattleEar Ear { get; private set; }
#if LASTSTAND_SHOTS
    public readonly Dictionary<string,int> played=new Dictionary<string,int>();
    public string Status => decks[deck].Status+$" żar {Heat:0.00}";
    public int Slip => decks[deck].Slip;
    public int Position => decks[deck].Position;
#endif

    void Awake()
    {
        // Źródła mają osobny obiekt, bo filtr założony na słuchacza łapałby także je.
        speaker=new GameObject("Głośniki");
        speaker.transform.SetParent(transform);
        var sets=new Dictionary<string,List<AudioClip>>();
        foreach(var c in Resources.LoadAll<AudioClip>(Folder+"Odglosy"))
        {
            // miecz-3 to trzeci wariant miecza.
            int cut=c.name.LastIndexOf('-');
            string name=cut>0 && char.IsDigit(c.name[cut+1]) ? c.name.Substring(0,cut) : c.name;
            if(!sets.TryGetValue(name,out var list)) sets[name]=list=new List<AudioClip>();
            list.Add(c);
        }
        foreach(var s in sets) families[s.Key]=new Family { clips=s.Value.ToArray() };
        for(int i=0;i<Voices;i++) voices[i]=Source(i);
        for(int i=0;i<2;i++) decks[i]=new Deck(Source(0),Source(0));
        Ear=new BattleEar(this);
    }
    AudioSource Source(int priority)
    {
        var s=speaker.AddComponent<AudioSource>();
        s.playOnAwake=false;
        s.spatialBlend=0;
        s.priority=priority==0 ? 0 : 64+priority;
        return s;
    }

    // rank: ważniejszy odgłos zabiera głos mniej ważnemu. gap: najkrótsza przerwa między odgłosami tej samej nazwy.
    public bool Play(string name,float volume=1,float pan=0,int rank=1,float gap=.05f,float wobble=0)
    {
        if(volume<.03f || Effects<=0 || !families.TryGetValue(name,out var f)) return false;
        float now=Time.unscaledTime;
        if(now-f.last<gap || rank<=1 && now-crowded[rank]<Crowd[rank]) return false;
        int best=-1;
        float worst=float.MaxValue;
        for(int i=0;i<Voices;i++)
        {
            if(!voices[i].isPlaying) { best=i; break; }
            if(ranks[i]>rank) continue;
            float value=ranks[i]*10+levels[i];
            if(value<worst) { worst=value; best=i; }
        }
        if(best<0) return false;
        f.last=now;
        if(rank<=1) crowded[rank]=now;
        // Każdy wariant po kolei, z losowym przeskokiem, żeby ten sam nie zagrał dwa razy z rzędu.
        if(f.clips.Length>1) f.turn=(f.turn+1+Random.Range(0,f.clips.Length-1))%f.clips.Length;
        var v=voices[best];
        v.Stop();
        v.clip=f.clips[f.turn];
        v.volume=Mathf.Min(1,volume*Curve(Effects)*EffectsTop);
        v.pitch=1+Random.Range(-wobble,wobble);
        v.panStereo=pan;
        ranks[best]=rank; levels[best]=volume;
        v.Play();
#if LASTSTAND_SHOTS
        played.TryGetValue(name,out int n); played[name]=n+1;
#endif
        return true;
    }
    public static void Click() { if(Me) Me.Play("klik",1,0,3,.04f,.03f); }
    public static void Touch(string name) { if(Me) Me.Play(name,1,0,3,.08f); }

    public void Duck(float level,float seconds) { duckLevel=level; duckUntil=Time.unscaledTime+seconds; }

    public void Theme(Race race)
    {
        if(theme==race) return;
        theme=race;
        deck=1-deck;
        decks[deck].Load(Folder+"Muzyka/muzyka-"+race switch { Race.Fungi=>"grzyby", Race.Stones=>"kamienie", Race.Demons=>"demony", Race.Undead=>"nieumarli", Race.Makers=>"bogoroby", _=>"ludzie" });
    }

    void LateUpdate()
    {
        Ear.Listen();
        float dt=Mathf.Min(.1f,Time.unscaledDeltaTime);
        // Bitwa wchodzi szybko, a uspokaja się powoli, żeby muzyka nie skakała.
        Heat=Mathf.MoveTowards(Heat,Goal,dt*(Goal>Heat ? .6f : .1f));
        duck=Mathf.MoveTowards(duck,Time.unscaledTime<duckUntil ? duckLevel : 1,dt*(Time.unscaledTime<duckUntil ? 4 : .6f));
        float all=Curve(Music)*MusicTop*duck;
        for(int i=0;i<2;i++) decks[i].Step(i==deck,all,Heat,dt);
    }

    // Jeden motyw: spokojna warstwa gra zawsze, bitewna dochodzi. Obie startują w tej samej próbce.
    sealed class Deck
    {
        readonly AudioSource calm, fight;
        ResourceRequest a, b;
        float fade;
        bool ready;
        double start;
        public Deck(AudioSource calm,AudioSource fight)
        {
            this.calm=calm; this.fight=fight;
            calm.loop=fight.loop=true;
        }
        public string Status => $"{(calm.clip ? calm.clip.name : "-")} gra {calm.isPlaying}/{fight.isPlaying} głośność {calm.volume:0.00}/{fight.volume:0.00}";
        public int Position => calm.timeSamples;
        public int Slip => ready ? calm.timeSamples-fight.timeSamples : 0;

        public void Load(string path)
        {
            Drop();
            a=Resources.LoadAsync<AudioClip>(path+"-spokoj");
            b=Resources.LoadAsync<AudioClip>(path+"-walka");
        }
        void Drop()
        {
            calm.Stop(); fight.Stop();
            var old=calm.clip; var second=fight.clip;
            calm.clip=fight.clip=null;
            if(old) Resources.UnloadAsset(old);
            if(second) Resources.UnloadAsset(second);
            a=b=null;
            ready=false; fade=0;
        }
        public void Step(bool active,float volume,float heat,float dt)
        {
            if(a!=null && a.isDone && b.isDone)
            {
                calm.clip=a.asset as AudioClip; fight.clip=b.asset as AudioClip;
                a=b=null;
                if(calm.clip) calm.clip.LoadAudioData();
                if(fight.clip) fight.clip.LoadAudioData();
            }
            if(!calm.clip) return;
            if(!ready)
            {
                if(calm.clip.loadState!=AudioDataLoadState.Loaded || fight.clip && fight.clip.loadState!=AudioDataLoadState.Loaded) return;
                ready=true;
                calm.volume=fight.volume=0;
                start=AudioSettings.dspTime+.2;
                calm.PlayScheduled(start);
                if(fight.clip) fight.PlayScheduled(start);
            }
            fade=Mathf.MoveTowards(fade,active ? 1 : 0,dt/(active ? 1.2f : 1.6f));
            if(!active && fade<=0) { Drop(); return; }
            calm.volume=volume*fade*(1-.15f*heat);
            fight.volume=volume*fade*Mathf.Sqrt(heat);
            // Po uśpieniu telefonu warstwy mogą się rozjechać. Poprawka tylko wtedy, gdy bitewnej nie słychać.
            if(fight.clip && heat<.02f && AudioSettings.dspTime>start+1 && Mathf.Abs(Slip)>2000 && calm.timeSamples<calm.clip.samples-20000) fight.timeSamples=calm.timeSamples;
        }
    }
}
