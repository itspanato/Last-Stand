using System.Collections.Generic;
using UnityEngine;

// Wszystkie modele, mapy i ikony gry w jednym zasobie (Resources/GameArt.asset).
// Wypełnia go menu Last Stand › Assety. Kod nie musi znać ścieżek do plików.
public sealed class GameArt : ScriptableObject
{
    [System.Serializable] public sealed class Model
    {
        public string name;
        public Mesh mesh;
        public Material material;
        public int walk, hit, frames;
    }
    public const float Width=128, Depth=88;
    public Model[] models=new Model[0];
    public Material shadow, marks, overlay, groundFour, groundDuel;
    public MapLayout four, duel;
    public Mesh disc, ground;
    public Texture2D[] icons=new Texture2D[0];

    Dictionary<string,Model> byName;
    Dictionary<string,Texture2D> byIcon;
    static GameArt loaded;
    public static GameArt Load() => loaded ? loaded : loaded=Resources.Load<GameArt>("GameArt");
    public Model this[string name]
    {
        get
        {
            if(byName==null)
            {
                byName=new Dictionary<string,Model>();
                foreach(var m in models) byName[m.name]=m;
            }
            return byName.TryGetValue(name,out var model) ? model : throw new KeyNotFoundException("Brak modelu "+name);
        }
    }
    public Texture2D Icon(string name)
    {
        if(byIcon==null)
        {
            byIcon=new Dictionary<string,Texture2D>();
            foreach(var t in icons) if(t) byIcon[t.name]=t;
        }
        return byIcon.TryGetValue(name,out var icon) ? icon : null;
    }
    public void Forget() { byName=null; byIcon=null; }
}
