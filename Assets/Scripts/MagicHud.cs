using UnityEngine;

public partial class BattleHud
{
    static readonly string[] Perks={"—","Zakon Rycerski","Kusznicy","Kapłani","Gwardia Królewska","Wojenne Obozy","Sztandar Króla"};
    static readonly Color Muted=new Color32(190,202,214,255);
    static readonly string[] Effects={
        "Rycerze zamiast ciężkiej piechoty.\nSzarża: podwójny cios i ogłuszenie.",
        "Kusznicy zamiast łuczników.\nBełt przebija do 3 wrogów.",
        "Kapłani zamiast magów.\nSłabszy atak, leczą rannych.",
        "2 włóczników zamiast 3 piechurów.\n+50% na ciężkich i bohaterów.",
        "Każdy obóz: posiłki +10% siły\ni o 10% częściej. Najwyżej 3 obozy.",
        "Wokół bohatera +2 ataku, +1 pancerza.\nBohater wraca po 10 s."
    };

    // Three rows of two cards. Duels have no camps, so that card stays closed there.
    void ChoosePerk(Battle b,System.Action menu)
    {
        var r=new Rect(bar.center.x-420*scale,Screen.height-Screen.safeArea.center.y-224*scale,
            840*scale,448*scale);
        Fill(r,Slate);
        Fill(Box(r,0,0,840,3),Gold);
        Text(Box(r,0,8,840,36),"Wybierz perk ludzi na ten mecz",Gold,24);
        Text(Box(r,0,42,840,26),"Po wyborze gra pozostanie na pauzie.",Color.white,16);
        for(int i=0;i<6;i++)
        {
            var perk=(Perk)(i+1);
            float x=12+412*(i%2),y=74+106*(i/2);
            bool open=b.Available(perk);
            if(Button(Box(r,x,y,404,98),"",Key,open)) b.Choose(0,perk);
            Fill(Box(r,x,y,open?5:404,98),open?Gold:Slate);
            string state=open?"":"  ·  tylko Last Stand";
            Text(Box(r,x+8,y+6,390,34),Perks[i+1]+state,open?Gold:Muted,20);
            Text(Box(r,x+8,y+40,390,52),Effects[i],open?Color.white:Muted,16);
        }
        if(Button(Box(r,320,396,200,44),"Wróć do menu",Key)) menu();
    }

    void MagicPanel(Battle b)
    {
        var m=b.magic[0];
        var r=Shop;
        string lane=b.four?"   ·   "+FrontNames[b.lane]:"";
        Text(Box(r,0,1,474,39),$"{Perks[(int)m.Choice]}   ·   Mana {m.Mana}/100 (+{m.Regen}/s)"+lane,Blue,17);
        Fill(Box(r,10,40,454,4),Key);
        Fill(Box(r,10,40,454*m.Mana/100f,4),Blue);
        SpellRow(b,Spell.Rally,51,"Okrzyk  ·  +5 ataku na 8 s");
        SpellRow(b,Spell.Heal,114,"Leczenie  ·  do +40 HP");
    }

    void SpellRow(Battle b,Spell spell,int y,string title)
    {
        int n=b.Targets(0,b.lane,spell);
        int wait=b.SpellWait(0,spell), cost=Magic.Cost(spell);
        int missing=cost-b.magic[0].Mana;
        Text(Box(Shop,4,y,245,30),title,Color.white,17);
        Text(Box(Shop,4,y+29,245,26),$"Cele {n}   ·   Koszt {cost}",Blue,15);
        var button=Box(Shop,254,y,211,55);
        if(wait>0) Text(button,$"Za {wait} s",Gold,18);
        else if(n==0) Text(button,spell==Spell.Heal?"Brak rannych":"Brak celów",Gold,17);
        else if(missing>0) Text(button,$"Brak {missing} many",Gold,17);
        else if(Button(button,"Użyj",Gold)) b.Cast(0,b.lane,spell);
    }
}
