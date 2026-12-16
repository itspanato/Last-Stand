using UnityEngine;

public partial class BattleHud
{
    static readonly string[] Perks={"—","Źródło","Warta","Strzelcy"};
    static readonly string[] Effects={
        "Mana dowódcy regeneruje się szybciej (3 zamiast 2/s)",
        "+1 do pancerza piechurów i ciężkiej piechoty",
        "+2 do ataku każdego łucznika"
    };

    void ChoosePerk(Battle b,System.Action menu)
    {
        var r=new Rect(bar.center.x-338*scale,Screen.height-Screen.safeArea.center.y-177*scale,
            676*scale,354*scale);
        Fill(r,Slate);
        Fill(Box(r,0,0,676,3),Gold);
        Text(Box(r,0,12,676,41),"Wybierz perk na ten mecz",Gold,24);
        Text(Box(r,0,52,676,34),"Dotknij nazwy. Po wyborze gra pozostanie na pauzie.",Color.white,17);
        for(int i=0;i<3;i++)
        {
            float y=96+64*i;
            if(Button(Box(r,12,y,144,54),Perks[i+1],Blue)) b.Choose(0,(Perk)(i+1));
            Text(Box(r,161,y,505,54),Effects[i],Color.white,17);
        }
        if(Button(Box(r,238,294,200,46),"Wróć do menu",Key)) menu();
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
