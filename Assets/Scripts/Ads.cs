using System;

// Reklama z nagrodą. Na razie zastępcza: czarny ekran z odliczaniem, bez żadnej sieci reklamowej.
// Prawdziwa reklama zastąpi wnętrze Show, a reszta gry zostanie bez zmian.
public static class Ads
{
    public const float Seconds=3;
    static Action reward;
    static float since;
    public static bool Open => reward!=null;
    public static void Show(float now,Action prize) { reward=prize; since=now; }
    public static float Left(float now) => Math.Max(0,Seconds-(now-since));
    // Nagroda należy się dopiero po końcu reklamy.
    public static bool Claim(float now)
    {
        if(!Open || Left(now)>0) return false;
        var prize=reward;
        reward=null;
        prize();
        return true;
    }
    public static void Cancel() => reward=null;
}
