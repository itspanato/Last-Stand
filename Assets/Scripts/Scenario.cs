using UnityEngine;

public static class Scenario
{
    const string Key = "lab.setup.v2";
    [System.Serializable]
    class Setup
    {
        public int[] counts = new int[8], bonus;
        public float speed, interval;
        public int collision;
        public bool autoWaves, immortal;
    }

    public static bool Exists => PlayerPrefs.HasKey(Key);

    public static void Save(Battle b, float speed)
    {
        PlayerPrefs.SetString(Key,Encode(b,speed));
        PlayerPrefs.Save();
    }

    internal static string Encode(Battle b,float speed)
    {
        var s = new Setup { bonus=b.bonus, interval=b.interval, collision=b.collision,
            autoWaves=b.autoWaves, immortal=b.immortal, speed=speed };
        for(int i=0;i<8;i++) s.counts[i]=b.counts[i/4,i%4];
        return JsonUtility.ToJson(s);
    }

    public static float Load(Battle b)
    {
        if(!Exists) return 1;
        return Restore(b,PlayerPrefs.GetString(Key));
    }

    internal static float Restore(Battle b,string json)
    {
        var s = JsonUtility.FromJson<Setup>(json);
        for(int i=0;i<8;i++) b.counts[i/4,i%4]=s.counts[i];
        s.bonus.CopyTo(b.bonus,0);
        b.interval=s.interval;
        b.collision=s.collision;
        b.autoWaves=s.autoWaves;
        b.immortal=s.immortal;
        b.Reset();
        return s.speed;
    }
}
