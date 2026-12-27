using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Każda rasa ma komplet ikon i żadna nie jest pustym obrazkiem.
public static class IconChecks
{
    static void Check(bool success,string label)
    {
        if(!success) throw new InvalidOperationException("Ikony: "+label);
    }
    // Ikony w grze są skompresowane i nieczytelne dla kodu, dlatego sprawdzamy same pliki.
    public static bool Blank(byte[] png)
    {
        var t=new Texture2D(2,2);
        try
        {
            if(!t.LoadImage(png)) return true;
            int seen=0;
            foreach(var p in t.GetPixels32()) if(p.a>8) seen++;
            return seen<t.width*t.height/50;
        }
        finally { UnityEngine.Object.DestroyImmediate(t); }
    }

    [MenuItem("Last Stand/Assety/Sprawdź ikony")]
    public static void Run()
    {
        var art=GameArt.Load();
        var bad=new List<string>();
        foreach(var icon in art.icons)
            if(!icon) bad.Add("pusty wpis w GameArt");
            else if(Blank(File.ReadAllBytes(AssetDatabase.GetAssetPath(icon)))) bad.Add(icon.name+" jest pustym obrazkiem");
        void Need(string where,string icon) { if(string.IsNullOrEmpty(icon) || !art.Icon(icon)) bad.Add(where+": brak ikony "+icon); }
        foreach(var race in Races.All)
        {
            var f=Folk.Of(race);
            for(int t=0;t<4;t++)
            {
                Need(f.name+", bohater",f.heroFace+"-"+t);
                if(f.secondFace!=null) Need(f.name+", drugi bohater",f.secondFace+"-"+t);
                foreach(var face in f.faces) Need(f.name+", oddział",face+"-"+t);
                for(int level=0;level<4;level++) { Need(f.name+", zamek",f.Castle(level)+"-"+t); Need(f.name+", koszary",f.Barracks(level)+"-"+t); }
            }
            foreach(var face in f.perkFaces) Need(f.name+", perk",face);
            Need(f.name+", zaklęcie",f.SpellIcon); Need(f.name+", superbroń",f.WeaponIcon);
            Need(f.name+", ruiny",f.CastleRuin); Need(f.name+", ruiny",f.BarracksRuin);
        }
        foreach(var troop in Folk.Troops) if(troop!=null) for(int t=0;t<4;t++) Need("Panel oddziału",troop+"-"+t);
        foreach(var c in Champions.All) if(c.face!=null) Need(c.name,c.face+"-0");
        foreach(var part in BattleHud.PartIcons) Need("Część prototypu",part);
        Check(bad.Count==0,string.Join("; ",bad));
        Debug.Log("Ikony sprawdzone: "+art.icons.Length);
    }
}
