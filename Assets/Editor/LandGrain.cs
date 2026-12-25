using System.IO;
using UnityEditor;
using UnityEngine;

// Powtarzalna faktura podłoża. Bake w edytorze, bez liczenia komórek na telefonie.
// R: łaty roślinności, G: uskoki, B: wysokość kamyków, A: ziarnistość.
public static class LandGrain
{
    static float Hash(int x,int y,int period,int salt=0)
    {
        x=(x%period+period)%period;
        y=(y%period+period)%period;
        uint h=(uint)(x*374761393+y*668265263+salt*116147);
        h=(h^(h>>13))*1274126177u;
        return ((h^(h>>16))&65535)/65535f;
    }

    static float Noise(float u,float v,int period)
    {
        float a=u*period,b=v*period;
        int x=Mathf.FloorToInt(a),y=Mathf.FloorToInt(b);
        float s=Mathf.SmoothStep(0,1,a-x),t=Mathf.SmoothStep(0,1,b-y);
        return Mathf.Lerp(Mathf.Lerp(Hash(x,y,period),Hash(x+1,y,period),s),
                          Mathf.Lerp(Hash(x,y+1,period),Hash(x+1,y+1,period),s),t);
    }

    static Color Pixel(float u,float v)
    {
        float moss=.46f*Noise(u,v,6)+.28f*Noise(u,v,14)+.16f*Noise(u,v,32)+.1f*Noise(u,v,64);
        float grit=.5f*Noise(u,v,70)+.3f*Noise(u,v,150)+.2f*Noise(u,v,300);
        const int n=13;
        float px=u*n+.34f*Noise(u,v,18)+.12f*Noise(u,v,53);
        float py=v*n+.34f*Noise(v,u,18)+.12f*Noise(v,u,53);
        int x=Mathf.FloorToInt(px),y=Mathf.FloorToInt(py);
        float a=8,b=8;
        for(int j=y-1;j<=y+1;j++)
        for(int i=x-1;i<=x+1;i++)
        {
            float dx=px-i-.11f-.78f*Hash(i,j,n,2);
            float dy=py-j-.11f-.78f*Hash(i,j,n,8);
            float d=dx*dx+dy*dy;
            if(d<a) { b=a; a=d; }
            else if(d<b) b=d;
        }
        float step=Mathf.Sqrt(b)-Mathf.Sqrt(a);
        return new Color(moss,1-Mathf.SmoothStep(0,1,step*9),1-Mathf.SmoothStep(0,1,a*8),grit);
    }

    [MenuItem("Last Stand/Mapa/Wypiecz detale krain")]
    public static void Bake()
    {
        const int size=512;
        const string file="Assets/Resources/LandGrain.png";
        var texture=new Texture2D(size,size,TextureFormat.RGBA32,false,true);
        var data=texture.GetRawTextureData<Color32>();
        for(int y=0;y<size;y++)
        for(int x=0;x<size;x++) data[y*size+x]=Pixel((x+.5f)/size,(y+.5f)/size);
        File.WriteAllBytes(file,texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(file);
        var importer=(TextureImporter)AssetImporter.GetAtPath(file);
        importer.sRGBTexture=importer.alphaIsTransparency=false;
        importer.wrapMode=TextureWrapMode.Repeat;
        importer.mipmapEnabled=true;
        importer.filterMode=FilterMode.Trilinear;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }
}
